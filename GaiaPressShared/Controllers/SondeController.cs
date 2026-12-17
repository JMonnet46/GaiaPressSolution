using GaiaPressShared.Data;
using GaiaPressShared.Models;
//using GaiaPressCoreV17.Models.Dto;
using GaiaPressShared.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace GaiaPressCoreV17.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SondeController : ControllerBase
    {
        private readonly GaiaPress_Db_Context _context;
        private readonly ChantierService _chantierService;

        /// <summary>
        /// Constructeur avec injection de dépendances.
        /// </summary>
        public SondeController(GaiaPress_Db_Context context, ChantierService chantierService)
        {
            _context = context;
            _chantierService = chantierService;
        }

        // ======================
        // GET: api/Sonde
        // ======================
        /// <summary>
        /// Récupère toutes les sondes.
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAllSondes()
        {
            try
            {
                var sondes = await _context.ListeSondeDb.ToListAsync();
                return Ok(sondes);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Erreur lors de la récupération des sondes: {ex.Message}");
            }
        }

        // ===================================
        // GET: api/Sonde/{id}
        // ===================================
        [HttpGet("{id}")]
        public async Task<IActionResult> GetSondeById(string id)
        {
            try
            {
                var sonde = await _context.ListeSondeDb
                    .FirstOrDefaultAsync(s => s.RefSonde == id);

                if (sonde == null)
                {
                    return NotFound($"La sonde avec l'ID {id} n'existe pas.");
                }

                return Ok(sonde);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Erreur lors de la récupération de la sonde: {ex.Message}");
            }
        }

        // ======================
        // POST: api/Sonde
        // ======================
        /// <summary>
        /// Ajoute une nouvelle sonde.
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> CreateSonde([FromBody] Sonde sonde)
        {
            try
            {
                if (sonde == null)
                {
                    return BadRequest("La sonde ne peut pas être null.");
                }

                // Vérifie si la sonde existe déjà
                if (await _context.ListeSondeDb.AnyAsync(s => s.RefSonde == sonde.RefSonde))
                {
                    return Conflict($"Une sonde avec l'ID {sonde.RefSonde} existe déjà.");
                }

                _context.ListeSondeDb.Add(sonde);
                await _context.SaveChangesAsync();
                return CreatedAtAction(nameof(GetSondeById), new { id = sonde.RefSonde }, sonde);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Erreur lors de la création de la sonde: {ex.Message}");
            }
        }

        // ======================
        // PUT: api/Sonde/{id}
        // ======================
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateSonde(string id, [FromBody] Sonde sonde)
        {
            try
            {
                if (id != sonde.RefSonde)
                {
                    return BadRequest("L'ID de la sonde ne correspond pas à l'ID dans l'URL.");
                }

                var existingSonde = await _context.ListeSondeDb.FirstOrDefaultAsync(s => s.RefSonde == id);
                if (existingSonde == null)
                {
                    return NotFound($"La sonde avec l'ID {id} n'existe pas.");
                }

                _context.Entry(existingSonde).CurrentValues.SetValues(sonde);
                await _context.SaveChangesAsync();
                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Erreur lors de la mise à jour de la sonde: {ex.Message}");
            }
        }

        // ======================
        // DELETE: api/Sonde/{id}
        // ======================
        /// <summary>
        /// Supprime une sonde par son ID.
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteSonde(string id)
        {
            try
            {
                var sonde = await _context.ListeSondeDb.FirstOrDefaultAsync(s => s.RefSonde == id);
                if (sonde == null)
                {
                    return NotFound($"La sonde avec l'ID {id} n'existe pas.");
                }

                _context.ListeSondeDb.Remove(sonde);
                await _context.SaveChangesAsync();
                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Erreur lors de la suppression de la sonde: {ex.Message}");
            }
        }

        // ================================================
        // GET: api/Sonde
        // ================================================
        /// <summary>
        /// Récupère toutes les sondes.
        /// </summary>
        [HttpGet("GetSondes")]
        public async Task<IActionResult> GetSondes()
        {
            try
            {
                var sondes = await _context.ListeSondeDb.ToListAsync();
                if (sondes == null || sondes.Count == 0)
                {
                    return NotFound("Aucune sonde trouvée.");
                }
                return Ok(sondes);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Erreur: {ex.Message}");
            }
        }

        // ================================================
        // ESSAIS D'EXPANSION
        // ================================================

        /// <summary>
        /// Récupère tous les essais d'expansion d'une sonde.
        /// GET: api/sonde/{id}/expansion
        /// </summary>
        [HttpGet("{id}/expansion")]
        public async Task<IActionResult> GetEssaisExpansion(string id)
        {
            try
            {
                // Vérifier si la sonde existe
                var sonde = await _context.ListeSondeDb.FirstOrDefaultAsync(s => s.RefSonde == id);
                if (sonde == null)
                {
                    return NotFound($"Sonde {id} introuvable.");
                }

                // Charger les essais d'expansion associés
                var essais = await _context.ListeEssaiExpansionsDb
                    .Where(e => e.RefSonde == id)
                    .Select(e => new EssaiExpansionDto
                    {
                        RefEssai = e.RefEssai,
                        nomEssai = e.nomEssai,
                        dateEssai = e.dateEssai,
                        ClassPrecis = e.ClassPrecis,
                        typeEssai = e.typeEssai
                    })
                    .ToListAsync();

                return Ok(essais);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Erreur lors de la récupération des essais d'expansion: {ex.Message}");
            }
        }

        // ================================================
        // ESSAIS DE RÉSISTANCE
        // ================================================

        /// <summary>
        /// Récupère tous les essais de résistance d'une sonde.
        /// GET: api/sonde/{id}/resistance
        /// </summary>
        [HttpGet("{id}/resistance")]
        public async Task<IActionResult> GetEssaisResistanceDb(string id)
        {
            try
            {
                // Vérifier si la sonde existe
                var sonde = await _context.ListeSondeDb.FirstOrDefaultAsync(s => s.RefSonde == id);
                if (sonde == null)
                {
                    return NotFound($"Sonde {id} introuvable.");
                }

                // Charger les essais de résistance associés
                var essais = await _context.ListeEssaiResistanceDb
                    .Where(e => e.RefSonde == id)
                    .Select(e => new EssaiResistanceDto
                    {
                        RefEssai = e.RefEssai,
                        nomEssai = e.nomEssai,
                        dateEssai = e.dateEssai,
                        ClassPrecis = e.ClassPrecis,
                        RefSonde = e.RefSonde
                    })
                    .ToListAsync();

                return Ok(essais);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Erreur lors de la récupération des essais de résistance: {ex.Message}");
            }
        }

        // ================================================
        // ESSAI UNIQUE : EXPANSION
        // ================================================

        /// <summary>
        /// Récupère un essai d'expansion spécifique.
        /// GET: api/sonde/{id}/expansion/{essaiId}
        /// </summary>
        [HttpGet("{id}/expansion/{essaiId}")]
        public async Task<IActionResult> GetEssaiExpansionById(string id, string essaiId)
        {
            try
            {
                var essai = await _context.ListeEssaiExpansionsDb
                    .Where(e => e.RefSonde == id && e.RefEssai == essaiId)
                    .FirstOrDefaultAsync();

                if (essai == null)
                {
                    return NotFound($"Essai d'expansion {essaiId} non trouvé pour la sonde {id}.");
                }

                var essaiDto = new EssaiExpansionDto
                {
                    RefEssai = essai.RefEssai,
                    nomEssai = essai.nomEssai,
                    dateEssai = essai.dateEssai,
                    ClassPrecis = essai.ClassPrecis,
                    RefSonde = essai.RefSonde
                };

                return Ok(essaiDto);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Erreur: {ex.Message}");
            }
        }

        // ================================================
        // ESSAI UNIQUE : RÉSISTANCE
        // ================================================

        /// <summary>
        /// Récupère un essai de résistance spécifique.
        /// GET: api/sonde/{id}/resistance/{essaiId}
        /// </summary>
        [HttpGet("{id}/resistance/{essaiId}")]
        public async Task<IActionResult> GetEssaiResistanceById(string id, string essaiId)
        {
            try
            {
                var essai = await _context.ListeEssaiResistanceDb
                    .Where(e => e.RefSonde == id && e.RefEssai == essaiId)
                    .FirstOrDefaultAsync();

                if (essai == null)
                {
                    return NotFound($"Essai de résistance {essaiId} non trouvé pour la sonde {id}.");
                }

                var essaiDto = new EssaiResistanceDto
                {
                    RefEssai = essai.RefEssai,
                    nomEssai = essai.nomEssai,
                    dateEssai = essai.dateEssai,
                    ClassPrecis = essai.ClassPrecis,
                    RefSonde = essai.RefSonde
                };

                return Ok(essaiDto);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Erreur: {ex.Message}");
            }
        }
    }
}