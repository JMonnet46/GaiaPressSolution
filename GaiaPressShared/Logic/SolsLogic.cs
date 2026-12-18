using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GaiaPressShared.Services;
using GaiaPressShared.Data;
using GaiaPressShared.Models;
using System.Threading.Tasks;

namespace GaiaPressShared.Services
{
    /// <summary>
    /// Logique métier pour la gestion des sols.
    /// </summary>
    public class SolsLogic : ControllerBase
    {
        private readonly SolService _solService;
        private readonly GaiaPress_Db_Context _dbContext;

        /// <summary>
        /// Initialise une nouvelle instance de SolsLogic.
        /// </summary>
        /// <param name="solService">Service pour les sols.</param>
        /// <param name="dbContext">Contexte de base de données.</param>
        public SolsLogic(SolService solService, GaiaPress_Db_Context dbContext)
        {
            _solService = solService;
            _dbContext = dbContext;
        }

        /// <summary>
        /// Récupère tous les sols avec une logique métier spécifique.
        /// </summary>
        /// <returns>Liste de tous les sols.</returns>
        public async Task<IActionResult> GetAllSols()
        {
            try
            {
                var sols = await _solService.GetAllSols();
                return Ok(sols);
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = $"Erreur lors de la récupération des sols : {ex.Message}" });
            }
        }

        /// <summary>
        /// Récupère un sol par sa référence avec une logique métier spécifique.
        /// </summary>
        /// <param name="refSol">Référence du sol.</param>
        /// <returns>Sol correspondant ou NotFound.</returns>
        public async Task<IActionResult> GetSolByRef(string refSol)
        {
            try
            {
                var sol = await _solService.GetSolByRefSol(refSol);
                if (sol == null)
                {
                    return NotFound(new { Message = $"Sol avec la référence {refSol} introuvable." });
                }
                return Ok(sol);
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = $"Erreur lors de la récupération du sol : {ex.Message}" });
            }
        }

        /// <summary>
        /// Ajoute un nouveau sol avec une logique métier spécifique.
        /// </summary>
        /// <param name="sol">Sol à ajouter.</param>
        /// <returns>Sol ajouté ou BadRequest en cas d'erreur.</returns>
        public async Task<IActionResult> AddSol(Sol sol)
        {
            try
            {
                // Logique métier spécifique avant l'ajout
                if (string.IsNullOrEmpty(sol.RefSol))
                {
                    return BadRequest(new { Message = "La référence du sol ne peut pas être vide." });
                }

                if (string.IsNullOrEmpty(sol.nomSol))
                {
                    sol.nomSol = "Sol sans nom";
                }

                if (string.IsNullOrEmpty(sol.nomSol))
                {
                    sol.nomSol = "Inconnu";
                }

                var newSol = await _solService.AddSol(sol);
                return CreatedAtAction(nameof(GetSolByRef), new { refSol = newSol.RefSol }, newSol);
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = $"Erreur lors de l'ajout du sol : {ex.Message}" });
            }
        }

        /// <summary>
        /// Met à jour un sol avec une logique métier spécifique.
        /// </summary>
        /// <param name="refSol">Référence du sol à mettre à jour.</param>
        /// <param name="sol">Sol avec les nouvelles valeurs.</param>
        /// <returns>Ok si la mise à jour a réussi, NotFound ou BadRequest sinon.</returns>
        public async Task<IActionResult> UpdateSol(string refSol, Sol sol)
        {
            try
            {
                // Logique métier spécifique avant la mise à jour
                if (string.IsNullOrEmpty(sol.nomSol))
                {
                    sol.nomSol = "Sol sans nom";
                }

                if (string.IsNullOrEmpty(sol.nomSol))
                {
                    sol.nomSol = "Inconnu";
                }

                var success = await _solService.UpdateSol(refSol, sol);
                if (!success)
                {
                    return NotFound(new { Message = $"Sol avec la référence {refSol} introuvable." });
                }
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = $"Erreur lors de la mise à jour du sol : {ex.Message}" });
            }
        }

        /// <summary>
        /// Supprime un sol par sa référence avec une logique métier spécifique.
        /// </summary>
        /// <param name="refSol">Référence du sol à supprimer.</param>
        /// <returns>Ok si la suppression a réussi, NotFound sinon.</returns>
        public async Task<IActionResult> DeleteSol(string refSol)
        {
            try
            {
                var success = await _solService.DeleteSol(refSol);
                if (!success)
                {
                    return NotFound(new { Message = $"Sol avec la référence {refSol} introuvable." });
                }
                return Ok(new { Message = $"Sol {refSol} supprimé avec succès." });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = $"Erreur lors de la suppression du sol : {ex.Message}" });
            }
        }

        /// <summary>
        /// Supprime tous les sols associés à un chantier avec une logique métier spécifique.
        /// </summary>
        /// <param name="refSol">Référence du chantier.</param>
        /// <returns>Ok si la suppression a réussi, NotFound sinon.</returns>
        public async Task<IActionResult> DeleteSolsByrefSol(string refSol)
        {
            try
            {
                var success = await _solService.DeleteSolsByrefSol(refSol);
                if (!success)
                {
                    return NotFound(new { Message = $"Aucun sol trouvé pour le chantier {refSol}." });
                }
                return Ok(new { Message = $"Sols du chantier {refSol} supprimés avec succès." });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = $"Erreur lors de la suppression des sols du chantier : {ex.Message}" });
            }
        }
    }
}