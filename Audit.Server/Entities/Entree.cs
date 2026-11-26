using System;
using System.Collections.Generic;

namespace Audit.Server.Entities;

public partial class Entree
{
    public Guid Id { get; set; }

    public string Numero { get; set; } = null!;

    public Guid IdRue { get; set; }

    public Guid IdQuartier { get; set; }

    public bool Actif { get; set; }

    public Guid? IdCdq { get; set; }

    public virtual ICollection<AuditEntree> AuditEntrees { get; set; } = new List<AuditEntree>();

    public virtual Quartier IdQuartierNavigation { get; set; } = null!;

    public virtual Rue IdRueNavigation { get; set; } = null!;

    public virtual Utilisateur? IdCdqNavigation { get; set; }
}
