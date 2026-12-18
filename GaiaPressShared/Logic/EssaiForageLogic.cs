using GaiaPressShared.Controllers;
using GaiaPressShared.Data;
using GaiaPressShared.Interfaces;
using GaiaPressShared.Models;
using GaiaPressShared.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using System;
using System.IO;
using System.Linq;
using System.Reflection.Metadata;
using System.Threading.Tasks;

namespace GaiaPressShared.Logic
{
    /// <summary>
    /// Classe de logique métier pour la gestion des essais de forage.
    /// </summary>
    public class EssaiForageLogic : ControllerBase
    {
        // Déclarations avec les bons types
        public GaiaPress_Db_Context _dbContext { get; set; }
        public GaiaPress_Db_Context _context { get; set; }

        private readonly IForageService _service;

        // Propriétés pour stocker les données
        public Essai_Forage MonEssaiForage { get; set; }
        public Essai_Forage MyEssaiForage { get; set; }

        // Constructeur avec injection de dépendances
        public EssaiForageLogic(GaiaPress_Db_Context dbContext, IForageService service)
        {
            _dbContext = dbContext;
            _service = service;
            _context = _dbContext;
        }

        // Constructeur par défaut (à éviter si possible)
        public EssaiForageLogic()
        {
            // Créer une instance de DbContextOptionsBuilder
            var optionsBuilder = new DbContextOptionsBuilder<GaiaPress_Db_Context>();
            // Configurer la connexion (exemple avec SQL Server)
            optionsBuilder.UseSqlServer("GaiaPress");

            // Instancier _dbContext avec les options
            _dbContext = new GaiaPress_Db_Context(optionsBuilder.Options);
            _context = _dbContext;
        }

        /// <summary>
        /// Définit l'essai de forage actuel.
        /// </summary>
        public void SetMyEssaiForage(Essai_Forage essai)
        {
            MyEssaiForage = essai;
        }

        // ======================
        // Gestion des Essais de Forage
        // ======================

        /// <summary>
        /// Récupère un essai de forage par sa référence.
        /// </summary>
        /// <param name="refEssai">Référence de l'essai.</param>
        /// <returns>Essai de forage correspondant ou NotFound.</returns>
        public async Task<IActionResult> GetEssaiForageByRef(string refEssai)
        {
            try
            {
                var essai = await _context.ListeEssaiForageDb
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

        /// <summary>
        /// Met à jour un essai de forage.
        /// </summary>
        /// <param name="refEssai">Référence de l'essai à mettre à jour.</param>
        /// <param name="essai">Données de l'essai mises à jour.</param>
        /// <returns>Résultat de l'opération.</returns>
        public async Task<IActionResult> UpDateEssaiForage(string refEssai, Essai_Forage essai)
        {
            var existingEssai = await _context.ListeEssaiForageDb
                .FirstOrDefaultAsync(e => e.RefEssai == refEssai);

            if (existingEssai == null)
            {
                return NotFound();
            }

            // Mise à jour des propriétés
            _context.Entry(existingEssai).CurrentValues.SetValues(essai);

            try
            {
                await _context.SaveChangesAsync();
                return NoContent();
            }
            catch (DbUpdateConcurrencyException)
            {
                return Conflict();
            }
        }

        // ======================
        // Gestion des Mesures d'Essais de Forage
        // ======================

        /// <summary>
        /// Récupère les mesures associées à un essai de forage.
        /// </summary>
        /// <param name="refEssai">Référence de l'essai.</param>
        /// <returns>Liste des mesures de l'essai.</returns>
        public async Task<IActionResult> GetMesuresByEssai(string refEssai)
        {
            var mesures = await _context.ListeMesureEssaiForageDb
                .Where(m => m.RefEssai == refEssai)
                .ToListAsync();

            if (mesures == null || mesures.Count == 0)
            {
                return NotFound();
            }

            return Ok(mesures);
        }

        public async Task<IActionResult> AddEssaiForage(Essai_Forage essai)
        {
            try
            {
                if (essai == null)
                {
                    return BadRequest(new { Message = "L'essai de forage ne peut pas être vide." });
                }

                _context.ListeEssaiForageDb.Add(essai);
                await _context.SaveChangesAsync();
                return CreatedAtAction(nameof(GetEssaiForageByRef), new { refEssai = essai.RefEssai }, essai);
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = $"Erreur : {ex.Message}" });
            }
        }

        /// <summary>
        /// Supprime un essai de forage par sa référence.
        /// </summary>
        /// <param name="refEssai">Référence de l'essai à supprimer.</param>
        /// <returns>Résultat de l'opération.</returns>
        public async Task<IActionResult> DeleteEssaiForage(string refEssai)
        {
            try
            {
                if (string.IsNullOrEmpty(refEssai))
                {
                    return BadRequest(new { Message = "La référence de l'essai ne peut pas être vide." });
                }

                var essaiToDelete = await _context.ListeEssaiForageDb
                    .FirstOrDefaultAsync(e => e.RefEssai == refEssai);

                if (essaiToDelete == null)
                {
                    return NotFound(new { Message = $"Essai avec la référence {refEssai} introuvable." });
                }

                _context.ListeEssaiForageDb.Remove(essaiToDelete);
                await _context.SaveChangesAsync();
                return Ok(new { Message = $"Essai {refEssai} supprimé avec succès." });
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
        /// Génère un rapport PDF pour un essai de forage.
        /// </summary>
        ///// <summary>
        /// Génère un rapport PDF pour un essai de forage à partir de sa référence.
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
                var essai = await _context.ListeEssaiForageDb
                    .FirstOrDefaultAsync(e => e.RefEssai == refEssai);

                if (essai == null)
                {
                    return NotFound(new
                    {
                        Success = false,
                        Message = $"Essai avec la référence {refEssai} introuvable."
                    });
                }

                // Récupérer les mesures associées
                var mesures = await _context.ListeMesureEssaiForageDb
                    .Where(m => m.RefEssai == refEssai)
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

                                    info.Item().Text($"Forage : {essai.RefForage ?? "Non spécifié"}")
                                        .FontSize(12);

                                    info.Item().Text($"Chantier : {essai.RefChantier ?? "Non spécifié"}")
                                        .FontSize(12);

                                    info.Item().Text($"Date : {essai.DateEssai:dd/MM/yyyy}")
                                        .FontSize(12);
                                });

                                // --- Section 2: Mesures associées ---
                                if (mesures != null && mesures.Any())
                                {
                                    column.Item().PaddingBottom(15).Column(mesuresSection =>
                                    {
                                        mesuresSection.Item().Text("Mesures associées")
                                            .FontSize(14)
                                            .Bold()
                                            .Underline();

                                        mesuresSection.Item().PaddingTop(5);

                                        // Liste des mesures
                                        foreach (var mesure in mesures)
                                        {
                                            mesuresSection.Item().Text($"- Indice {mesure.IndiceMesure}: {mesure.ToString()}")
                                                .FontSize(12);
                                        }
                                    });
                                }
                                else
                                {
                                    column.Item().Text("Aucune mesure associée à cet essai.")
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
                string safeFileName = $"Rapport_EssaiForage_{essai.RefEssai}_{DateTime.Now:yyyyMMdd_HHmmss}.pdf";
                return File(pdfBytes, "application/pdf", safeFileName);
            }
            catch (Exception ex)
            {
                // Journalisation de l'erreur (à ajouter dans un vrai projet)
                // _logger.LogError(ex, "Erreur lors de la génération du rapport d'essai de forage");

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