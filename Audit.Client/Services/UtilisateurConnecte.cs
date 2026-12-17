using System.Net;
using Audit.Shared;

namespace Audit.Client.Services
{
    // Utilisateur connecté (api/utilisateurs/moi), lu une seule fois puis gardé en mémoire.
    // Sert à adapter l'affichage selon le rôle : un Agent ne voit que l'accueil, en consultation.
    // Le serveur applique les mêmes règles : ce n'est pas qu'un masquage.
    public class UtilisateurConnecte
    {
        private const string Url = "api/utilisateurs/moi";
        private readonly HttpClient _http;
        private readonly HorsLigne _horsLigne;
        private UtilisateurDTO? _moi;

        public UtilisateurConnecte(HttpClient http, HorsLigne horsLigne)
        {
            _http = http;
            _horsLigne = horsLigne;
        }

        // Connecté chez Microsoft, mais absent de la table utilisateur (le serveur répond 404)
        public bool NonDeclare { get; private set; }

        // null si l'utilisateur n'est pas (encore) connu : pas connecté, non déclaré,
        // ou pas de réseau sans copie gardée. Dans ce cas on réessaie au prochain appel.
        public async Task<UtilisateurDTO?> Lire()
        {
            if (_moi is not null)
                return _moi;

            try
            {
                var reponse = await _http.GetAsync(Url);
                NonDeclare = reponse.StatusCode == HttpStatusCode.NotFound;
                if (NonDeclare)
                    return null;
            }
            catch
            {
                // Pas de réseau ou pas encore de jeton : on se rabat sur la copie gardée
            }

            // Copie gardée sur le téléphone : le rôle reste connu sans réseau
            _moi = await _horsLigne.Charger<UtilisateurDTO>(Url);
            return _moi;
        }

        public async Task<bool> EstAgent() => (await Lire())?.Role == Roles.Agent;
    }
}
