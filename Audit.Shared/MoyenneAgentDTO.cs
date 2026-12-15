using System;
using System.Collections.Generic;

namespace Audit.Shared
{
    // Moyennes d'un agent sur une année, calculées sur les audits où il est l'agent observé
    public class MoyenneAgentDTO
    {
        public Guid IdAgent { get; set; }

        public string Agent { get; set; } = "";

        // Nombre d'audits de l'agent sur l'année
        public int NbAudits { get; set; }

        // Moyenne de ses audits (0 à 2)
        public double Moyenne { get; set; }

        // Une ligne par campagne (n°1 à 4)
        public List<MoyenneCampagneDTO> Campagnes { get; set; } = new List<MoyenneCampagneDTO>();
    }

    public class MoyenneCampagneDTO
    {
        public int Numero { get; set; }

        public int NbAudits { get; set; }

        // Moyenne des audits de la campagne (0 à 2 ; 0 s'il n'y en a aucun)
        public double Moyenne { get; set; }
    }
}
