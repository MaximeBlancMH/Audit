using System.Globalization;
using System.Net;
using System.Text;
using Audit.Server.Data;
using Audit.Server.Entities;
using Audit.Shared;
using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.EntityFrameworkCore;
using MimeKit;

namespace Audit.Server.Services
{
    public class MailSrv
    {
        private readonly IConfiguration _config;
        private readonly AuditDbContext _context;

        public MailSrv(IConfiguration config, AuditDbContext context)
        {
            _config = config;
            _context = context;
        }

        // Construit et envoie le compte rendu d'un audit à l'agent observé
        // Renvoie false si l'audit n'existe pas ou si l'agent n'a pas d'adresse mail
        public async Task<bool> EnvoyerCompteRendu(Guid idAudit)
        {
            var audit = await _context.AuditEntrees
                .Include(a => a.IdCdqNavigation)
                .Include(a => a.IdAuditeurNavigation)
                .Include(a => a.IdCampagneNavigation)
                .Include(a => a.IdEntreeNavigation).ThenInclude(e => e.IdRueNavigation)
                .Include(a => a.IdEntreeNavigation).ThenInclude(e => e.IdQuartierNavigation)
                .Include(a => a.AuditSousParties).ThenInclude(n => n.IdSousPartieNavigation).ThenInclude(sp => sp.IdPartieNavigation)
                .AsNoTracking()
                .FirstOrDefaultAsync(a => a.Id == idAudit);

            string? email = audit?.IdCdqNavigation.Email;
            if (audit is null || string.IsNullOrWhiteSpace(email))
                return false;

            string html = ConstruireHtml(audit);

            await EnvoyerAsync(email, $"Audit de propreté – {NomEntree(audit.IdEntreeNavigation)} – {audit.DateAudit:dd/MM/yyyy}", html);
            return true;
        }

