using System.Net.Http.Json;
using System.Text.Json;
using Audit.Shared;
using Microsoft.JSInterop;

namespace Audit.Client.Services
{
    // Audit saisi sans réseau, en attente d'envoi
    public class AuditEnAttente
    {
        public AuditDTO Audit { get; set; } = new AuditDTO();
        public string Libelle { get; set; } = "";   // entrée, pour l'affichage
        public string? Erreur { get; set; }          // refus du serveur (l'audit reste dans la file)
    }

    public enum ResultatEnvoi { Envoye, HorsLigne, Refuse }

    // Mode hors ligne :
    // - les listes (entrées, utilisateurs, grille) sont gardées en JSON dans le localStorage du téléphone
    // - les audits non envoyés attendent dans une file, envoyée dès que le réseau revient
    public class HorsLigne
    {
        private const string CleFile = "audits-en-attente";
        private const string CleAncienBrouillon = "audit-brouillon";
        private const string PrefixeCache = "cache:";

        private readonly HttpClient _http;
        private readonly IJSRuntime _js;
        private bool _envoiEnCours;
        // Un seul envoi à la fois (page de saisie et envoi automatique) : pas de double envoi du même audit
        private readonly SemaphoreSlim _verrou = new SemaphoreSlim(1, 1);

        public HorsLigne(HttpClient http, IJSRuntime js)
        {
            _http = http;
            _js = js;
        }

        // Prévient l'affichage quand la file change
        public event Action? FileChangee;

        // Prévient les pages (accueil) qu'un audit vient d'arriver sur le serveur : les chiffres ont changé
        public event Action? AuditEnvoye;

        // ---------- Listes ----------

        // Lit la liste sur le serveur et la garde ; sans réseau, renvoie la dernière copie gardée
        public async Task<T?> Charger<T>(string url)
        {
            try
            {
                var valeur = await _http.GetFromJsonAsync<T>(url);
                await Ecrire(PrefixeCache + url, JsonSerializer.Serialize(valeur));
                return valeur;
            }
            catch (Exception ex) when (EstHorsLigne(ex))
            {
                var json = await Lire(PrefixeCache + url);
                return json is null ? default : JsonSerializer.Deserialize<T>(json);
            }
        }

        // ---------- File d'attente ----------

        public async Task<List<AuditEnAttente>> LireFile()
        {
            var json = await Lire(CleFile);
            var file = json is null ? new List<AuditEnAttente>() : JsonSerializer.Deserialize<List<AuditEnAttente>>(json) ?? new();

            // Ancien brouillon (une seule copie, version précédente) : on le passe dans la file
            var ancien = await Lire(CleAncienBrouillon);
            if (ancien is not null)
            {
                var audit = JsonSerializer.Deserialize<AuditDTO>(ancien);
                if (audit is not null)
                {
                    audit.Id = Guid.NewGuid();
                    file.Add(new AuditEnAttente { Audit = audit, Libelle = "Audit du " + audit.Date.ToString("dd/MM/yyyy") });
                    await SauverFile(file);
                }
                await Supprimer(CleAncienBrouillon);
            }
            return file;
        }

        public async Task Ajouter(AuditDTO audit, string libelle)
        {
            var file = await LireFile();
            file.Add(new AuditEnAttente { Audit = audit, Libelle = libelle });
            await SauverFile(file);
        }

        public async Task Retirer(Guid idLocal)
        {
            var file = await LireFile();
            file.RemoveAll(a => a.Audit.Id == idLocal);
            await SauverFile(file);
        }

        // Envoie les audits en attente, dans l'ordre. S'arrête au premier problème de réseau.
        // Les audits refusés par le serveur attendent qu'on appuie sur « Réessayer ».
        public async Task EnvoyerFile()
        {
            if (_envoiEnCours)
                return;
            _envoiEnCours = true;
            try
            {
                foreach (var element in (await LireFile()).Where(a => a.Erreur is null))
                {
                    var (resultat, _) = await Envoyer(element);
                    if (resultat == ResultatEnvoi.HorsLigne)
                        break;
                }
            }
            finally
            {
                _envoiEnCours = false;
            }
        }

