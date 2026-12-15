using System;
using System.Collections.Generic;

namespace Audit.Server.Entities;

public partial class AuditEntree
{
    public Guid Id { get; set; }

    public DateOnly DateAudit { get; set; }

    public bool EstSigne { get; set; }

    public bool? Infos { get; set; }

    public bool? Vitres { get; set; }

    public string? Prestation { get; set; }

    public string? Commentaires { get; set; }

    public Guid IdAuditeur { get; set; }

    public Guid IdCdq { get; set; }

    public Guid IdEntree { get; set; }

    public Guid IdCampagne { get; set; }

    public virtual ICollection<AuditSousPartie> AuditSousParties { get; set; } = new List<AuditSousPartie>();

    public virtual Utilisateur IdAuditeurNavigation { get; set; } = null!;

    public virtual Campagne IdCampagneNavigation { get; set; } = null!;

    public virtual Utilisateur IdCdqNavigation { get; set; } = null!;

    public virtual Entree IdEntreeNavigation { get; set; } = null!;
}
