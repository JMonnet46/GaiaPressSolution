using GaiaPressShared.Data;
using GaiaPressShared.interfaces;
using GaiaPressShared.Interfaces;
using GaiaPressShared.Models;
using GaiaPressShared.Services; // Pour AuthService
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace GaiaPressShared.Services
{
    /// <summary>
    /// Service pour la gestion des essais de résistance.
    /// </summary>
    public class EssaiResistanceService : IEssaiResistanceService
    {
        private readonly GaiaPress_Db_Context _dbContext;
        private readonly AuthService _authService; // Injection de AuthService

        /// <summary>
        /// Initialise une nouvelle instance de EssaiResistanceService.
        /// </summary>
        /// <param name="dbContext">Contexte de base de données.</param>
        /// <param name="authService">Service d'authentification pour récupérer RefEntreprise.</param>
        public EssaiResistanceService(
            GaiaPress_Db_Context dbContext,
            AuthService authService)
        {
            _dbContext = dbContext;
            _authService = authService;
        }

        /// <summary>
        /// Récupère tous les essais de résistance.
        /// </summary>
        /// <returns>Liste de tous les essais de résistance.</returns>
        public async Task<List<Essai_Resistance>> GetAllEssaisResistanceAsync()
        {
            var currentRefEntreprise = _authService.CurrentRefEntreprise;
            return await _dbContext.ListeEssaiResistanceDb
                .Where(e => e.RefEntreprise == currentRefEntreprise)
                .ToListAsync();
        }

        /// <summary>
        /// Récupère un essai de résistance par sa référence.
        /// </summary>
        /// <param name="refEssai">Référence de l'essai de résistance.</param>
        /// <returns>Essai de résistance correspondant ou null.</returns>
        public async Task<Essai_Resistance> GetEssaiResistanceByRefAsync(string refEssai)
        {
            var currentRefEntreprise = _authService.CurrentRefEntreprise;
            return await _dbContext.ListeEssaiResistanceDb
                .FirstOrDefaultAsync(e => e.RefEssai == refEssai && e.RefEntreprise == currentRefEntreprise);
        }

        /// <summary>
        /// Ajoute un essai de résistance.
        /// </summary>
        /// <param name="essai">Essai de résistance à ajouter.</param>
        /// <returns>Essai de résistance ajouté.</returns>
        public async Task<Essai_Resistance> AddEssaiResistanceAsync(Essai_Resistance essai)
        {
            essai.RefEntreprise = _authService.CurrentRefEntreprise; // <-- Ajout de RefEntreprise
            _dbContext.ListeEssaiResistanceDb.Add(essai);
            await _dbContext.SaveChangesAsync();
            return essai;
        }

        /// <summary>
        /// Met à jour un essai de résistance.
        /// </summary>
        /// <param name="refEssai">Référence de l'essai à mettre à jour.</param>
        /// <param name="essai">Essai de résistance avec les nouvelles valeurs.</param>
        /// <returns>True si la mise à jour a réussi, False sinon.</returns>
        public async Task<bool> UpdateEssaiResistanceAsync(string refEssai, Essai_Resistance essai)
        {
            var existingEssai = await _dbContext.ListeEssaiResistanceDb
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
        /// Supprime un essai de résistance par sa référence.
        /// </summary>
        /// <param name="refEssai">Référence de l'essai à supprimer.</param>
        /// <returns>True si la suppression a réussi, False sinon.</returns>
        public async Task<bool> DeleteEssaiResistanceAsync(string refEssai)
        {
            var essaiToDelete = await _dbContext.ListeEssaiResistanceDb
                .FirstOrDefaultAsync(e => e.RefEssai == refEssai && e.RefEntreprise == _authService.CurrentRefEntreprise);

            if (essaiToDelete == null)
            {
                return false;
            }

            _dbContext.ListeEssaiResistanceDb.Remove(essaiToDelete);
            await _dbContext.SaveChangesAsync();
            return true;
        }

        /// <summary>
        /// Récupère les essais de résistance par référence de essai.
        /// </summary>
        /// <param name="refEssai">Référence de l'essai.</param>
        /// <returns>Liste des essais de résistance pour l'essai spécifié.</returns>
        public async Task<List<Essai_Resistance>> GetEssaisResistanceByRefEssaiAsync(string refEssai)
        {
            var currentRefEntreprise = _authService.CurrentRefEntreprise;
            return await _dbContext.ListeEssaiResistanceDb
                .Where(e => e.RefEssai == refEssai && e.RefEntreprise == currentRefEntreprise)
                .ToListAsync();
        }

        /// <summary>
        /// Récupère les essais de résistance par référence de sonde.
        /// </summary>
        /// <param name="refSonde">Référence de la sonde.</param>
        /// <returns>Liste des essais de résistance pour la sonde spécifiée.</returns>
        public async Task<List<Essai_Resistance>> GetEssaisResistanceByRefSondeAsync(string refSonde)
        {
            var currentRefEntreprise = _authService.CurrentRefEntreprise;
            return await _dbContext.ListeEssaiResistanceDb
                .Where(e => e.RefSonde == refSonde && e.RefEntreprise == currentRefEntreprise)
                .ToListAsync();
        }

        /// <summary>
        /// Récupère les essais de résistance par référence d'entreprise.
        /// </summary>
        /// <param name="refEntreprise">Référence de l'entreprise.</param>
        /// <returns>Liste des essais de résistance pour l'entreprise spécifiée.</returns>
        public async Task<List<Essai_Resistance>> GetEssaisResistanceByRefEntrepriseAsync(string refEntreprise)
        {
            return await _dbContext.ListeEssaiResistanceDb
                .Where(e => e.RefEntreprise == refEntreprise)
                .ToListAsync();
        }
    }
}