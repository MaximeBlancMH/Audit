using System;
using System.Collections.Generic;

namespace Audit.Server.Entities;

public partial class Utilisateur
{
    public Guid Id { get; set; }

    public string Nom { get; set; } = null!;

    public string? Prenom { get; set; }

    public string? Email { get; set; }

    public Guid? EntraObjectId { get; set; }

    public bool Actif { get; set; }

    public string Role { get; set; } = null!;

    public virtual ICollection<AuditEntree> AuditEntreeIdAuditeurNavigations { get; set; } = new List<AuditEntree>();

    public virtual ICollection<AuditEntree> AuditEntreeIdCdqNavigations { get; set; } = new List<AuditEntree>();

    public virtual ICollection<Entree> Entrees { get; set; } = new List<Entree>();
}
