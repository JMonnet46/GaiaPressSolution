using GaiaPressShared.Data;
using GaiaPressShared.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace GaiaPressCoreV17.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EssaisExpansionController : ControllerBase
    {
        private readonly GaiaPress_Db_Context _dbContext;

        public EssaisExpansionController(GaiaPress_Db_Context dbContext)
        {
            _dbContext = dbContext;
        }

        /// <summary>
        /// Récupère tous les essais d'expansion.
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAllEssaisExpansion()
        {
            try
            {
                // ✅ CORRECTION: Retourne une IActionResult avec la liste
                var essais = await _dbContext.ListeEssaiExpansionsDb.ToListAsync();
                return Ok(essais);
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = $"Erreur : {ex.Message}" });
            }
        }

        /// <summary>
        /// Récupère un essai d'expansion par sa référence.
        /// </summary>
        [HttpGet("{refEssai}")]
        public async Task<IActionResult> GetEssaiExpansionByRef(string refEssai)
        {
            try
            {
                // ✅ CORRECTION: Utilisation de FirstOrDefaultAsync
                var essai = await _dbContext.ListeEssaiExpansionsDb
                    .FirstOrDefaultAsync(e => e.RefEssai == refEssai, CancellationToken.None);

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