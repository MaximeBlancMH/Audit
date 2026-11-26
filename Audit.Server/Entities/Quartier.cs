using System;
using System.Collections.Generic;

namespace Audit.Server.Entities;

public partial class Quartier
{
    public Guid Id { get; set; }

    public string Nom { get; set; } = null!;

    public virtual ICollection<Entree> Entrees { get; set; } = new List<Entree>();
}
