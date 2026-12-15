using Audit.Shared;

namespace Audit.Client.Services
{
    // Utilisateur connecté (api/utilisateurs/moi), lu une seule fois puis gardé en mémoire.
    // Sert à adapter l'affichage selon le rôle : un Agent ne voit que l'accueil, en consultation.
    // Le serveur applique les mêmes règles : ce n'est pas qu'un masquage.
    public class UtilisateurConnecte
    {
        private readonly HorsLigne _horsLigne;
        private UtilisateurDTO? _moi;

        public UtilisateurConnecte(HorsLigne horsLigne)
        {
            _horsLigne = horsLigne;
        }

        // null si l'utilisateur n'est pas (encore) connu : pas connecté, pas dans la table utilisateur,
        // ou pas de réseau sans copie gardée. Dans ce cas on réessaie au prochain appel.
        public async Task<UtilisateurDTO?> Lire()
        {
            // Copie gardée sur le téléphone : le rôle reste connu sans réseau
            _moi ??= await _horsLigne.Charger<UtilisateurDTO>("api/utilisateurs/moi");
            return _moi;
        }

        public async Task<bool> EstAgent() => (await Lire())?.Role == Roles.Agent;
    }
}
