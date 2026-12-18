using GaiaPressShared.Data;
using GaiaPressShared.Models;
using GaiaPressShared.Services;
using GaiaPressShared.Interfaces;

using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuestPDF.Fluent;
using System;
using System.IO;
using System.Linq;
using System.Reflection.Metadata;
using System.Threading.Tasks;
using GaiaPressShared.Controllers;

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
        public async Task<IActionResult> UpdateEssaiForage(string refEssai, Essai_Forage essai)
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
        /// <param name="refEssai">Référence de l'essai.</param>
        /// <returns>Résultat d'action avec le PDF généré.</returns>
        public async Task<IActionResult> GenerateRapportEssai(string refEssai)
        {
            // Récupérer l'essai
            var essai = await _context.ListeEssaiForageDb
                .FirstOrDefaultAsync(e => e.RefEssai == refEssai);

            if (essai == null)
            {
                return NotFound();
            }

            // Récupérer les mesures associées
            var mesures = await _context.ListeMesureEssaiForageDb
                .Where(m => m.RefEssai == refEssai)
                .ToListAsync();

            // Générer le PDF avec QuestPDF
            var pdfBytes = Document.Create(doc =>
            {
                doc.Page(page =>
                {
                    page.Content()
                        .PaddingVertical(20)
                        .Column(column =>
                        {
                            // Titre
                            column.Item().Text("Rapport pour l'essai : " + essai.NomEssai)
                                .FontSize(20)
                                .Bold();

                            // Espacement
                            column.Item().PaddingVertical(10);

                            // Référence
                            column.Item().Text("Référence : " + essai.RefEssai)
                                .FontSize(14);

                            // Espacement
                            column.Item().PaddingVertical(5);

                            // Forage associé
                            column.Item().Text("Forage : " + essai.RefForage)
                                .FontSize(12);

                            // Espacement
                            column.Item().PaddingVertical(5);

                            // Chantier associé
                            column.Item().Text("Chantier : " + essai.RefChantier)
                                .FontSize(12);

                            // Espacement
                            column.Item().PaddingVertical(5);

                            // Date
                            column.Item().Text("Date : " + essai.dateEssai.ToString("dd/MM/yyyy"))
                                .FontSize(12);

                            // Espacement
                            column.Item().PaddingVertical(10);

                            // Titre pour les mesures
                            column.Item().Text("Mesures associées :")
                                .FontSize(16)
                                .Bold();

                            // Liste des mesures
                            foreach (var mesure in mesures)
                            {
                                column.Item().Text($"- Indice {mesure.IndiceMesure}: {mesure.ToString()}")
                                    .FontSize(12);
                            }
                        });
                });
            }).GeneratePdf();

            // Retourner le PDF
            return File(pdfBytes, "application/pdf", $"rapport_essai_{refEssai}.pdf");
        }

        /// <summary>
        /// Génère un rapport PDF pour toutes les mesures d'un essai.
        /// </summary>
        /// <param name="refEssai">Référence de l'essai.</param>
        /// <returns>Résultat d'action avec le PDF généré.</returns>
        public async Task<IActionResult> GenerateRapportMesures(string refEssai)
        {
            // Récupérer les mesures associées à l'essai
            var mesures = await _context.ListeMesureEssaiForageDb
                .Where(m => m.RefEssai == refEssai)
                .ToListAsync();

            if (mesures == null || mesures.Count == 0)
            {
                return NotFound();
            }

            // Générer le PDF avec QuestPDF
            var pdfBytes = Document.Create(doc =>
            {
                doc.Page(page =>
                {
                    page.Content()
                        .PaddingVertical(20)
                        .Column(column =>
                        {
                            // Titre
                            column.Item().Text("Rapport des mesures pour l'essai : " + refEssai)
                                .FontSize(20)
                                .Bold();

                            // Espacement
                            column.Item().PaddingVertical(10);

                            // Liste des mesures
                            foreach (var mesure in mesures)
                            {
                                column.Item().Text($"- Indice {mesure.IndiceMesure}: {mesure.ToString()}")
                                    .FontSize(12);
                            }
                        });
                });
            }).GeneratePdf();

            // Retourner le PDF
            return File(pdfBytes, "application/pdf", $"rapport_mesure{refEssai}.pdf");
        }
    }
}