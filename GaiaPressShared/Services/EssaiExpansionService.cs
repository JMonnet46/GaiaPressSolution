using GaiaPressShared.Interfaces;
using GaiaPressShared.Models;
using GaiaPressShared.Data;
using Microsoft.EntityFrameworkCore;
using GaiaPressShared.Services; // Pour AuthService
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace GaiaPressShared.Services
{
    /// <summary>
    /// Service pour la gestion des essais d'expansion.
    /// </summary>
    public class EssaiExpansionService : IEssaiExpansionService
    {
        private readonly GaiaPress_Db_Context _dbContext;
        private readonly AuthService _authService; // Injection de AuthService

        /// <summary>
        /// Initialise une nouvelle instance de EssaiExpansionService.
        /// </summary>
        /// <param name="dbContext">Contexte de base de données.</param>
        /// <param name="authService">Service d'authentification pour récupérer RefEntreprise.</param>
        public EssaiExpansionService(
            GaiaPress_Db_Context dbContext,
            AuthService authService)
        {
            _dbContext = dbContext;
            _authService = authService;
        }

        /// <summary>
        /// Récupère tous les essais d'expansion.
        /// </summary>
        /// <returns>Liste de tous les essais d'expansion.</returns>
        public async Task<List<Essai_Expansion>> GetAllEssaisExpansionAsync()
        {
            var currentRefEntreprise = _authService.CurrentRefEntreprise;
            return await _dbContext.ListeEssaiExpansionsDb
                .Where(e => e.RefEntreprise == currentRefEntreprise)
                .ToListAsync();
        }

        /// <summary>
        /// Récupère un essai d'expansion par sa référence.
        /// </summary>
        /// <param name="refEssai">Référence de l'essai d'expansion.</param>
        /// <returns>Essai d'expansion correspondant ou null.</returns>
        public async Task<Essai_Expansion> GetEssaiExpansionByRefAsync(string refEssai)
        {
            var currentRefEntreprise = _authService.CurrentRefEntreprise;
            return await _dbContext.ListeEssaiExpansionsDb
                .FirstOrDefaultAsync(e => e.RefEssai == refEssai && e.RefEntreprise == currentRefEntreprise);
        }

        /// <summary>
        /// Ajoute un essai d'expansion.
        /// </summary>
        /// <param name="essai">Essai d'expansion à ajouter.</param>
        /// <returns>Essai d'expansion ajouté.</returns>
        public async Task<Essai_Expansion> AddEssaiExpansionAsync(Essai_Expansion essai)
        {
            essai.RefEntreprise = _authService.CurrentRefEntreprise; // <-- Ajout de RefEntreprise
            _dbContext.ListeEssaiExpansionsDb.Add(essai);
            await _dbContext.SaveChangesAsync();
            return essai;
        }

        /// <summary>
        /// Met à jour un essai d'expansion.
        /// </summary>
        /// <param name="refEssai">Référence de l'essai à mettre à jour.</param>
        /// <param name="essai">Essai d'expansion avec les nouvelles valeurs.</param>
        /// <returns>True si la mise à jour a réussi, False sinon.</returns>
        public async Task<bool> UpDateEssaiExpansionAsync(string refEssai, Essai_Expansion essai)
        {
            var existingEssai = await _dbContext.ListeEssaiExpansionsDb
                .FirstOrDefaultAsync(e => e.RefEssai == refEssai && e.RefEntreprise == _authService.CurrentRefEntreprise);

            if (existingEssai == null)
            {
                return false;
            }

            // Mise à jour des propriétés
            _dbContext.Entry(existingEssai).CurrentValues.SetValues(essai);
            await _dbContext.SaveChangesAsync();
            return true;
        }

        /// <summary>
        /// Supprime un essai d'expansion par sa référence.
        /// </summary>
        /// <param name="refEssai">Référence de l'essai à supprimer.</param>
        /// <returns>True si la suppression a réussi, False sinon.</returns>
        public async Task<bool> DeleteEssaiExpansionAsync(string refEssai)
        {
            var essaiToDelete = await _dbContext.ListeEssaiExpansionsDb
                .FirstOrDefaultAsync(e => e.RefEssai == refEssai && e.RefEntreprise == _authService.CurrentRefEntreprise);

            if (essaiToDelete == null)
            {
                return false;
            }

            _dbContext.ListeEssaiExpansionsDb.Remove(essaiToDelete);
            await _dbContext.SaveChangesAsync();
            return true;
        }

        /// <summary>
        /// Récupère les essais d'expansion par référence de essai.
        /// </summary>
        /// <param name="refEssai">Référence de l'essai.</param>
        /// <returns>Liste des essais d'expansion pour l'essai spécifié.</returns>
        public async Task<List<Essai_Expansion>> GetEssaisExpansionByRefEssaiAsync(string refEssai)
        {
            var currentRefEntreprise = _authService.CurrentRefEntreprise;
            return await _dbContext.ListeEssaiExpansionsDb
                .Where(e => e.RefEssai == refEssai && e.RefEntreprise == currentRefEntreprise)
                .ToListAsync();
        }

        /// <summary>
        /// Récupère les essais d'expansion par référence de sonde.
        /// </summary>
        /// <param name="refSonde">Référence de la sonde.</param>
        /// <returns>Liste des essais d'expansion pour la sonde spécifiée.</returns>
        public async Task<List<Essai_Expansion>> GetEssaisExpansionByRefSondeAsync(string refSonde)
        {
            var currentRefEntreprise = _authService.CurrentRefEntreprise;
            return await _dbContext.ListeEssaiExpansionsDb
                .Where(e => e.RefSonde == refSonde && e.RefEntreprise == currentRefEntreprise)
                .ToListAsync();
        }

        /// <summary>
        /// Récupère les essais d'expansion par référence d'entreprise.
        /// </summary>
        /// <param name="refEntreprise">Référence de l'entreprise.</param>
        /// <returns>Liste des essais d'expansion pour l'entreprise spécifiée.</returns>
        public async Task<List<Essai_Expansion>> GetEssaisExpansionByRefEntrepriseAsync(string refEntreprise)
        {
            return await _dbContext.ListeEssaiExpansionsDb
                .Where(e => e.RefEntreprise == refEntreprise)
                .ToListAsync();
        }
    }
}
