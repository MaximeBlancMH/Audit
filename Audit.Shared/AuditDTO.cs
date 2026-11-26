using System;
using System.Collections.Generic;
using System.Text;

namespace Audit.Shared
{
    public class AuditDTO
    {
        public Guid  Id { get; set; }

        public Guid IdObserve { get; set; }

        public Guid IdEntree { get; set; }

        public Guid IdCampagne { get; set; }

        public DateOnly Date { get; set; }

        public bool EstSigne { get; set; }

        public string Infos { get; set; }

        public string Vitres { get; set; }

        public string Commentaires { get; set; }

        public List<NoteSousPartieDTO> Notes { get; set; } = new List<NoteSousPartieDTO>();

    }

    public class NoteSousPartieDTO
    {
        public Guid IdSousPartie { get; set; }
        public int? Note { get; set; }
    }
}
