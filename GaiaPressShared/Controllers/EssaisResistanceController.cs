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
    public class EssaisResistanceController : ControllerBase
    {
        private readonly GaiaPress_Db_Context _dbContext;

        public EssaisResistanceController(GaiaPress_Db_Context dbContext)
        {
            _dbContext = dbContext;
        }

        /// <summary>
        /// Récupère tous les essais de résistance.
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAllEssaisResistanceDb()
        {
            try
            {
                var essais = await _dbContext.ListeEssaiResistanceDb.ToListAsync();
                return Ok(essais);
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = $"Erreur : {ex.Message}" });
            }
        }

        /// <summary>
        /// Récupère un essai de résistance par sa référence.
        /// </summary>
        [HttpGet("{refEssai}")]
        public async Task<IActionResult> GetEssaiResistanceByRef(string refEssai)
        {
            try
            {
                // ✅ CORRECTION: Utilisation de la bonne propriété (RefEssai doit exister dans EssaiResistance)
                var essai = await _dbContext.ListeEssaiResistanceDb
                    .FirstOrDefaultAsync(e => e.RefEssai == refEssai);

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
    }
}