        // ---------- Mise en page du mail ----------
        // Style actuel : cartes blanches aux coins arrondis sur fond gris clair, pastilles arrondies,
        // libellés discrets au-dessus des valeurs. Tableaux + styles en ligne pour rester lisible dans Outlook
        // (Outlook pour PC affiche les coins carrés, le reste est identique).
        public static string ConstruireHtml(AuditEntree audit)
        {
            string entree = NomEntree(audit.IdEntreeNavigation);

            // Toutes les sous-parties de l'audit (notées ou non), regroupées par partie, dans l'ordre de la grille.
            // On regroupe par l'id de la partie : avec AsNoTracking, EF crée un objet Partie par ligne,
            // un regroupement sur l'objet donnerait une « partie » par sous-partie.
            var parties = audit.AuditSousParties
                .GroupBy(n => n.IdSousPartieNavigation.IdPartie)
                .Select(g => new
                {
                    Partie = g.First().IdSousPartieNavigation.IdPartieNavigation,
                    SousParties = g.OrderBy(n => n.IdSousPartieNavigation.Ordre).ToList()
                })
                .OrderBy(p => p.Partie.Ordre)
                .Select(p => new { p.Partie.Nom, p.Partie.Ordre, p.SousParties })
                .ToList();

            double? total = Notation.Pourcentage(audit.AuditSousParties.Select(n => n.Note));
            int nbNotees = audit.AuditSousParties.Count(n => n.Note != null);
            var (fondTotal, texteTotal) = CouleursScore(total);

            var h = new StringBuilder();

            // Fond de page et colonne centrale de 600 px
            h.Append("<table width=\"100%\" cellpadding=\"0\" cellspacing=\"0\" border=\"0\" bgcolor=\"#F1F5F9\" style=\"background:#F1F5F9;\"><tr><td align=\"center\" style=\"padding:32px 12px;\">");
            h.Append($"<table width=\"600\" cellpadding=\"0\" cellspacing=\"0\" border=\"0\" style=\"width:600px;max-width:100%;{Police}color:{Texte1};\">");

            // ---------- En-tête : carte bleu marine avec le score ----------
            h.Append("<tr><td style=\"padding-bottom:16px;\">");
            h.Append($"<table width=\"100%\" cellpadding=\"0\" cellspacing=\"0\" border=\"0\" bgcolor=\"#2E5168\" style=\"background:#2E5168;border-radius:{Rayon};border-collapse:separate;\"><tr><td style=\"padding:28px;\">");
            h.Append($"<div style=\"{Police}font-size:12px;font-weight:600;letter-spacing:1.2px;text-transform:uppercase;color:#9FC4DD;\">Mâcon Habitat · Audit propreté</div>");
            h.Append($"<div style=\"{Police}font-size:26px;font-weight:700;color:#FFFFFF;margin-top:8px;letter-spacing:-0.3px;\">Audit du {audit.DateAudit:dd/MM/yyyy}</div>");
            h.Append($"<div style=\"{Police}font-size:15px;color:#DCE7EF;margin-top:4px;\">{E(entree)}</div>");
            // Score
            h.Append("<table cellpadding=\"0\" cellspacing=\"0\" border=\"0\" style=\"margin-top:20px;\"><tr>");
            h.Append($"<td bgcolor=\"{fondTotal}\" style=\"background:{fondTotal};color:{texteTotal};border-radius:999px;padding:8px 18px;{Police}font-size:22px;font-weight:700;white-space:nowrap;\">{Texte(total)}</td>");
            h.Append($"<td style=\"padding-left:14px;{Police}font-size:13px;color:#DCE7EF;line-height:18px;\">Score de l'audit<br>{nbNotees} sous-parties notées</td>");
            h.Append("</tr></table>");
            h.Append("</td></tr></table></td></tr>");

            // ---------- Informations générales ----------
            DebutCarte(h, "Informations générales");
            h.Append("<table width=\"100%\" cellpadding=\"0\" cellspacing=\"0\" border=\"0\">");
            DeuxInfos(h, ("Entrée", entree), ("Date", audit.DateAudit.ToString("dd/MM/yyyy")));
            DeuxInfos(h, ("Auditeur", NomPersonne(audit.IdAuditeurNavigation)), ("Agent observé", NomPersonne(audit.IdCdqNavigation)));
            DeuxInfos(h, ("Signé", audit.EstSigne ? "Oui" : "Non"), null);
            h.Append("</table>");
            FinCarte(h);

            // ---------- Une carte par partie, avec toutes ses sous-parties ----------
            foreach (var p in parties)
            {
                double? pourcentage = Notation.Pourcentage(p.SousParties.Select(n => n.Note));
                var (fondPartie, textePartie) = CouleursScore(pourcentage);

                h.Append("<tr><td style=\"padding-bottom:16px;\">");
                h.Append($"<table width=\"100%\" cellpadding=\"0\" cellspacing=\"0\" border=\"0\" bgcolor=\"#FFFFFF\" style=\"background:#FFFFFF;border:1px solid {Bordure};border-radius:{Rayon};border-collapse:separate;overflow:hidden;\">");

                // En-tête : numéro dans un rond, nom, pourcentage en pastille
                h.Append($"<tr><td style=\"padding:18px 20px;border-bottom:1px solid {Bordure};\">");
                h.Append("<table width=\"100%\" cellpadding=\"0\" cellspacing=\"0\" border=\"0\"><tr>");
                h.Append($"<td width=\"32\" height=\"32\" align=\"center\" bgcolor=\"#2E5168\" style=\"width:32px;height:32px;background:#2E5168;border-radius:999px;color:#FFFFFF;{Police}font-size:14px;font-weight:700;\">{p.Ordre}</td>");
                h.Append($"<td style=\"padding-left:12px;{Police}font-size:17px;font-weight:700;color:{Texte1};\">{E(p.Nom)}</td>");
                h.Append($"<td align=\"right\" style=\"white-space:nowrap;\">{Pastille(fondPartie, textePartie, Texte(pourcentage), 14)}</td>");
                h.Append("</tr></table></td></tr>");

                // Sous-parties
                for (int i = 0; i < p.SousParties.Count; i++)
                {
                    var n = p.SousParties[i];
                    var (fondNote, texteNote, libelle) = Note(n.Note);
                    string separation = i < p.SousParties.Count - 1 ? $"border-bottom:1px solid {Separation};" : "";

                    h.Append($"<tr><td style=\"padding:12px 20px;{separation}\">");
                    h.Append("<table width=\"100%\" cellpadding=\"0\" cellspacing=\"0\" border=\"0\"><tr>");
                    h.Append($"<td width=\"44\" style=\"{Police}font-size:12px;font-weight:600;color:{Texte2};\">{p.Ordre}.{n.IdSousPartieNavigation.Ordre}</td>");
                    h.Append($"<td style=\"{Police}font-size:14px;color:{Texte1};\">{E(n.IdSousPartieNavigation.Nom)}</td>");
                    h.Append($"<td align=\"right\" style=\"white-space:nowrap;\">{Pastille(fondNote, texteNote, libelle, 13)}</td>");
                    h.Append("</tr></table></td></tr>");
                }

                h.Append("</table></td></tr>");
            }

            // ---------- Remarques ----------
            DebutCarte(h, "Remarques");
            h.Append("<table width=\"100%\" cellpadding=\"0\" cellspacing=\"0\" border=\"0\">");
            DeuxInfos(h, ("Prestation réalisée", audit.Prestation ?? "–"), ("Vitres", OuiNon(audit.Vitres)));
            DeuxInfos(h, ("Informations", OuiNon(audit.Infos)), null);
            h.Append($"<tr><td colspan=\"2\" style=\"padding-top:14px;\">{Info("Commentaires", string.IsNullOrWhiteSpace(audit.Commentaires) ? "–" : audit.Commentaires)}</td></tr>");
            h.Append("</table>");
            FinCarte(h);

            // ---------- Pied ----------
            h.Append($"<tr><td align=\"center\" style=\"padding:8px 0 0;{Police}color:#94A3B8;font-size:12px;\">Mail envoyé automatiquement par l'application Audit – Mâcon Habitat</td></tr>");

            h.Append("</table></td></tr></table>");
            return h.ToString();
        }

