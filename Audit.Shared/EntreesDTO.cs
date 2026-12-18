using System;
using System.Collections.Generic;
using System.Text;

namespace Audit.Shared
{
    public class EntreesDTO
    {
        public Guid Id { get; set; }

        public Guid IdQuartier { get; set; }

        public Guid IdRue { get; set; }

        public Guid? IdCdq { get; set; }

        public string? Quartier { get; set; }

        public string? Rue { get; set; }

        public string? Numero { get; set; }

        public double Premier_Audit { get; set; }

        public double Deuxieme_Audit { get; set; }

        public double Troisieme_Audit { get; set; }

        public double Quatrieme_Audit { get; set; }

        // Moyenne des audits de l'année faits sur l'agent attribué à l'entrée (null : aucun)
        public double? Moyenne { get; set; }

        // Id de chaque audit de l'année (null s'il n'a pas encore été fait) : pour ouvrir l'audit depuis l'accueil
        public Guid? IdPremierAudit { get; set; }

        public Guid? IdDeuxiemeAudit { get; set; }

        public Guid? IdTroisiemeAudit { get; set; }

        public Guid? IdQuatriemeAudit { get; set; }

        // Audits de l'année dont l'agent observé n'est pas l'agent attribué à l'entrée
        public List<Guid> AuditsAutreAgent { get; set; } = new List<Guid>();

        // Nom de l'agent observé de chaque audit de l'année (clé : id de l'audit)
        public Dictionary<Guid, string> AgentsAudits { get; set; } = new Dictionary<Guid, string>();

        public string? Agent { get; set; }

        public bool Actif { get; set; }
    }
}
