using System;
using System.Collections.Generic;

namespace Audit.Server.Entities;

public partial class SousPartie
{
    public Guid Id { get; set; }

    public string Nom { get; set; } = null!;

    public Guid IdPartie { get; set; }

    public int Ordre { get; set; }

    public bool Actif { get; set; }

    public virtual ICollection<AuditSousPartie> AuditSousParties { get; set; } = new List<AuditSousPartie>();

    public virtual Partie IdPartieNavigation { get; set; } = null!;
}