        // ---------- Petits morceaux de mise en page ----------

        private const string Police = "font-family:'Segoe UI',Roboto,Helvetica,Arial,sans-serif;";
        private const string Rayon = "16px";          // coins des cartes
        private const string Bordure = "#E2E8F0";     // contour des cartes
        private const string Separation = "#F1F5F9";  // trait entre deux lignes
        private const string Texte1 = "#0F172A";      // texte principal
        private const string Texte2 = "#64748B";      // texte secondaire

        // Carte blanche aux coins arrondis, avec son titre
        private static void DebutCarte(StringBuilder h, string titre)
        {
            h.Append("<tr><td style=\"padding-bottom:16px;\">");
            h.Append($"<table width=\"100%\" cellpadding=\"0\" cellspacing=\"0\" border=\"0\" bgcolor=\"#FFFFFF\" style=\"background:#FFFFFF;border:1px solid {Bordure};border-radius:{Rayon};border-collapse:separate;\"><tr><td style=\"padding:20px;\">");
            h.Append($"<div style=\"{Police}font-size:17px;font-weight:700;color:{Texte1};margin-bottom:6px;\">{E(titre)}</div>");
        }

        private static void FinCarte(StringBuilder h) => h.Append("</td></tr></table></td></tr>");

        // Deux informations côte à côte (la seconde peut être vide)
        private static void DeuxInfos(StringBuilder h, (string Libelle, string Valeur) gauche, (string Libelle, string Valeur)? droite)
        {
            h.Append("<tr>");
            h.Append($"<td width=\"50%\" valign=\"top\" style=\"padding:14px 12px 0 0;\">{Info(gauche.Libelle, gauche.Valeur)}</td>");
            h.Append($"<td width=\"50%\" valign=\"top\" style=\"padding:14px 0 0;\">{(droite is null ? "" : Info(droite.Value.Libelle, droite.Value.Valeur))}</td>");
            h.Append("</tr>");
        }

