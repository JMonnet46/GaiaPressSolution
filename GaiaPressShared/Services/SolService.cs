using GaiaPressShared.Interfaces;
using GaiaPressShared.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Linq;
using System.Data;

namespace GaiaPressShared.Services
{
    /// <summary>
    /// Service pour la gestion des sols.
    /// </summary>
    public class SolService : ISolService
    {
        private readonly GaiaPressShared.Interfaces.IGaiaPressDbContext _dbContext;

        /// <summary>
        /// Initialise une nouvelle instance de SolService.
        /// </summary>
        /// <param name="dbContext">Contexte de base de données.</param>
        public SolService(IGaiaPressDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        /// <summary>
        /// Récupère tous les sols.
        /// </summary>
        /// <returns>Liste de tous les sols.</returns>
        public async Task<List<Sol>> GetAllSols()
        {
            return await _dbContext.ListeSolDb.ToListAsync();
        }

        /// <summary>
        /// Récupère un sol par sa référence.
        /// </summary>
        /// <param name="refSol">Référence du sol.</param>
        /// <returns>Sol correspondant ou null.</returns>
        public async Task<Sol> GetSolByRefSol(string refSol)
        {
            return await _dbContext.ListeSolDb.FirstOrDefaultAsync(s => s.RefSol == refSol);
        }

        /// <summary>
        /// Ajoute un nouveau sol.
        /// </summary>
        /// <param name="sol">Sol à ajouter.</param>
        /// <returns>Sol ajouté.</returns>
        public async Task<Sol> AddSol(Sol sol)
        {
            _dbContext.ListeSolDb.Add(sol);
            await _dbContext.SaveChangesAsync();
            return sol;
        }

        /// <summary>
        /// Met à jour un sol existant.
        /// </summary>
        /// <param name="refSol">Référence du sol à mettre à jour.</param>
        /// <param name="sol">Sol avec les nouvelles valeurs.</param>
        /// <returns>True si la mise à jour a réussi, False sinon.</returns>
        public async Task<bool> UpdateSol(string refSol, Sol sol)
        {
            var existingSol = await _dbContext.ListeSolDb.FirstOrDefaultAsync(s => s.RefSol == refSol);

            if (existingSol == null)
            {
                return false;
            }

            // Mise à jour des propriétés (remplacement des valeurs)
            _dbContext.Entry(existingSol).CurrentValues.SetValues(sol);
            await _dbContext.SaveChangesAsync();
            return true;
        }

        /// <summary>
        /// Supprime un sol par sa référence.
        /// </summary>
        /// <param name="refSol">Référence du sol à supprimer.</param>
        /// <returns>True si la suppression a réussi, False sinon.</returns>
        public async Task<bool> DeleteSolByRefSol(string refSol)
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
        /// Supprime tous les sols associés à un Chantier.
        /// </summary>
        /// <param name="RefChantier">Référence du Chantier.</param>
        /// <returns>True si la suppression a réussi, False sinon.</returns>
        //public async Task<bool> DeleteSolsByRefChantier(string RefChantier)
        //{
        //    var solsToDelete = await _dbContext.ListeSolDb.Where(s => s.RefChantier == RefChantier).ToListAsync();

        //    if (solsToDelete.Count == 0)
        //    {
        //        return false;
        //    }

        //    _dbContext.ListeSolDb.RemoveRange(solsToDelete);
        //    await _dbContext.SaveChangesAsync();
        //    return true;
        //}
    }
}