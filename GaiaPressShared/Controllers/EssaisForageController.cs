using GaiaPressShared.Data;
using GaiaPressShared.Models;
using GaiaPressShared.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace GaiaPressCoreV17.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EssaiForageController : ControllerBase
    {
        private readonly GaiaPress_Db_Context _dbContext;

        public EssaiForageController(GaiaPress_Db_Context dbContext)
        {
            _dbContext = dbContext;
        }

        /// <summary>
        /// Récupère tous les essais de forage.
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAllEssaiForages()
        {
            try
            {
                // ✅ Correction: Utilisation de ToListAsync avec CancellationToken
                var essais = await _dbContext.ListeEssaiForageDb.ToListAsync(CancellationToken.None);
                // ✅ Correction: Utilisation de Ok() avec le bon namespace
                return Ok(essais);
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = $"Erreur : {ex.Message}" });
            }
        }

        /// <summary>
        /// Récupère un essai de forage par sa référence.
        /// </summary>
        [HttpGet("{refEssai}")]
        public async Task<IActionResult> GetEssaiForageByRef(string refEssai)
        {
            try
            {
                // ✅ Correction: Utilisation de FirstOrDefaultAsync avec CancellationToken
                var essai = await _dbContext.ListeEssaiForageDb
                    .FirstOrDefaultAsync(e => e.refEssai == refEssai, CancellationToken.None);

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
        /// Récupère un essai de forage par référence de forage.
        /// </summary>
        [HttpGet("byForage/{refForage}")]
        public async Task<IActionResult> GetEssaiForageByForageRef(string refForage)
        {
            try
            {
                // ✅ Correction: Utilisation de Where et ToListAsync
                var essais = await _dbContext.ListeEssaiForageDb
                    .Where(e => e.RefForage == refForage)
                    .ToListAsync(CancellationToken.None);

                if (essais == null || essais.Count == 0)
                {
                    return NotFound(new { Message = $"Aucun essai trouvé pour le forage {refForage}." });
                }
                return Ok(essais);
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = $"Erreur : {ex.Message}" });
            }
        }
    }
}