        // Libellé discret en petites capitales au-dessus, valeur en dessous
        private static string Info(string libelle, string valeur) =>
            $"<div style=\"{Police}font-size:11px;font-weight:600;letter-spacing:0.8px;text-transform:uppercase;color:{Texte2};\">{E(libelle)}</div>" +
            $"<div style=\"{Police}font-size:15px;font-weight:600;color:{Texte1};margin-top:4px;\">{E(valeur).Replace("\n", "<br>")}</div>";

        // Pastille arrondie (note ou pourcentage)
        private static string Pastille(string fond, string texte, string contenu, int taille) =>
            $"<table cellpadding=\"0\" cellspacing=\"0\" border=\"0\" align=\"right\"><tr><td bgcolor=\"{fond}\" style=\"background:{fond};color:{texte};border-radius:999px;padding:5px 12px;{Police}font-size:{taille}px;font-weight:700;white-space:nowrap;\">{contenu}</td></tr></table>";

        // Couleurs d'une note : fond, texte, libellé (comme les pastilles du site)
        private static (string Fond, string Texte, string Libelle) Note(int? note) => note switch
        {
            0 => ("#FDE2E1", "#B42318", "Insuffisant"),
            1 => ("#FFF0D1", "#9A5B00", "Moyen"),
            2 => ("#E3F4D2", "#3F7A0E", "Bon"),
            _ => ("#F1F5F9", "#94A3B8", "Non notée")
        };

        // Couleurs d'un pourcentage, mêmes seuils que le site : bon ≥ 75 %, moyen ≥ 50 %, faible en dessous
        private static (string Fond, string Texte) CouleursScore(double? pourcentage) => pourcentage switch
        {
            null => ("#F1F5F9", "#94A3B8"),
            >= 75 => ("#E3F4D2", "#3F7A0E"),
            >= 50 => ("#FFF0D1", "#9A5B00"),
            _ => ("#FDE2E1", "#B42318")
        };

        // Pourcentage arrondi au dixième, avec une virgule : 66,7 %
        private static string Texte(double? pourcentage) =>
            pourcentage is null ? "–" : pourcentage.Value.ToString("0.0", new CultureInfo("fr-FR")) + " %";

        private static string NomEntree(Entree e) => $"{e.Numero} {e.IdRueNavigation.Nom} ({e.IdQuartierNavigation.Nom})";

        private static string NomPersonne(Utilisateur u) => $"{u.Prenom} {u.Nom}".Trim();

        private static string OuiNon(bool? valeur) => valeur is null ? "–" : valeur.Value ? "Oui" : "Non";

        private static string E(string texte) => WebUtility.HtmlEncode(texte);

        public async Task EnvoyerAsync(string destinataire, string sujet, string htmlContent)
        {
            var smtp = _config.GetSection("Smtp");

            var message = new MimeMessage();
            message.From.Add(new MailboxAddress(smtp["NomExpediteur"], smtp["Expediteur"]));
            message.To.Add(MailboxAddress.Parse(destinataire));
            message.Subject = sujet;
            message.Body = new BodyBuilder { HtmlBody = htmlContent }.ToMessageBody();

            using var client = new SmtpClient();
            client.Timeout = 10000; // 10 s : ne pas bloquer l'enregistrement de l'audit si le serveur mail ne répond pas
            await client.ConnectAsync(smtp["Hote"], smtp.GetValue<int>("Port"), SecureSocketOptions.StartTlsWhenAvailable);
            if (!string.IsNullOrEmpty(smtp["Utilisateur"]))
                await client.AuthenticateAsync(smtp["Utilisateur"], smtp["MotDePasse"]);
            await client.SendAsync(message);
            await client.DisconnectAsync(true);
        }
    }
}
