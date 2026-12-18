// IGaiaPressDbContext.cs
using GaiaPressShared.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using System.Threading;
using System.Threading.Tasks;

namespace GaiaPressShared.Interfaces
{
    /// <summary>
    /// Interface pour l'accès aux données via Entity Framework Core.
    /// </summary>
    public interface IGaiaPressDbContext
    {
        // DbSet pour chaque entité
        DbSet<UnForage> LesForagesDb { get; set; }
        DbSet<UnChantier> LesChantiersDb { get; set; }
        DbSet<Essai_Forage> ListeEssaiForageDb { get; set; }
        DbSet<MesureEssaiForage> ListeMesureEssaiForageDb { get; set; }
        DbSet<Essai_Expansion> ListeEssaiExpansionsDb { get; set; }
        DbSet<MesureExpansion> ListeMesureEssaiExpansionsDb { get; set; }
        DbSet<Essai_Resistance> ListeEssaiResistanceDb { get; set; }
        DbSet<MesureResistance> ListeMesureEssaiResistanceDb { get; set; }
        DbSet<Sol> ListeSolDb { get; set; }
        DbSet<Sonde> ListeSondeDb { get; set; }

        // Méthodes Entity Framework Core
        EntityEntry<TEntity> Entry<TEntity>(TEntity entity) where TEntity : class;
        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
        int SaveChanges();
    }
}