// GaiaPressShared/Services/MesureExpansionService.cs
using GaiaPressShared.Data;
using GaiaPressShared.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace GaiaPressShared.Services
{
    /// <summary>
    /// Service pour la gestion des mesures d'étalonnage.
    /// </summary>
    public class MesuresExpansionService
    {
        private readonly GaiaPress_Db_Context _dbContext;

        /// <summary>
        /// Initialise une nouvelle instance de MesureExpansionService.
        /// </summary>
        /// <param name="dbContext">Contexte de base de données.</param>
        public MesuresExpansionService(GaiaPress_Db_Context dbContext)
        {
            _dbContext = dbContext;
        }

        /// <summary>
        /// Récupère toutes les mesures d'étalonnage.
        /// </summary>
        /// <returns>Liste de toutes les mesures d'étalonnage.</returns>
        public async Task<List<MesureExpansion>> GetAllMesureExpansion()
        {
            return await _dbContext.ListeMesureEssaiExpansionsDb.ToListAsync();
        }

        /// <summary>
        /// Récupère une mesure d'étalonnage par son indice.
        /// </summary>
        /// <param name="indice">Indice de la mesure d'étalonnage.</param>
        /// <returns>Mesure d'étalonnage correspondante ou null.</returns>
        public async Task<MesureExpansion> GetMesureEtalonnageByIndice(int indice)
        {
            return await _dbContext.ListeMesureEssaiExpansionsDb.FirstOrDefaultAsync(m => m.IndiceMesure == indice);
        }

        /// <summary>
        /// Récupère les mesures d'étalonnage par référence d'essai.
        /// </summary>
        /// <param name="refEssai">Référence de l'essai.</param>
        /// <returns>Liste des mesures d'étalonnage pour l'essai spécifié.</returns>
        public async Task<List<MesureExpansion>> GetMesureExpansionByEssai(string refEssai)
        {
            return await _dbContext.ListeMesureEssaiExpansionsDb
                .Where(m => m.RefEssai == refEssai)
                .ToListAsync();
        }

        /// <summary>
        /// Ajoute une mesure d'étalonnage.
        /// </summary>
        /// <param name="mesure">Mesure d'étalonnage à ajouter.</param>
        /// <returns>Mesure d'étalonnage ajoutée.</returns>
        public async Task<MesureExpansion> AddMesureEtalonnage(MesureExpansion mesure)
        {
            _dbContext.ListeMesureEssaiExpansionsDb.Add(mesure);
            await _dbContext.SaveChangesAsync();
            return mesure;
        }

        /// <summary>
        /// Met à jour une mesure d'étalonnage.
        /// </summary>
        /// <param name="indice">Indice de la mesure à mettre à jour.</param>
        /// <param name="mesure">Mesure d'étalonnage avec les nouvelles valeurs.</param>
        /// <returns>True si la mise à jour a réussi, False sinon.</returns>
        public async Task<bool> UpdateMesureEtalonnage(int indice, MesureExpansion mesure)
        {
            var existingMesure = await _dbContext.ListeMesureEssaiExpansionsDb
                .FirstOrDefaultAsync(m => m.IndiceMesure == indice);

            if (existingMesure == null)
            {
                return false;
            }

            // Mise à jour des propriétés
            existingMesure.RefEssai = mesure.RefEssai;
            existingMesure.IndiceMesure = mesure.IndiceMesure;
            existingMesure.Pression = mesure.Pression;
            existingMesure.Volume = mesure.Volume;
            //existingMesure.Expansion = mesure.Expansion;
            //existingMesure.Deformation = mesure.Deformation;

            await _dbContext.SaveChangesAsync();
            return true;
        }

        /// <summary>
        /// Supprime une mesure d'étalonnage par son indice.
        /// </summary>
        /// <param name="indice">Indice de la mesure à supprimer.</param>
        /// <returns>True si la suppression a réussi, False sinon.</returns>
        public async Task<bool> DeleteMesureEtalonnage(int indice)
        {
            var mesureToDelete = await _dbContext.ListeMesureEssaiExpansionsDb
                .FirstOrDefaultAsync(m => m.IndiceMesure == indice);

            if (mesureToDelete == null)
            {
                return false;
            }

            _dbContext.ListeMesureEssaiExpansionsDb.Remove(mesureToDelete);
            await _dbContext.SaveChangesAsync();
            return true;
        }
    }
}
