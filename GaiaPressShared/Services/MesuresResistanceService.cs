// GaiaPressShared/Services/MesureResistanceService.cs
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
    public class MesureResistanceService
    {
        private readonly GaiaPress_Db_Context _dbContext;

        /// <summary>
        /// Initialise une nouvelle instance de MesureResistanceService.
        /// </summary>
        /// <param name="dbContext">Contexte de base de données.</param>
        public MesureResistanceService(GaiaPress_Db_Context dbContext)
        {
            _dbContext = dbContext;
        }

        /// <summary>
        /// Récupère toutes les mesures d'étalonnage.
        /// </summary>
        /// <returns>Liste de toutes les mesures d'étalonnage.</returns>
        public async Task<List<MesureResistance>> GetAllMesureResistance()
        {
            return await _dbContext.ListeMesureEssaiResistanceDb.ToListAsync();
        }

        /// <summary>
        /// Récupère une mesure d'étalonnage par son indice.
        /// </summary>
        /// <param name="indice">Indice de la mesure d'étalonnage.</param>
        /// <returns>Mesure d'étalonnage correspondante ou null.</returns>
        public async Task<MesureResistance> GetMesureResistanceByIndice(int indice)
        {
            return await _dbContext.ListeMesureEssaiResistanceDb.FirstOrDefaultAsync(m => m.IndiceMesure == indice);
        }

        /// <summary>
        /// Récupère les mesures d'étalonnage par référence d'essai.
        /// </summary>
        /// <param name="refEssai">Référence de l'essai.</param>
        /// <returns>Liste des mesures d'étalonnage pour l'essai spécifié.</returns>
        public async Task<List<MesureResistance>> GetMesureResistanceByEssai(string refEssai)
        {
            return await _dbContext.ListeMesureEssaiResistanceDb
                .Where(m => m.RefEssai == refEssai)
                .ToListAsync();
        }

        /// <summary>
        /// Ajoute une mesure d'étalonnage.
        /// </summary>
        /// <param name="mesure">Mesure d'étalonnage à ajouter.</param>
        /// <returns>Mesure d'étalonnage ajoutée.</returns>
        public async Task<MesureResistance> AddMesureResistance(MesureResistance mesure)
        {
            _dbContext.ListeMesureEssaiResistanceDb.Add(mesure);
            await _dbContext.SaveChangesAsync();
            return mesure;
        }

        /// <summary>
        /// Met à jour une mesure d'étalonnage.
        /// </summary>
        /// <param name="indice">Indice de la mesure à mettre à jour.</param>
        /// <param name="mesure">Mesure d'étalonnage avec les nouvelles valeurs.</param>
        /// <returns>True si la mise à jour a réussi, False sinon.</returns>
        public async Task<bool> UpdateMesureResistance(int indice, MesureResistance mesure)
        {
            var existingMesure = await _dbContext.ListeMesureEssaiResistanceDb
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
            //existingMesure.ContrainteRadiale = mesure.ContrainteRadiale;
            //existingMesure.ContrainteVerticale = mesure.ContrainteVerticale;
            //existingMesure.Deformation = mesure.Deformation;

            await _dbContext.SaveChangesAsync();
            return true;
        }

        /// <summary>
        /// Supprime une mesure d'étalonnage par son indice.
        /// </summary>
        /// <param name="indice">Indice de la mesure à supprimer.</param>
        /// <returns>True si la suppression a réussi, False sinon.</returns>
        public async Task<bool> DeleteMesureResistance(int indice)
        {
            var mesureToDelete = await _dbContext.ListeMesureEssaiResistanceDb
                .FirstOrDefaultAsync(m => m.IndiceMesure == indice);

            if (mesureToDelete == null)
            {
                return false;
            }

            _dbContext.ListeMesureEssaiResistanceDb.Remove(mesureToDelete);
            await _dbContext.SaveChangesAsync();
            return true;
        }
    }
}
