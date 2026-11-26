using System;
using System.Collections.Generic;

namespace Audit.Server.Entities;

public partial class Partie
{
    public Guid Id { get; set; }

    public string Nom { get; set; } = null!;

    public int Ordre { get; set; }

    public bool Actif { get; set; }

    public virtual ICollection<SousPartie> SousParties { get; set; } = new List<SousPartie>();
}
