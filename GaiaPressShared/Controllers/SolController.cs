using GaiaPressShared.Data;
using GaiaPressShared.Models;
using GaiaPressShared.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace GaiaPressCoreV17.Controllers
{
    /// <summary>
    /// Contrôleur API pour la gestion des sols.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class SolController : ControllerBase
    {
        private readonly GaiaPress_Db_Context _context;
        private readonly ChantierService _chantierService;

        /// <summary>
        /// Constructeur avec injection de dépendances.
        /// </summary>
        public SolController(GaiaPress_Db_Context context, ChantierService chantierService)
        {
            _context = context;
            _chantierService = chantierService;
        }

        // GET: api/Sol
        [HttpGet]
        public async Task<IActionResult> GetAllSols()
        {
            try
            {
                var sols = await _context.ListeSolDb.ToListAsync();
                return Ok(sols);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Erreur lors de la récupération des sols: {ex.Message}");
            }
        }

        // GET: api/Sol/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetSolById(string id)
        {
            try
            {
                var sol = await _context.ListeSolDb.FirstOrDefaultAsync(s => s.RefSol == id);
                if (sol == null)
                {
                    return NotFound($"Le sol avec l'ID {id} n'existe pas.");
                }
                return Ok(sol);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Erreur lors de la récupération du sol: {ex.Message}");
            }
        }

        // POST: api/Sol
        [HttpPost]
        public async Task<IActionResult> CreateSol([FromBody] Sol soil)
        {
            try
            {
                if (soil == null)
                {
                    return BadRequest("Le sol ne peut pas être null.");
                }

                if (await _context.ListeSolDb.AnyAsync(s => s.RefSol == soil.RefSol))
                {
                    return Conflict($"Un sol avec l'ID {soil.RefSol} existe déjà.");
                }

                _context.ListeSolDb.Add(soil);
                await _context.SaveChangesAsync();
                return CreatedAtAction(nameof(GetSolById), new { id = soil.RefSol }, soil);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Erreur lors de la création du sol: {ex.Message}");
            }
        }

        // DELETE: api/Sol/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteSol(string id)
        {
            try
            {
                var sol = await _context.ListeSolDb.FirstOrDefaultAsync(s => s.RefSol == id);
                if (sol == null)
                {
                    return NotFound($"Le sol avec l'ID {id} n'existe pas.");
                }

                _context.ListeSolDb.Remove(sol);
                await _context.SaveChangesAsync();
                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Erreur lors de la suppression du sol: {ex.Message}");
            }
        }

        // PUT: api/Sol/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateSol(string id, [FromBody] Sol sol)
        {
            try
            {
                if (id != sol.RefSol)
                {
                    return BadRequest("L'ID du sol ne correspond pas à l'ID dans l'URL.");
                }

                var existingSol = await _context.ListeSolDb.FirstOrDefaultAsync(s => s.RefSol == id);
                if (existingSol == null)
                {
                    return NotFound($"Le sol avec l'ID {id} n'existe pas.");
                }

                _context.Entry(existingSol).CurrentValues.SetValues(sol);
                await _context.SaveChangesAsync();
                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Erreur lors de la mise à jour du sol: {ex.Message}");
            }
        }

        // GET: api/Sol/ByChantier/{ChantierId}
        [HttpGet("ByChantier/{ChantierId}")]
        public async Task<IActionResult> GetSolsByChantier(string ChantierId)
        {
            try
            {
                var chantier = await _context.LesChantiersDb
                    .Include(c => c.ListSols)
                    .FirstOrDefaultAsync(c => c.RefChantier == ChantierId);

                if (chantier == null)
                {
                    return NotFound($"Le Chantier avec l'ID {ChantierId} n'existe pas.");
                }

                return Ok(chantier.ListSols);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Erreur lors de la récupération des sols du Chantier: {ex.Message}");
            }
        }
    }
}