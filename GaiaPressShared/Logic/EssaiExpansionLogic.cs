using GaiaPressShared.Data;
using GaiaPressShared.Interfaces;
using GaiaPressShared.Models;
using GaiaPressShared.Services;
using Microsoft.AspNetCore.Mvc;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using System.Reflection.Metadata;
using QuestPDF.Infrastructure;

namespace GaiaPressShared.Logic
{
    /// <summary>
    /// Logique métier pour la gestion des essais d'expansion.
    /// </summary>
    public class EssaiExpansionLogic : ControllerBase
    {
        private readonly EssaiExpansionService _essaisExpansionService;
        private readonly GaiaPress_Db_Context _dbContext;

        /// <summary>
        /// Initialise une nouvelle instance de EssaiExpansionLogic.
        /// </summary>
        /// <param name="essaisExpansionService">Service pour les essais d'expansion.</param>
        /// <param name="dbContext">Contexte de base de données.</param>
        public EssaiExpansionLogic(EssaiExpansionService essaisExpansionService, GaiaPress_Db_Context dbContext)
        {
            _essaisExpansionService = essaisExpansionService;
            _dbContext = dbContext;
        }

        /// <summary>
        /// Récupère tous les essais d'expansion avec une logique métier spécifique.
        /// </summary>
        /// <returns>Liste de tous les essais d'expansion.</returns>
        public async Task<IActionResult> GetAllEssaisExpansion()
        {
            try
            {
                var essais = await _essaisExpansionService.GetAllEssaisExpansionAsync();
                return Ok(essais);
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = $"Erreur lors de la récupération des essais d'expansion : {ex.Message}" });
            }
        }

        /// <summary>
        /// Récupère un essai d'expansion par sa référence avec une logique métier spécifique.
        /// </summary>
        /// <param name="refEssai">Référence de l'essai d'expansion.</param>
        /// <returns>Essai d'expansion correspondant ou NotFound.</returns>
        public async Task<IActionResult> GetEssaiExpansionByRef(string refEssai)
        {
            try
            {
                var essai = await _essaisExpansionService.GetEssaiExpansionByRefAsync(refEssai);
                if (essai == null)
                {
                    return NotFound(new { Message = $"Essai d'expansion avec la référence {refEssai} introuvable." });
                }
                return Ok(essai);
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = $"Erreur lors de la récupération de l'essai d'expansion : {ex.Message}" });
            }
        }

        /// <summary>
        /// Ajoute un essai d'expansion avec une logique métier spécifique.
        /// </summary>
        /// <param name="essai">Essai d'expansion à ajouter.</param>
        /// <returns>Essai d'expansion ajouté ou BadRequest en cas d'erreur.</returns>
        public async Task<IActionResult> AddEssaiExpansion(Essai_Expansion essai)
        {
            try
            {
                // Logique métier spécifique avant l'ajout
                if (string.IsNullOrEmpty(essai.RefEssai))
                {
                    return BadRequest(new { Message = "La référence de l'essai ne peut pas être vide." });
                }

                if (string.IsNullOrEmpty(essai.NomEssai))
                {
                    essai.NomEssai = "Essai sans nom";
                }

                var newEssai = await _essaisExpansionService.AddEssaiExpansionAsync(essai);
                return CreatedAtAction(nameof(GetEssaiExpansionByRef), new { refEssai = newEssai.RefEssai }, newEssai);
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = $"Erreur lors de l'ajout de l'essai d'expansion : {ex.Message}" });
            }
        }

        /// <summary>
        /// Met à jour un essai d'expansion avec une logique métier spécifique.
        /// </summary>
        /// <param name="refEssai">Référence de l'essai à mettre à jour.</param>
        /// <param name="essai">Essai d'expansion avec les nouvelles valeurs.</param>
        /// <returns>Ok si la mise à jour a réussi, NotFound ou BadRequest sinon.</returns>
        public async Task<IActionResult> UpDateEssaiExpansion(string refEssai, Essai_Expansion essai)
        {
            try
            {
                // Logique métier spécifique avant la mise à jour
                if (string.IsNullOrEmpty(essai.NomEssai))
                {
                    essai.NomEssai = "Essai sans nom";
                }

                var success = await _essaisExpansionService.UpDateEssaiExpansionAsync(refEssai, essai);
                if (!success)
                {
                    return NotFound(new { Message = $"Essai d'expansion avec la référence {refEssai} introuvable." });
                }
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = $"Erreur lors de la mise à jour de l'essai d'expansion : {ex.Message}" });
            }
        }

        /// <summary>
        /// Supprime un essai d'expansion par sa référence avec une logique métier spécifique.
        /// </summary>
        /// <param name="refEssai">Référence de l'essai à supprimer.</param>
        /// <returns>Ok si la suppression a réussi, NotFound sinon.</returns>
        public async Task<IActionResult> DeleteEssaiExpansion(string refEssai)
        {
            try
            {
                var success = await _essaisExpansionService.DeleteEssaiExpansionAsync(refEssai);
                if (!success)
                {
                    return NotFound(new { Message = $"Essai d'expansion avec la référence {refEssai} introuvable." });
                }
                return Ok(new { Message = $"Essai d'expansion {refEssai} supprimé avec succès." });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = $"Erreur lors de la suppression de l'essai d'expansion : {ex.Message}" });
            }
        }

        /// <summary>
        /// Récupère les essais d'expansion par référence de forage avec une logique métier spécifique.
        /// </summary>
        /// <param name="refEssai">Référence de l'essai.</param>
        /// <returns>Liste des essais d'expansion pour l'essai spécifié.</returns>
        public async Task<IActionResult> GetEssaisExpansionByForage(string refEssai)
        {
            try
            {
                var essais = await _essaisExpansionService.GetEssaisExpansionByRefEssaiAsync(refEssai);
                return Ok(essais);
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = $"Erreur lors de la récupération des essais d'expansion pour l'essai {refEssai} : {ex.Message}" });
            }
        }

        /// <summary>
        /// Récupère les essais d'expansion par référence de sonde avec une logique métier spécifique.
        /// </summary>
        /// <param name="refSonde">Référence de la sonde.</param>
        /// <returns>Liste des essais d'expansion pour la sonde spécifiée.</returns>
        public async Task<IActionResult> GetEssaisExpansionByRefSonde(string refSonde)
        {
            try
            {
                var essais = await _essaisExpansionService.GetEssaiExpansionByRefAsync(refSonde);
                return Ok(essais);
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = $"Erreur lors de la récupération des essais d'expansion pour la sonde {refSonde} : {ex.Message}" });
            }
        }

        /// <summary>
        /// Génère un rapport PDF pour un essai d'expansion à partir de sa référence.
        /// </summary>
        /// <param name="refEssai">Référence de l'essai d'expansion.</param>
        /// <returns>Un fichier PDF ou une réponse d'erreur.</returns>
        public async Task<IActionResult> GenerateRapportEssaiExpansion(string refEssai)
        {
            try
            {
                // 1. Récupération de l'essai d'expansion
                if (string.IsNullOrWhiteSpace(refEssai))
                {
                    return BadRequest(new
                    {
                        Success = false,
                        Message = "La référence de l'essai ne peut pas être vide."
                    });
                }

                // On suppose que GetEssaisExpansionByRefEssaiAsync retourne une liste d'essais
                var essais = await _essaisExpansionService.GetEssaisExpansionByRefEssaiAsync(refEssai);

                // Si la liste est nulle ou vide, on retourne une erreur
                if (essais == null || !essais.Any())
                {
                    return NotFound(new
                    {
                        Success = false,
                        Message = $"Aucun essai d'expansion trouvé avec la référence {refEssai}."
                    });
                }

                // On prend le premier essai de la liste (ou applique une logique spécifique si nécessaire)
                var essai = essais.FirstOrDefault();

                // 2. Génération du document PDF avec QuestPDF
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
                            .Text("Rapport d'Essai d'Expansion")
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
                                    info.Item().Text($"Essai : {essai?.NomEssai ?? "Non spécifié"}")
                                        .FontSize(14)
                                        .Bold();

                                    info.Item().Text($"Référence : {essai?.RefEssai ?? "Non spécifiée"}")
                                        .FontSize(12);

                                    info.Item().Text($"Date : {essai?.DateEssai:dd/MM/yyyy}")
                                        .FontSize(12);

                                    //info.Item().Text($"Opérateur : {essai?.Operateur ?? "Non spécifié"}")
                                    //    .FontSize(12);
                                });

                                // --- Section 2: Résultats de l'essai ---
                                column.Item().PaddingBottom(15).Column(resultats =>
                                {
                                    resultats.Item().Text("Résultats de l'essai")
                                        .FontSize(14)
                                        .Bold()
                                        .Underline();

                                    // Tableau des résultats
                                    resultats.Item().Table(table =>
                                    {
                                        table.ColumnsDefinition(columns =>
                                        {
                                            columns.ConstantColumn(120);
                                            columns.ConstantColumn(120);
                                        });

                                        // En-têtes
                                        table.Cell().Text("Paramètre").Bold();
                                        table.Cell().Text("Valeur").Bold();

                                        // Lignes de données
                                        //table.Cell().Text("Valeur initiale (mm)");
                                        //table.Cell().Text(essai?.ValeurInitiale?.ToString("F2") ?? "N/A");

                                        //table.Cell().Text("Valeur finale (mm)");
                                        //table.Cell().Text(essai?.ValeurFinale?.ToString("F2") ?? "N/A");

                                        //table.Cell().Text("Expansion (%)");
                                        //table.Cell().Text(essai?.ExpansionPourcentage?.ToString("F2") ?? "N/A");
                                    });
                                });

                                // --- Section 3: Conclusion ---
                                column.Item().PaddingTop(15).Column(conclusion =>
                                {
                                    conclusion.Item().Text("Conclusion")
                                        .FontSize(14)
                                        .Bold()
                                        .Underline();

                                    //conclusion.Item().Text(essai?.Conclusion ?? "Aucune conclusion disponible.")
                                    //    .FontSize(11);
                                });

                                // --- Pied de page ---
                                column.Item().PaddingTop(20).AlignCenter().Text($"Généré le : {DateTime.Now:dd/MM/yyyy HH:mm:ss}")
                                    .FontSize(8)
                                    .Italic();
                            });
                    });
                }).GeneratePdf();

                // 3. Retourne le fichier PDF
                string safeFileName = $"Rapport_EssaiExpansion_{essai?.RefEssai}_{DateTime.Now:yyyyMMdd_HHmmss}.pdf";
                return File(
                    pdfBytes,
                    "application/pdf",
                    safeFileName
                );
            }
            catch (Exception ex)
            {
                // Journalisation de l'erreur (à ajouter dans un vrai projet)
                // _logger.LogError(ex, "Erreur lors de la génération du rapport d'essai d'expansion");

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