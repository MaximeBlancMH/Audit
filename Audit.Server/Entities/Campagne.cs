using System;
using System.Collections.Generic;

namespace Audit.Server.Entities;

public partial class Campagne
{
    public Guid Id { get; set; }

    public int Annee { get; set; }

    public int Numero { get; set; }

    public virtual ICollection<AuditEntree> AuditEntrees { get; set; } = new List<AuditEntree>();
}
