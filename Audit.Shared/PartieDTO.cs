using System;
using System.Collections.Generic;
using System.Text;

namespace Audit.Shared
{
    public class PartieDTO
    {
        public Guid Id { get; set; }

        public string? Nom { get; set; }

        public int Ordre { get; set; }

        public bool Actif { get; set; }

        public List<SousPartieDTO> SousParties { get; set; } = new List<SousPartieDTO>();
    }

    public class SousPartieDTO
    {
        public Guid Id { get; set; }

        public Guid IdPartie { get; set; }

        public string? Nom { get; set; }

        public int Ordre { get; set; }

        public bool Actif { get; set; }
    }
}
