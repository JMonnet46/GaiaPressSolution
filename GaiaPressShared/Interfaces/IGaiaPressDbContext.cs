// GaiaPressShared/Data/IGaiaPressDbContext.cs
using Microsoft.EntityFrameworkCore;
using GaiaPressShared.Models;
using System.Threading;
using System.Threading.Tasks;

namespace GaiaPressShared.Interfaces
{
    public interface IGaiaPressDbContext
    {
        DbSet<Sol> ListeSolDb { get; set; }
        DbSet<Effort_Forage> Effort_Forage { get; set; }
        DbSet<EssaiForage> EssaiForageDb { get; set; }
        DbSet<EssaiResistance> EssaiResistanceDb { get; set; }
        DbSet<Probe> ListeSondeDb { get; set; }
        // Ajoute ici les autres DbSet nécessaires

        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    }
}