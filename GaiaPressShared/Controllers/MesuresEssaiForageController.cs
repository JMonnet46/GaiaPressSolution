using GaiaPressShared.Models;
using GaiaPressShared.Services;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace GaiaPressShared.Controllers
{
    /// <summary>
    /// Contrôleur API pour la gestion des essais de forage.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class MesuresEssaiForageController : ControllerBase
    {
        // Déclaration des dépendances avec injection de dépendances
        private readonly EssaiForageService _essaiForageService;

        /// <summary>
        /// Constructeur avec injection de dépendances.
        /// </summary>
        public MesuresEssaiForageController(EssaiForageService essaiForageService)
        {
            _essaiForageService = essaiForageService;
        }

        // ======================
        // ESSAIS DE FORAGE
        // ======================

        /// <summary>
        /// Récupère tous les essais de forage.
        /// </summary>
        [HttpGet]
        public IActionResult GetAllEssaiForages()
        {
            try
            {
                var essais = _essaiForageService.GetAllEssaisForageAsync();
                return Ok(essais);
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = $"Erreur lors de la récupération des essais de forage : {ex.Message}" });
            }
        }

        /// <summary>
        /// Récupère un essai de forage par sa référence.
        /// </summary>
        [HttpGet("{refEssai}")]
        public IActionResult GetEssaiForageByRef(string refEssai)
        {
            try
            {
                var essai = _essaiForageService.GetEssaisForageByRefEssaiAsync(refEssai);
                if (essai == null)
                {
                    return NotFound(new { Message = $"Essai de forage avec la référence {refEssai} introuvable." });
                }
                return Ok(essai);
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = $"Erreur lors de la récupération de l'essai de forage : {ex.Message}" });
            }
        }

        /// <summary>
        /// Ajoute un nouvel essai de forage.
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> AddEssaiForage([FromBody] Essai_Forage essaiModel)
        {
            try
            {
                if (essaiModel == null)
                {
                    return BadRequest(new { Message = "Le modèle d'essai de forage est vide." });
                }

                await _essaiForageService.AddEssaiForageAsync(essaiModel);
                return CreatedAtAction(nameof(GetEssaiForageByRef), new { refEssai = essaiModel.RefEssai }, essaiModel);
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = $"Erreur lors de l'ajout de l'essai de forage : {ex.Message}" });
            }
        }

        /// <summary>
        /// Met à jour un essai de forage existant.
        /// </summary>
        [HttpPut("{refEssai}")]
        public IActionResult UpDateEssaiForage(string refEssai, [FromBody] Essai_Forage essaiModel)
        {
            try
            {
                if (essaiModel == null || refEssai != essaiModel.RefEssai)
                {
                    return BadRequest(new { Message = "Données d'essai de forage invalides." });
                }

                var existingEssai = _essaiForageService.GetEssaisForageByRefEssaiAsync(refEssai);
                if (existingEssai == null)
                {
                    return NotFound(new { Message = $"Essai de forage avec la référence {refEssai} introuvable." });
                }

                _essaiForageService.UpDateEssaiForageAsync(essaiModel);
                return Ok(new { Message = "Essai de forage mis à jour avec succès." });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = $"Erreur lors de la mise à jour de l'essai de forage : {ex.Message}" });
            }
        }

        /// <summary>
        /// Supprime un essai de forage par sa référence.
        /// </summary>
        [HttpDelete("{refEssai}")]
        public async Task<IActionResult> DeleteEssaiForage(string refEssai)
        {
            try
            {
                var essai = _essaiForageService.GetEssaisForageByRefEssaiAsync(refEssai);
                if (essai == null)
                {
                    return NotFound(new { Message = $"Essai de forage avec la référence {refEssai} introuvable." });
                }

                await _essaiForageService.DeleteEssaiForageByRefEssaiAsync(refEssai);
                return Ok(new { Message = "Essai de forage supprimé avec succès." });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = $"Erreur lors de la suppression de l'essai de forage : {ex.Message}" });
            }
        }

        // =====================================
        // ESSAIS DE FORAGE PAR FORAGE
        // =====================================

        /// <summary>
        /// Récupère les essais de forage pour un forage spécifique.
        /// </summary>
        [HttpGet("byForage/{refForage}")]
        public IActionResult GetEssaiForagesByForage(string refForage)
        {
            try
            {
                //var essais = _essaiForageService.GetAllEssaisForageAsync(refForage);
                var essais = _essaiForageService.GetAllEssaisForageAsync;
                return Ok(essais);
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = $"Erreur lors de la récupération des essais pour le forage {refForage} : {ex.Message}" });
            }
        }
    }
}