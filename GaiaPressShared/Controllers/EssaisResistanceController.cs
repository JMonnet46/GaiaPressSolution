// GaiaPressShared/Controllers/EssaisResistanceController.cs
using GaiaPressShared.Models;
using GaiaPressShared.Services;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace GaiaPressShared.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EssaisResistanceController : ControllerBase
    {
        private readonly EssaiResistanceService _essaiResistanceService;

        public EssaisResistanceController(EssaiResistanceService essaiResistanceService)
        {
            _essaiResistanceService = essaiResistanceService;
        }

        /// <summary>
        /// Récupère tous les essais de résistance pour l'entreprise actuelle.
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAllEssaisResistanceDb()
        {
            try
            {
                var essais = await _essaiResistanceService.GetAllEssaisResistanceAsync();
                return Ok(essais);
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = $"Erreur : {ex.Message}" });
            }
        }

        /// <summary>
        /// Récupère un essai de résistance par sa référence (filtré par entreprise).
        /// </summary>
        [HttpGet("{refEssai}")]
        public async Task<IActionResult> GetEssaiResistanceByRef(string refEssai)
        {
            try
            {
                var essai = await _essaiResistanceService.GetEssaiResistanceByRefAsync(refEssai);
                if (essai == null)
                {
                    return NotFound(new { Message = $"Essai avec la référence {refEssai} introuvable." });
                }
                return Ok(essai);
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = $"Erreur : {ex.Message}" });
            }
        }

        /// <summary>
        /// Ajoute un essai de résistance.
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> AddEssaiResistance(Essai_Resistance essai)
        {
            try
            {
                var newEssai = await _essaiResistanceService.AddEssaiResistanceAsync(essai);
                return CreatedAtAction(nameof(GetEssaiResistanceByRef), new { refEssai = newEssai.RefEssai }, newEssai);
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = $"Erreur : {ex.Message}" });
            }
        }

        /// <summary>
        /// Met à jour un essai de résistance.
        /// </summary>
        [HttpPut("{refEssai}")]
        public async Task<IActionResult> UpDateEssaiResistance(string refEssai, Essai_Resistance essai)
        {
            try
            {
                var success = await _essaiResistanceService.UpDateEssaiResistanceAsync(refEssai, essai);
                if (!success)
                {
                    return NotFound(new { Message = $"Essai avec la référence {refEssai} introuvable." });
                }
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = $"Erreur : {ex.Message}" });
            }
        }

        /// <summary>
        /// Supprime un essai de résistance.
        /// </summary>
        [HttpDelete("{refEssai}")]
        public async Task<IActionResult> DeleteEssaiResistance(string refEssai)
        {
            try
            {
                var success = await _essaiResistanceService.DeleteEssaiResistanceAsync(refEssai);
                if (!success)
                {
                    return NotFound(new { Message = $"Essai avec la référence {refEssai} introuvable." });
                }
                return Ok(new { Message = $"Essai {refEssai} supprimé avec succès." });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = $"Erreur : {ex.Message}" });
            }
        }

        /// <summary>
        /// Récupère les essais de résistance par référence de sonde.
        /// </summary>
        [HttpGet("by-sonde/{refSonde}")]
        public async Task<IActionResult> GetEssaisResistanceByRefSonde(string refSonde)
        {
            try
            {
                var essais = await _essaiResistanceService.GetEssaisResistanceByRefSondeAsync(refSonde);
                return Ok(essais);
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = $"Erreur : {ex.Message}" });
            }
        }
    }
}