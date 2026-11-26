using System;
using System.Collections.Generic;

namespace Audit.Shared
{
    public class UtilisateurDTO
    {
        public Guid Id { get; set; }

        public string? Nom { get; set; }

        public string? Prenom { get; set; }

        public string? Email { get; set; }

        public string Role { get; set; } = Roles.Menage;

        public bool Actif { get; set; } = true;
    }

    // Les rôles possibles (mêmes valeurs que la contrainte ck_utilisateur_role en base)
    public static class Roles
    {
        public const string Admin = "Admin";
        public const string Menage = "Menage";
        public const string Prestation = "Prestation";
        public const string Cdq = "CDQ";

        public static readonly List<string> Tous = new List<string> { Admin, Menage, Prestation, Cdq };
    }
}
