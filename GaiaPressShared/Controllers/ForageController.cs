using GaiaPressShared.Data;
using GaiaPressShared.Models;
using GaiaPressShared.Data;
using GaiaPressShared.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace GaiaPressCoreV17.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ForageController : ControllerBase
    {
        private readonly GaiaPress_Db_Context _dbContext;

        public ForageController(GaiaPress_Db_Context dbContext)
        {
            _dbContext = dbContext;
        }

        /// <summary>
        /// Ajoute un nouveau forage.
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> AddForage(UnForage forageSession)
        {
            try
            {
                if (forageSession == null)
                {
                    return BadRequest(new { Message = "Le modèle de forage est vide." });
                }

                // Vérification de la référence
                if (string.IsNullOrWhiteSpace(forageSession.RefForage))
                {
                    return BadRequest(new { Message = "La référence du forage est requise." });
                }

                // Vérification d'existence
                if (await _dbContext.LesForagesDb.AnyAsync(f => f.RefForage == forageSession.RefForage))
                {
                    return Conflict(new { Message = $"Un forage avec la référence '{forageSession.RefForage}' existe déjà." });
                }

                // Ajout et sauvegarde
                _dbContext.LesForagesDb.Add(forageSession);
                await _dbContext.SaveChangesAsync();

                // Retourne la réponse avec l'URL de la nouvelle ressource
                return CreatedAtAction(
                    actionName: "GetForageByRef",
                    routeValues: new { refForage = forageSession.RefForage },
                    value: forageSession);
            }
            catch (DbUpdateException ex)
            {
                return BadRequest(new { Message = $"Erreur de base de données : {ex.Message}" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = $"Erreur interne : {ex.Message}" });
            }
        }

        /// <summary>
        /// Récupère un forage par sa référence.
        /// </summary>
        [HttpGet("{refForage}")]
        public async Task<IActionResult> GetForageByRef(string refForage)
        {
            try
            {
                var forage = await _dbContext.LesForagesDb
                    .FirstOrDefaultAsync(f => f.RefForage == refForage, CancellationToken.None);

                if (forage == null)
                {
                    return NotFound(new { Message = $"Forage avec la référence {refForage} introuvable." });
                }
                return Ok(forage);
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = $"Erreur : {ex.Message}" });
            }
        }
    }
}