using System;
using System.Collections.Generic;

namespace Audit.Server.Entities;

public partial class Rue
{
    public Guid Id { get; set; }

    public string Nom { get; set; } = null!;

    public virtual ICollection<Entree> Entrees { get; set; } = new List<Entree>();
}
