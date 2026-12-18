using GaiaPressShared.Data;
using GaiaPressShared.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using System.IO;
using System.Linq;
using System.Reflection.Metadata;
using System.Threading.Tasks;

namespace GaiaPressShared.Logic
{
    /// <summary>
    /// Classe de logique métier pour la gestion des forages.
    /// </summary>
    public class ForageLogic : ControllerBase
    {
        // Déclarations avec les bons types
        public GaiaPress_Db_Context _dbContext { get; set; }
        public GaiaPress_Db_Context _context { get; set; }

        // Propriétés pour stocker les données
        public UnForage MonForage { get; set; }
        public UnForage MyForage { get; set; }

        /// <summary>
        /// Définit le forage actuel.
        /// </summary>
        public void SetMyForage(UnForage forage)
        {
            MyForage = forage;
        }

        /// <summary>
        /// Constructeur par défaut.
        /// </summary>
        public ForageLogic()
        {
            // Créer une instance de DbContextOptionsBuilder
            var optionsBuilder = new DbContextOptionsBuilder<GaiaPress_Db_Context>();

            // Configurer la connexion (exemple avec SQL Server)
            optionsBuilder.UseSqlServer("GaiaPress");

            // Instancier _dbContext avec les options
            _dbContext = new GaiaPress_Db_Context(optionsBuilder.Options);
            _context = _dbContext;
        }

        // ======================
        // Gestion des Forages
        // ======================

