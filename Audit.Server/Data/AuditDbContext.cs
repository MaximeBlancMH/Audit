using System;
using System.Collections.Generic;
using Audit.Server.Entities;
using Microsoft.EntityFrameworkCore;

namespace Audit.Server.Data;

public partial class AuditDbContext : DbContext
{
    public AuditDbContext(DbContextOptions<AuditDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<AuditEntree> AuditEntrees { get; set; }

    public virtual DbSet<AuditSousPartie> AuditSousParties { get; set; }

    public virtual DbSet<Campagne> Campagnes { get; set; }

    public virtual DbSet<Entree> Entrees { get; set; }

    public virtual DbSet<Partie> Parties { get; set; }

    public virtual DbSet<Quartier> Quartiers { get; set; }

    public virtual DbSet<Rue> Rues { get; set; }

    public virtual DbSet<SousPartie> SousParties { get; set; }

    public virtual DbSet<Utilisateur> Utilisateurs { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AuditEntree>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("pk_audit");

            entity.ToTable("audit_entree");

            entity.HasIndex(e => e.IdAuditeur, "ix_audit_id_auditeur");

            entity.HasIndex(e => e.IdCampagne, "ix_audit_id_campagne");

            entity.HasIndex(e => e.IdCdq, "ix_audit_id_cdq");

            entity.HasIndex(e => new { e.IdEntree, e.IdCampagne }, "uq_audit_entree_campagne").IsUnique();

            entity.Property(e => e.Id)
                .HasDefaultValueSql("(newid())", "df_audit_id")
                .HasColumnName("id");
            entity.Property(e => e.Commentaires)
                .HasMaxLength(1000)
                .HasColumnName("commentaires");
            entity.Property(e => e.DateAudit).HasColumnName("date_audit");
            entity.Property(e => e.EstSigne).HasColumnName("est_signe");
            entity.Property(e => e.IdAuditeur).HasColumnName("id_auditeur");
            entity.Property(e => e.IdCampagne).HasColumnName("id_campagne");
            entity.Property(e => e.IdCdq).HasColumnName("id_cdq");
            entity.Property(e => e.IdEntree).HasColumnName("id_entree");
            entity.Property(e => e.Infos).HasColumnName("infos");
            entity.Property(e => e.Vitres).HasColumnName("vitres");
            entity.Property(e => e.Prestation)
                .HasMaxLength(30)
                .HasColumnName("prestation");

            entity.HasOne(d => d.IdAuditeurNavigation).WithMany(p => p.AuditEntreeIdAuditeurNavigations)
                .HasForeignKey(d => d.IdAuditeur)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_audit_auditeur");

            entity.HasOne(d => d.IdCampagneNavigation).WithMany(p => p.AuditEntrees)
                .HasForeignKey(d => d.IdCampagne)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_audit_campagne");

            entity.HasOne(d => d.IdCdqNavigation).WithMany(p => p.AuditEntreeIdCdqNavigations)
                .HasForeignKey(d => d.IdCdq)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_audit_cdq");

            entity.HasOne(d => d.IdEntreeNavigation).WithMany(p => p.AuditEntrees)
                .HasForeignKey(d => d.IdEntree)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_audit_entree");
        });

        modelBuilder.Entity<AuditSousPartie>(entity =>
        {
            entity.HasKey(e => new { e.IdAudit, e.IdSousPartie }).HasName("pk_audit_sous_partie");

            entity.ToTable("audit_sous_partie");

            entity.HasIndex(e => e.IdSousPartie, "ix_audit_sous_partie_sp");

            entity.Property(e => e.IdAudit).HasColumnName("id_audit");
            entity.Property(e => e.IdSousPartie).HasColumnName("id_sous_partie");
            entity.Property(e => e.Note).HasColumnName("note");

            entity.HasOne(d => d.IdAuditNavigation).WithMany(p => p.AuditSousParties)
                .HasForeignKey(d => d.IdAudit)
                .HasConstraintName("fk_asp_audit");

            entity.HasOne(d => d.IdSousPartieNavigation).WithMany(p => p.AuditSousParties)
                .HasForeignKey(d => d.IdSousPartie)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_asp_sous_partie");
        });

        modelBuilder.Entity<Campagne>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("pk_campagne");

            entity.ToTable("campagne");

            entity.HasIndex(e => new { e.Annee, e.Numero }, "uq_campagne").IsUnique();

