using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GaiaPressShared.Services;
using GaiaPressShared.Data;
using GaiaPressShared.Models;
using System.Threading.Tasks;

namespace GaiaPressShared.Logic
{
    /// <summary>
    /// Logique métier pour la gestion des sondes (Probes).
    /// </summary>
    public class SondeLogic : ControllerBase
    {
        private readonly GaiaPress_Db_Context _dbContext;
        private readonly SondeService _sondeService;

        /// <summary>
        /// Initialise une nouvelle instance de SondeLogic.
        /// </summary>
        /// <param name="sondeService">Service pour les sondes.</param>
        /// <param name="dbContext">Contexte de base de données.</param>
        public SondeLogic(SondeService sondeService, GaiaPress_Db_Context dbContext)
        {
            _sondeService = sondeService;
            _dbContext = dbContext;
        }

        /// <summary>
        /// Récupère toutes les sondes avec une logique métier spécifique.
        /// </summary>
        /// <returns>Liste de toutes les sondes.</returns>
        public async Task<IActionResult> GetAllProbes()
        {
            try
            {
                var probes = await _sondeService.GetAllProbes();
                return Ok(probes);
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = $"Erreur lors de la récupération des sondes : {ex.Message}" });
            }
        }

        /// <summary>
        /// Récupère une sonde par sa référence avec une logique métier spécifique.
        /// </summary>
        /// <param name="refProbe">Référence de la sonde.</param>
        /// <returns>Sonde correspondante ou NotFound.</returns>
        public async Task<IActionResult> GetProbeByRef(string refProbe)
        {
            try
            {
                var probe = await _sondeService.GetProbeByRef(refProbe);
                if (probe == null)
                {
                    return NotFound(new { Message = $"Sonde avec la référence {refProbe} introuvable." });
                }
                return Ok(probe);
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = $"Erreur lors de la récupération de la sonde : {ex.Message}" });
            }
        }

        /// <summary>
        /// Ajoute une nouvelle sonde avec une logique métier spécifique.
        /// </summary>
        /// <param name="probe">Sonde à ajouter.</param>
        /// <returns>Sonde ajoutée ou BadRequest en cas d'erreur.</returns>
        public async Task<IActionResult> AddProbe(Sonde probe)
        {
            try
            {
                // Logique métier spécifique avant l'ajout
                if (string.IsNullOrEmpty(probe.RefSonde))
                {
                    return BadRequest(new { Message = "La référence de la sonde ne peut pas être vide." });
                }

                if (string.IsNullOrEmpty(probe.TypeSonde))
                {
                    probe.TypeSonde = "Inconnu";
                }

                var newProbe = await _sondeService.AddProbe(probe);
                return CreatedAtAction(nameof(GetProbeByRef), new { refProbe = probe.RefSonde }, probe);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { Message = ex.Message });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = $"Erreur lors de l'ajout de la sonde : {ex.Message}" });
            }
        }

        /// <summary>
        /// Met à jour une sonde avec une logique métier spécifique.
        /// </summary>
        /// <param name="refProbe">Référence de la sonde à mettre à jour.</param>
        /// <param name="probe">Sonde avec les nouvelles valeurs.</param>
        /// <returns>Ok si la mise à jour a réussi, NotFound ou BadRequest sinon.</returns>
        public async Task<IActionResult> UpdateProbe(string refProbe, Sonde probe)
        {
            try
            {
                // Logique métier spécifique avant la mise à jour
                if (string.IsNullOrEmpty(probe.TypeSonde))
                {
                    probe.TypeSonde = "Inconnu";
                }

                await _sondeService.UpdateSonde(probe);
                return Ok(new { Message = "Sonde mise à jour avec succès." });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = $"Erreur lors de la mise à jour de la sonde : {ex.Message}" });
            }
        }

        /// <summary>
        /// Supprime une sonde par sa référence avec une logique métier spécifique.
        /// </summary>
        /// <param name="refProbe">Référence de la sonde à supprimer.</param>
        /// <returns>Ok si la suppression a réussi, NotFound sinon.</returns>
        public async Task<IActionResult> DeleteProbe(string refProbe)
        {
            try
            {
                await _sondeService.DeleteSonde(refProbe);
                return Ok(new { Message = $"Sonde {refProbe} supprimée avec succès." });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = $"Erreur lors de la suppression de la sonde : {ex.Message}" });
            }
        }
    }
}