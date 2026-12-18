using GaiaPressShared.Logic;
using GaiaPressShared.Data;
using GaiaPressShared.Models;
using GaiaPressShared.Services;
using Microsoft.AspNetCore.Mvc;
using QuestPDF;
using Microsoft.EntityFrameworkCore;
using System;
using System.IO;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace GaiaPressShared.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ChantierController : ControllerBase
    {
        // Déclaration des dépendances avec injection de dépendances
        private readonly GaiaPress_Db_Context _context;
        private readonly ChantierLogic _ChantierLogic;
        private readonly UnChantier _ChantierAssocie;
        private readonly ChantierListe _ListeChantierAssocie;
        private readonly DataService _dataService;  // Ajout de la dépendance
        private readonly PdfService _pdfService;    // ✅ Déclaration

        // Constructeur avec injection de dépendances
        public ChantierController(GaiaPress_Db_Context context)
        {
            _context = context;
            _dataService = new DataService(_context);  // ✅ Passage de _context à DataService
            _ChantierAssocie = new UnChantier();
            // _ChantierAssocie = new Chantier(_dataService, _context); // Décommenter si nécessaire
        }

        // Récupérer la liste des Chantiers
        [HttpGet]
        public IActionResult GetChantiers()
        {
            try
            {
                // Option 1: Utiliser directement le contexte pour récupérer les chantiers
                var chantiers = _context.LesChantiersDb.ToList(); // Assurez-vous que _context.LesChantiersDb existe
                if (chantiers == null || chantiers.Count == 0)
                {
                    return NotFound("Aucun chantier trouvé.");
                }
                return Ok(chantiers);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Erreur lors de la récupération des chantiers: {ex.Message}");
            }
        }

        /*
        [HttpGet("all")]
        public IActionResult GetAllChantiers()
        {
            try
            {
                var ChantiersAssocies = _ListeChantierAssocie.GetAllChantier(); // ✅ Utilise l'instance
                if (ChantiersAssocies == null)
                {
                    return NotFound("Aucun Chantier trouvé.");
                }
                return Ok(ChantiersAssocies);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Erreur lors de la récupération des Chantiers: {ex.Message}");
            }
        }
        */

        [HttpGet("{id}/pdf")]
        public IActionResult GeneratePDF(string RefChantier)
        {
            try
            {
                // Utiliser FirstOrDefault pour rechercher un chantier par RefChantier
                var chantier = _context.LesChantiersDb.FirstOrDefault(c => c.RefChantier == RefChantier);

                if (chantier == null)
                {
                    return NotFound($"Le chantier avec l'ID {RefChantier} n'existe pas.");
                }

                var pdfBytes = _pdfService.GenerateChantierPDF(chantier);
                if (pdfBytes == null || pdfBytes.Length == 0)
                {
                    return BadRequest("Impossible de générer le PDF.");
                }

                return File(pdfBytes, "application/pdf", $"Chantier_{RefChantier}.pdf");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Erreur lors de la génération du PDF: {ex.Message}");
            }
        }

        // Recevoir une capture d'écran du client
        [HttpPost("screenshot")]
        public IActionResult SaveScreenshot([FromBody] ScreenshotModel model)
        {
            try
            {
                // Vérification des données reçues
                if (model == null || model.ImageData == null || model.ImageData.Length == 0)
                {
                    return BadRequest("Aucune donnée d'image reçue.");
                }

                // Sauvegarder l'image dans le dossier temporaire
                string tempPath = Path.Combine(Path.GetTempPath(), $"Screenshot_{DateTime.Now:yyyyMMdd_HHmmss}.png");
                System.IO.File.WriteAllBytes(tempPath, model.ImageData);

                return Ok(new { Message = "Capture d'écran enregistrée avec succès.", Path = tempPath });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Erreur lors de l'enregistrement de la capture d'écran: {ex.Message}");
            }
        }
    }
}