            entity.Property(e => e.Id)
                .HasDefaultValueSql("(newsequentialid())", "df_campagne_id")
                .HasColumnName("id");
            entity.Property(e => e.Annee).HasColumnName("annee");
            entity.Property(e => e.Numero).HasColumnName("numero");
        });

        modelBuilder.Entity<Entree>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("pk_entree");

            entity.ToTable("entree");

            entity.HasIndex(e => e.IdQuartier, "ix_entree_id_quartier");

            entity.HasIndex(e => new { e.IdRue, e.Numero }, "uq_entree_adresse").IsUnique();

            entity.HasIndex(e => e.IdCdq, "ix_entree_id_cdq");

            entity.Property(e => e.Id)
                .HasDefaultValueSql("(newsequentialid())", "df_entree_id")
                .HasColumnName("id");
            entity.Property(e => e.Actif)
                .HasDefaultValue(true, "df_entree_actif")
                .HasColumnName("actif");
            entity.Property(e => e.IdQuartier).HasColumnName("id_quartier");
            entity.Property(e => e.IdRue).HasColumnName("id_rue");
            entity.Property(e => e.IdCdq).HasColumnName("id_cdq");
            entity.Property(e => e.Numero)
                .HasMaxLength(20)
                .HasColumnName("numero");

            entity.HasOne(d => d.IdCdqNavigation).WithMany(p => p.Entrees)
                .HasForeignKey(d => d.IdCdq)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_entree_cdq");

            entity.HasOne(d => d.IdQuartierNavigation).WithMany(p => p.Entrees)
                .HasForeignKey(d => d.IdQuartier)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_entree_quartier");

            entity.HasOne(d => d.IdRueNavigation).WithMany(p => p.Entrees)
                .HasForeignKey(d => d.IdRue)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_entree_rue");
        });

        modelBuilder.Entity<Partie>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("pk_partie");

            entity.ToTable("partie");

            entity.HasIndex(e => e.Nom, "uq_partie_nom").IsUnique();

            entity.Property(e => e.Id)
                .HasDefaultValueSql("(newsequentialid())", "df_partie_id")
                .HasColumnName("id");
            entity.Property(e => e.Actif)
                .HasDefaultValue(true, "df_partie_actif")
                .HasColumnName("actif");
            entity.Property(e => e.Nom)
                .HasMaxLength(255)
                .HasColumnName("nom");
            entity.Property(e => e.Ordre).HasColumnName("ordre");
        });

        modelBuilder.Entity<Quartier>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("pk_quartier");

            entity.ToTable("quartier");

            entity.HasIndex(e => e.Nom, "uq_quartier_nom").IsUnique();

            entity.Property(e => e.Id)
                .HasDefaultValueSql("(newsequentialid())", "df_quartier_id")
                .HasColumnName("id");
            entity.Property(e => e.Nom)
                .HasMaxLength(255)
                .HasColumnName("nom");
        });

        modelBuilder.Entity<Rue>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("pk_rue");

            entity.ToTable("rue");

            entity.HasIndex(e => e.Nom, "uq_rue_nom").IsUnique();

            entity.Property(e => e.Id)
                .HasDefaultValueSql("(newsequentialid())", "df_rue_id")
                .HasColumnName("id");
            entity.Property(e => e.Nom)
                .HasMaxLength(255)
                .HasColumnName("nom");
        });

        modelBuilder.Entity<SousPartie>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("pk_sous_partie");

            entity.ToTable("sous_partie");

            entity.HasIndex(e => e.IdPartie, "ix_sous_partie_id_partie");

            entity.HasIndex(e => new { e.IdPartie, e.Nom }, "uq_sous_partie").IsUnique();

            entity.Property(e => e.Id)
                .HasDefaultValueSql("(newsequentialid())", "df_sous_partie_id")
                .HasColumnName("id");
            entity.Property(e => e.Actif)
                .HasDefaultValue(true, "df_sous_partie_actif")
                .HasColumnName("actif");
            entity.Property(e => e.IdPartie).HasColumnName("id_partie");
            entity.Property(e => e.Nom)
                .HasMaxLength(255)
                .HasColumnName("nom");
            entity.Property(e => e.Ordre).HasColumnName("ordre");

            entity.HasOne(d => d.IdPartieNavigation).WithMany(p => p.SousParties)
                .HasForeignKey(d => d.IdPartie)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_sous_partie_partie");
        });

        modelBuilder.Entity<Utilisateur>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("pk_utilisateur");

            entity.ToTable("utilisateur");

            entity.HasIndex(e => e.Email, "uq_utilisateur_email")
                .IsUnique()
                .HasFilter("([email] IS NOT NULL)");

            entity.HasIndex(e => e.EntraObjectId, "uq_utilisateur_entra")
                .IsUnique()
                .HasFilter("([entra_object_id] IS NOT NULL)");

            entity.Property(e => e.Id)
                .HasDefaultValueSql("(newsequentialid())", "df_utilisateur_id")
                .HasColumnName("id");
            entity.Property(e => e.Actif)
                .HasDefaultValue(true, "df_utilisateur_actif")
                .HasColumnName("actif");
            entity.Property(e => e.Email)
                .HasMaxLength(255)
                .HasColumnName("email");
            entity.Property(e => e.EntraObjectId).HasColumnName("entra_object_id");
            entity.Property(e => e.Nom)
                .HasMaxLength(255)
                .HasColumnName("nom");
            entity.Property(e => e.Prenom)
                .HasMaxLength(255)
                .HasColumnName("prenom");
            entity.Property(e => e.Role)
                .HasMaxLength(20)
                .HasDefaultValue("Auditeur", "df_utilisateur_role")
                .HasColumnName("role");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
