using System;
using System.Collections.Generic;
using System.Text;

namespace Audit.Shared
{
    public class CreateEntreeDTO
    {
        public Guid IdQuartier { get; set; }
        public Guid IdRue { get; set; }
        public string Numero { get; set; }
        public bool Actif { get; set; }
        public Guid? IdCdq { get; set; }
    }
}
