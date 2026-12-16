using CentreFormation.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;

namespace CentreFormation.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
    : IdentityDbContext<ApplicationUser>(options)
{
    public DbSet<Personne> Personnes => Set<Personne>();

    public DbSet<Stagiaire> Stagiaires => Set<Stagiaire>();

    public DbSet<Employe> Employes => Set<Employe>();

    public DbSet<Formateur> Formateurs => Set<Formateur>();

    public DbSet<Salle> Salles => Set<Salle>();

    public DbSet<Formation> Formations => Set<Formation>();

    public DbSet<Inscription> Inscriptions => Set<Inscription>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Personne>()
            .HasDiscriminator<string>("TypePersonne")
            .HasValue<Personne>("Personne")
            .HasValue<Stagiaire>("Stagiaire")
            .HasValue<Employe>("Employe")
            .HasValue<Formateur>("Formateur");

        modelBuilder.Entity<Personne>()
            .HasIndex(personne => personne.Email)
            .IsUnique();

        modelBuilder.Entity<Stagiaire>()
            .HasIndex(stagiaire => stagiaire.CNE)
            .IsUnique();

        modelBuilder.Entity<Formation>()
            .HasOne(formation => formation.Salle)
            .WithMany(salle => salle.Formations)
            .HasForeignKey(formation => formation.SalleId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Formation>()
            .HasOne(formation => formation.Formateur)
            .WithMany(formateur => formateur.Formations)
            .HasForeignKey(formation => formation.FormateurId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Inscription>()
            .HasOne(inscription => inscription.Stagiaire)
            .WithMany(stagiaire => stagiaire.Inscriptions)
            .HasForeignKey(inscription => inscription.StagiaireId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Inscription>()
            .HasOne(inscription => inscription.Formation)
            .WithMany(formation => formation.Inscriptions)
            .HasForeignKey(inscription => inscription.FormationId)
            .OnDelete(DeleteBehavior.Restrict);

        // Un seul dossier actif par stagiaire et par formation : les inscriptions
        // annulées restent dans l'historique sans bloquer une réinscription.
        modelBuilder.Entity<Inscription>()
            .HasIndex(inscription => new { inscription.StagiaireId, inscription.FormationId })
            .IsUnique()
            .HasFilter($"\"Statut\" <> '{StatutsInscription.Annulee}'");
    }
}