        // Envoie un audit de la file. Envoyé : retiré de la file. Refusé : gardé avec le message du serveur.
        public async Task<(ResultatEnvoi Resultat, string? Message)> Envoyer(AuditEnAttente aEnvoyer)
        {
            await _verrou.WaitAsync();
            try
            {
                // Version à jour de la file : déjà envoyé entre-temps, ou campagne déjà attribuée
                var element = (await LireFile()).FirstOrDefault(a => a.Audit.Id == aEnvoyer.Audit.Id);
                if (element is null)
                    return (ResultatEnvoi.Envoye, null);
                return await EnvoyerSansVerrou(element);
            }
            finally
            {
                _verrou.Release();
            }
        }

        private async Task<(ResultatEnvoi Resultat, string? Message)> EnvoyerSansVerrou(AuditEnAttente element)
        {
            var audit = element.Audit;
            element.Erreur = null;
            try
            {
                // La campagne est choisie par le serveur selon la date de l'audit.
                // L'identifiant de l'audit reste le même à chaque essai : un renvoi ne crée pas de doublon.
                var reponse = await _http.PostAsJsonAsync("api/audits", audit);
                if (!reponse.IsSuccessStatusCode)
                    return await Refuser(element, await MessageServeur(reponse, "L'enregistrement a échoué"));

                await Retirer(audit.Id);
                AuditEnvoye?.Invoke();
                return (ResultatEnvoi.Envoye, null);
            }
            catch (Exception ex) when (EstHorsLigne(ex))
            {
                return (ResultatEnvoi.HorsLigne, null);
            }
        }

        private async Task<(ResultatEnvoi, string?)> Refuser(AuditEnAttente element, string message)
        {
            element.Erreur = message;
            await Remplacer(element);
            return (ResultatEnvoi.Refuse, message);
        }

        private async Task Remplacer(AuditEnAttente element)
        {
            var file = await LireFile();
            int i = file.FindIndex(a => a.Audit.Id == element.Audit.Id);
            if (i >= 0)
            {
                file[i] = element;
                await SauverFile(file);
            }
        }

        private async Task SauverFile(List<AuditEnAttente> file)
        {
            if (file.Count == 0)
                await Supprimer(CleFile);
            else
                await Ecrire(CleFile, JsonSerializer.Serialize(file));
            FileChangee?.Invoke();
        }

        // Message renvoyé par le serveur (400 ou 409), sinon message générique
        private static async Task<string> MessageServeur(HttpResponseMessage reponse, string generique)
        {
            string message = await reponse.Content.ReadAsStringAsync();
            int code = (int)reponse.StatusCode;
            return (code == 400 || code == 404 || code == 409) && message != "" ? message : generique + " (" + code + ").";
        }

        // Pas de réseau, réseau trop faible, délai dépassé,
        // ou jeton de connexion impossible à renouveler (souvent faute de réseau)
        private static bool EstHorsLigne(Exception ex) =>
            ex is HttpRequestException or TaskCanceledException
               or Microsoft.AspNetCore.Components.WebAssembly.Authentication.AccessTokenNotAvailableException;

        // ---------- localStorage ----------

        private async Task<string?> Lire(string cle)
        {
            try { return await _js.InvokeAsync<string?>("localStorage.getItem", cle); }
            catch (JSException) { return null; }
        }

        private async Task Ecrire(string cle, string valeur)
        {
            try { await _js.InvokeVoidAsync("localStorage.setItem", cle, valeur); }
            catch (JSException) { /* stockage plein ou indisponible */ }
        }

        private async Task Supprimer(string cle)
        {
            try { await _js.InvokeVoidAsync("localStorage.removeItem", cle); }
            catch (JSException) { }
        }
    }
}
