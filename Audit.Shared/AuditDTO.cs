using System;
using System.Collections.Generic;
using System.Text;

namespace Audit.Shared
{
    public class AuditDTO
    {
        public Guid  Id { get; set; }

        public Guid IdObserve { get; set; }

        // Personne qui a réalisé l'audit (rempli par le serveur, ignoré à l'enregistrement)
        public Guid IdAuditeur { get; set; }

        public Guid IdEntree { get; set; }

        public Guid IdCampagne { get; set; }

        public DateOnly Date { get; set; }

        public bool EstSigne { get; set; }

        // Oui / Non (null = pas répondu)
        public bool? Infos { get; set; }

        // Oui / Non (null = pas répondu)
        public bool? Vitres { get; set; }

        // Prestation réalisée : une des valeurs de Prestations (null = pas répondu)
        public string? Prestation { get; set; }

        public string Commentaires { get; set; }

        // Coché à la saisie : le serveur envoie un mail à l'agent observé après l'enregistrement
        public bool EnvoyerMail { get; set; }

        public List<NoteSousPartieDTO> Notes { get; set; } = new List<NoteSousPartieDTO>();

    }

    public class NoteSousPartieDTO
    {
        public Guid IdSousPartie { get; set; }
        public int? Note { get; set; }
    }

    // Les prestations possibles (valeurs enregistrées dans la colonne prestation)
    public static class Prestations
    {
        public const string Hall = "Hall";
        public const string HallVitres = "Hall + Vitres";
        public const string HallMontee = "Hall + Montée";
        public const string HallMonteeVitres = "Hall + Montée + Vitres";

        public static readonly List<string> Tous = new List<string> { Hall, HallVitres, HallMontee, HallMonteeVitres };
    }
}
