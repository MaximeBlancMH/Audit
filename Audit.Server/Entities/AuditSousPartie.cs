using System;
using System.Collections.Generic;

namespace Audit.Server.Entities;

public partial class AuditSousPartie
{
    public Guid IdAudit { get; set; }

    public Guid IdSousPartie { get; set; }

    public int? Note { get; set; }

    public virtual AuditEntree IdAuditNavigation { get; set; } = null!;

    public virtual SousPartie IdSousPartieNavigation { get; set; } = null!;
}
