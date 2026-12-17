//using GaiaPressShared.Data;
//using GaiaPressShared.Models;
using GaiaPressShared.Models;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Emit;

namespace GaiaPressShared.Data
{
    public class GaiaPress_Db_Context : DbContext
    {
        // Public DbSet<Essai_Forage> Essais { get; set; }
        public DbSet<UnForage> LesForagesDb { get; set; }
        public DbSet<UnChantier> LesChantiersDb { get; set; }
        public DbSet<Essai_Forage> ListeEssaiForageDb { get; set; }
        public DbSet<MesureEssaiForage> ListeMesureEssaiForageDb { get; set; }
        public DbSet<Essai_Expansion> ListeEssaiExpansionsDb { get; set; }
        public DbSet<MesureExpansion> ListeMesureEssaiExpansionsDb { get; set; }
        public DbSet<Essai_Resistance> ListeEssaiResistanceDb { get; set; }
        public DbSet<MesureResistance> ListeMesureEssaiResistanceDb { get; set; }
        public DbSet<Sol> ListeSolDb { get; set; }
        public DbSet<Sonde> ListeSondeDb { get; set; }

        public GaiaPress_Db_Context(DbContextOptions<GaiaPress_Db_Context> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ListeSondeDb : la classe Sonde est la ligne stockée dans cette table.
            modelBuilder.Entity<Sonde>(entity =>
            {
                entity.ToTable("ListeSondeDb", "dbo");
                entity.HasKey(s => s.RefSonde);
            });

            // La collection métier ListSondes n'est pas une relation SQL.
            // Sans FK/navigation déclarée sur Sonde, la convention EF crée ici
            // une FK shadow UnChantierRefChantier sur Sonde.
            modelBuilder.Entity<UnChantier>(entity =>
            {
                entity.Ignore(c => c.ListSondes);
            });

            // Relation UnForage -> UnChantier via la FK RefChantier
            modelBuilder.Entity<UnForage>(entity =>
            {
                entity.HasOne(f => f.Chantier)
                      .WithMany(c => c.ListForages)
                      .HasForeignKey(f => f.RefChantier);
            });

            modelBuilder.Entity<Essai_Forage>(entity =>
            {
                entity.ToTable("ListeEssaiForageDb", "dbo");
                entity.HasKey(e => e.RefEssai);

                // Propriétés de la classe non présentes dans la table SQL
                entity.Ignore(e => e.Ie);
                entity.Ignore(e => e.Pe);
                entity.Ignore(e => e.Ds);
                entity.Ignore(e => e.MonSol);
                entity.Ignore(e => e.MaSonde);
                entity.Ignore(e => e.Mesures);
                entity.Ignore(e => e.MaResistance);
                entity.Ignore(e => e.MaExpansion);
                entity.Ignore(e => e.EventsSuspendus);
                entity.Ignore(e => e.IsSaved);

                // Relation vers UnForage (clé étrangère RefForage)
                entity.HasOne(e => e.Forage)
                      .WithMany(f => f.Essais)
                      .HasForeignKey(e => e.RefForage);

                // Relation vers UnChantier (clé étrangère RefChantier)
                entity.HasOne(e => e.Chantier)
                      .WithMany(c => c.ListEssaiForages)
                      .HasForeignKey(e => e.RefChantier);
            });

            // ListeEssaiResistancesDb : la vraie colonne FK est MySondeResistanceRefSonde
            modelBuilder.Entity<Essai_Resistance>(entity =>
            {
                entity.ToTable("ListeEssaiResistancesDb", "dbo");
                entity.HasKey(e => e.RefEssai);

                // Mappe la colonne shadow générée par la navigation vers la vraie colonne SQL
                entity.Property<string>("MaSondeResistanceRefSonde")
                      .HasColumnName("MySondeResistanceRefSonde");
            });

            // ListeMesureEssaiResistanceDb
            modelBuilder.Entity<MesureResistance>(entity =>
            {
                entity.ToTable("ListeMesureResistanceDb", "dbo");
                entity.HasKey(m => m.Ind);
            });

            modelBuilder.Entity<Essai_Forage>(entity =>
            {
                entity.Property(e => e.RefEntreprise) // <-- Remplace Entreprise par RefEntreprise
                      .IsRequired()
                      .HasMaxLength(100);
            });

            // modelBuilder.Entity<Utilisateur>(entity =>
            // {
            //     entity.Property(u => u.RefEntreprise) // <-- Remplace Entreprise par RefEntreprise
            //           .IsRequired()
            //           .HasMaxLength(100);
            // });
        }
    }
}