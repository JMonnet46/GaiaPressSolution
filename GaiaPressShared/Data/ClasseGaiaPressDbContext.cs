// GaiaPress_Db_Context.cs
using GaiaPressShared.Interfaces;
using GaiaPressShared.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace GaiaPressShared.Data
{
    public class GaiaPress_Db_Context : DbContext, IGaiaPressDbContext
    {
        // DbSet publics (doivent correspondre exactement à ceux de l'interface)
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

        // Alias : le code existant utilise "ForagesDb" (ClasseListeForage.cs).
        // Pointe vers le même DbSet => aucune table dupliquée côté EF Core.
        public DbSet<UnForage> ForagesDb => LesForagesDb;

        // Constructeur (inchangé)
        public GaiaPress_Db_Context(DbContextOptions<GaiaPress_Db_Context> options) : base(options)
        {
        }

        // OnModelCreating (inchangé)
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // ... (ton code existant)
        }

        // Implémentation explicite des méthodes de l'interface
        public new EntityEntry<TEntity> Entry<TEntity>(TEntity entity) where TEntity : class
        {
            return base.Entry(entity);
        }

        public new Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            return base.SaveChangesAsync(cancellationToken);
        }

        public new int SaveChanges()
        {
            return base.SaveChanges();
        }
    }
}