        /// <summary>
        /// Ajoute un essai à un forage.
        /// </summary>
        /// <param name="refForage">Référence du forage.</param>
        /// <param name="essai">Essai à ajouter.</param>
        /// <returns>Résultat de l'opération.</returns>
        public async Task<IActionResult> AddEssaiToForage(string refForage, Essai_Forage essai)
        {
            try
            {
                // Vérification des arguments
                if (string.IsNullOrEmpty(refForage))
                {
                    return BadRequest(new { Message = "La référence du forage ne peut pas être vide." });
                }

                if (essai == null)
                {
                    return BadRequest(new { Message = "L'essai ne peut pas être vide." });
                }

                // Assignation de la référence
                essai.RefForage = refForage;

                // Ajout de l'essai
                _dbContext.ListeEssaiForageDb.Add(essai);

                // Sauvegarde asynchrone
                await _context.SaveChangesAsync();

                // Retour avec CreatedAtAction
                return CreatedAtAction(nameof(GetEssaiForageByRef), new { refEssai = essai.RefEssai }, essai);
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = $"Erreur : {ex.Message}" });
            }
        }

        /// <summary>
        /// Met à jour un forage.
        /// </summary>
        /// <param name="refForage">Référence du forage à mettre à jour.</param>
        /// <param name="forage">Données du forage mises à jour.</param>
        /// <returns>Résultat de l'opération.</returns>
        public async Task<IActionResult> UpDateForage(string refForage, UnForage forage)
        {
            if (forage == null)
            {
                return BadRequest("Les données du forage sont absentes.");
            }

            var existingForage = await _dbContext.LesForagesDb
                .FirstOrDefaultAsync(f => f.RefForage == refForage);

            if (existingForage == null)
            {
                return NotFound();
            }

            existingForage.RefChantier = forage.RefChantier;
            existingForage.NumeroForage = forage.NumeroForage;
            existingForage.NomForage = forage.NomForage;
            existingForage.DateForage = forage.DateForage;
            existingForage.Materiel = forage.Materiel;
            existingForage.Outil = forage.Outil;
            existingForage.AbscisseX = forage.AbscisseX;
            existingForage.OrdonneeY = forage.OrdonneeY;
            existingForage.AltitudeZ = forage.AltitudeZ;
            existingForage.CoteInit = forage.CoteInit;
            existingForage.CoteFinale = forage.CoteFinale;

            try
            {
                await _dbContext.SaveChangesAsync();
                return NoContent();
            }
            catch (DbUpdateConcurrencyException)
            {
                return Conflict();
            }
        }

        // ======================
        // Gestion des Essais de Forage
        // ======================

        /// <summary>
        /// Récupère les essais associés à un forage.
        /// </summary>
        /// <param name="refForage">Référence du forage.</param>
        /// <returns>Liste des essais de forage.</returns>
        public async Task<IActionResult> GetEssaisByForage(string refForage)
        {
            var essais = await _dbContext.ListeEssaiForageDb
                .Where(e => e.RefForage == refForage)
                .ToListAsync();

            if (essais == null || essais.Count == 0)
            {
                return NotFound();
            }
            return Ok(essais);
        }

        /// <summary>
        /// Récupère un essai de forage par sa référence.
        /// </summary>
        /// <param name="refEssai">Référence de l'essai.</param>
        /// <returns>Essai de forage correspondant ou NotFound.</returns>
        public async Task<IActionResult> GetEssaiForageByRef(string refEssai)
        {
            try
            {
                var essai = await _dbContext.ListeEssaiForageDb
                    .FirstOrDefaultAsync(e => e.RefEssai == refEssai);

                if (essai == null)
                {
                    return NotFound();
                }

                return Ok(essai);
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = $"Erreur : {ex.Message}" });
            }
        }

        // ======================
        // Génération de Rapports PDF
        // ======================

        /// <summary>
        /// Génère un rapport PDF pour un forage.
        /// </summary>
        /// <param name="refForage">Référence du forage.</param>
        /// <returns>Résultat d'action avec le PDF généré.</returns>
        public async Task<IActionResult> GenerateRapportForage(string refForage)
        {
            try
            {
                // Vérification de la référence
                if (string.IsNullOrWhiteSpace(refForage))
                {
                    return BadRequest(new
                    {
                        Success = false,
                        Message = "La référence du forage ne peut pas être vide."
                    });
                }

                // Récupérer le forage
                var forage = await _dbContext.LesForagesDb
                    .FirstOrDefaultAsync(f => f.RefForage == refForage);

                if (forage == null)
                {
                    return NotFound(new
                    {
                        Success = false,
                        Message = $"Forage avec la référence {refForage} introuvable."
                    });
                }

                // Récupérer les essais associés
                var essais = await _dbContext.ListeEssaiForageDb
                    .Where(e => e.RefForage == refForage)
                    .ToListAsync();

                // Générer le PDF avec QuestPDF
                var pdfBytes = QuestPDF.Fluent.Document.Create(doc =>
                {
                    doc.Page(page =>
                    {
                        // Configuration de la page
                        page.Size(PageSizes.A4);
                        page.Margin(25);
                        page.DefaultTextStyle(x => x.FontSize(10).FontFamily("Arial"));

                        // En-tête du document
                        page.Header()
                            .Text("Rapport de Forage")
                            .FontSize(18)
                            .Bold()
                            .AlignCenter();

                        // Contenu principal
                        page.Content()
                            .PaddingVertical(10)
                            .Column(column =>
                            {
                                // --- Section 1: Informations générales ---
                                column.Item().PaddingBottom(15).Column(info =>
                                {
                                    info.Item().Text($"Forage : {forage.NomForage ?? "Non spécifié"}")
                                        .FontSize(14)
                                        .Bold();

                                    info.Item().Text($"Référence : {forage.RefForage ?? "Non spécifiée"}")
                                        .FontSize(12);

                                    info.Item().Text($"Date : {forage.DateForage:dd/MM/yyyy}")
                                        .FontSize(12);

                                    info.Item().Text($"Chantier : {forage.RefChantier ?? "Non spécifié"}")
                                        .FontSize(12);
                                });

                                // --- Section 2: Essais associés ---
                                if (essais != null && essais.Any())
                                {
                                    column.Item().PaddingBottom(15).Column(essaisSection =>
                                    {
                                        essaisSection.Item().Text("Essais associés")
                                            .FontSize(14)
                                            .Bold()
                                            .Underline();

                                        essaisSection.Item().PaddingTop(5);

                                        // Liste des essais
                                        foreach (var essai in essais)
                                        {
                                            essaisSection.Item().Text($"- {essai.RefEssai ?? "Non spécifiée"} : {essai.NomEssai ?? "Non spécifié"}")
                                                .FontSize(12);
                                        }
                                    });
                                }
                                else
                                {
                                    column.Item().Text("Aucun essai associé à ce forage.")
                                        .FontSize(12)
                                        .Italic();
                                }

                                // --- Pied de page ---
                                column.Item().PaddingTop(20).AlignCenter().Text($"Généré le : {DateTime.Now:dd/MM/yyyy HH:mm:ss}")
                                    .FontSize(8)
                                    .Italic();
                            });
                    });
                }).GeneratePdf();

                // Retourner le PDF
                string safeFileName = $"Rapport_Forage_{forage.RefForage}_{DateTime.Now:yyyyMMdd_HHmmss}.pdf";
                return File(pdfBytes, "application/pdf", safeFileName);
            }
            catch (Exception ex)
            {
                // Journalisation de l'erreur (à ajouter dans un vrai projet)
                // _logger.LogError(ex, "Erreur lors de la génération du rapport de forage");

                return StatusCode(500, new
                {
                    Success = false,
                    Message = "Une erreur est survenue lors de la génération du rapport.",
                    TechnicalDetails = ex.Message,
                    StackTrace = ex.StackTrace // À désactiver en production
                });
            }
        }

        /// <summary>
        /// Génère un rapport PDF pour un essai de forage.
        /// </summary>
        /// <param name="refEssai">Référence de l'essai.</param>
        /// <returns>Résultat d'action avec le PDF généré.</returns>
        public async Task<IActionResult> GenerateRapportEssai(string refEssai)
        {
            try
            {
                // Vérification de la référence
                if (string.IsNullOrWhiteSpace(refEssai))
                {
                    return BadRequest(new
                    {
                        Success = false,
                        Message = "La référence de l'essai ne peut pas être vide."
                    });
                }

                // Récupérer l'essai
                var essai = await _dbContext.ListeEssaiForageDb
                    .FirstOrDefaultAsync(e => e.RefEssai == refEssai);

                if (essai == null)
                {
                    return NotFound(new
                    {
                        Success = false,
                        Message = $"Essai avec la référence {refEssai} introuvable."
                    });
                }

                // Générer le PDF avec QuestPDF
                var pdfBytes = QuestPDF.Fluent.Document.Create(doc =>
                {
                    doc.Page(page =>
                    {
                        // Configuration de la page
                        page.Size(PageSizes.A4);
                        page.Margin(25);
                        page.DefaultTextStyle(x => x.FontSize(10).FontFamily("Arial"));

                        // En-tête du document
                        page.Header()
                            .Text("Rapport d'Essai de Forage")
                            .FontSize(18)
                            .Bold()
                            .AlignCenter();

                        // Contenu principal
                        page.Content()
                            .PaddingVertical(10)
                            .Column(column =>
                            {
                                // --- Section 1: Informations générales ---
                                column.Item().PaddingBottom(15).Column(info =>
                                {
                                    info.Item().Text($"Essai : {essai.NomEssai ?? "Non spécifié"}")
                                        .FontSize(14)
                                        .Bold();

                                    info.Item().Text($"Référence : {essai.RefEssai ?? "Non spécifiée"}")
                                        .FontSize(12);

                                    info.Item().Text($"Forage associé : {essai.RefForage ?? "Non spécifié"}")
                                        .FontSize(12);

                                    info.Item().Text($"Date : {essai.DateEssai:dd/MM/yyyy}")
                                        .FontSize(12);
                                });

                                // --- Pied de page ---
                                column.Item().PaddingTop(20).AlignCenter().Text($"Généré le : {DateTime.Now:dd/MM/yyyy HH:mm:ss}")
                                    .FontSize(8)
                                    .Italic();
                            });
                    });
                }).GeneratePdf();

                // Retourner le PDF
                string safeFileName = $"Rapport_Essai_{essai.RefEssai ?? refEssai}_{DateTime.Now:yyyyMMdd_HHmmss}.pdf";
                return File(pdfBytes, "application/pdf", safeFileName);
            }
            catch (Exception ex)
            {
                // Journalisation de l'erreur (à ajouter dans un vrai projet)
                // _logger.LogError(ex, "Erreur lors de la génération du rapport d'essai");

                return StatusCode(500, new
                {
                    Success = false,
                    Message = "Une erreur est survenue lors de la génération du rapport.",
                    TechnicalDetails = ex.Message,
                    StackTrace = ex.StackTrace // À désactiver en production
                });
            }
        }
    }
}
