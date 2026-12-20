using GaiaPressShared.Interfaces;
using GaiaPressShared.Models;
using Microsoft.EntityFrameworkCore;

namespace GaiaPressShared.Services
{
    /// <summary>
    /// Service pour la gestion des sols.
    /// </summary>
    public class SolService : ISolService
    {
        private readonly IGaiaPressDbContext _dbContext;

        public SolService(IGaiaPressDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        /// <summary>
        /// Récupère tous les sols.
        /// </summary>
        public async Task<List<Sol>> GetAllSols()
        {
            return await _dbContext.ListeSolDb.ToListAsync();
        }

        /// <summary>
        /// Récupère un sol par sa référence.
        /// </summary>
        public async Task<Sol?> GetSolByRefSol(string refSol)
        {
            return await _dbContext.ListeSolDb.FirstOrDefaultAsync(s => s.RefSol == refSol);
        }

        /// <summary>
        /// Ajoute un nouveau sol.
        /// </summary>
        public async Task<Sol> AddSol(Sol sol)
        {
            _dbContext.ListeSolDb.Add(sol);
            await _dbContext.SaveChangesAsync();
            return sol;
        }

        /// <summary>
        /// Met à jour un sol existant.
        /// </summary>
        public async Task<bool> UpdateSol(string refSol, Sol sol)
        {
            var existingSol = await _dbContext.ListeSolDb.FirstOrDefaultAsync(s => s.RefSol == refSol);

            if (existingSol == null)
            {
                return false;
            }

            _dbContext.Entry(existingSol).CurrentValues.SetValues(sol);
            await _dbContext.SaveChangesAsync();
            return true;
        }

        /// <summary>
        /// Supprime un sol par sa référence.
        /// </summary>
        public async Task<bool> DeleteSol(string refSol)
        {
            var solToDelete = await _dbContext.ListeSolDb.FirstOrDefaultAsync(s => s.RefSol == refSol);

            if (solToDelete == null)
            {
                return false;
            }

            _dbContext.ListeSolDb.Remove(solToDelete);
            await _dbContext.SaveChangesAsync();
            return true;
        }

        /// <summary>
        /// Supprime un sol par sa référence (alias historique).
        /// </summary>
        public async Task<bool> DeleteSolByRefSol(string refSol)
        {
            return await DeleteSol(refSol);
        }

        /// <summary>
        /// Supprime tous les sols associés à un Chantier.
        /// </summary>
        public async Task<bool> DeleteSolsByRefChantier(string refChantier)
        {
            var solsToDelete = await _dbContext.ListeSolDb
                .Where(s => s.RefChantier == refChantier)
                .ToListAsync();

            if (solsToDelete.Count == 0)
            {
                return false;
            }

            _dbContext.ListeSolDb.RemoveRange(solsToDelete);
            await _dbContext.SaveChangesAsync();
            return true;
        }
    }
}