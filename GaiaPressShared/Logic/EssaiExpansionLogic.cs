using GaiaPressShared.Data;
using GaiaPressShared.Models;
using GaiaPressShared.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuestPDF.Fluent;
using System;
using System.Reflection.Metadata;
using System.Threading.Tasks;

namespace GaiaPressCoreV17.Logic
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
                var essais = await _essaisExpansionService.GetAllEssaisExpansion();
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
                var essai = await _essaisExpansionService.GetEssaiExpansionByRef(refEssai);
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

                if (string.IsNullOrEmpty(essai.nomEssai))
                {
                    essai.nomEssai = "Essai sans nom";
                }

                var newEssai = await _essaisExpansionService.AddEssaiExpansion(essai);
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
        public async Task<IActionResult> UpdateEssaiExpansion(string refEssai, Essai_Expansion essai)
        {
            try
            {
                // Logique métier spécifique avant la mise à jour
                if (string.IsNullOrEmpty(essai.nomEssai))
                {
                    essai.nomEssai = "Essai sans nom";
                }

                var success = await _essaisExpansionService.UpdateEssaiExpansion(refEssai, essai);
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
                var success = await _essaisExpansionService.DeleteEssaiExpansion(refEssai);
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
                var essais = await _essaisExpansionService.GetEssaisExpansionByRefEssai(refEssai);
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
                var essais = await _essaisExpansionService.GetEssaiExpansionByRef(refSonde);
                return Ok(essais);
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = $"Erreur lors de la récupération des essais d'expansion pour la sonde {refSonde} : {ex.Message}" });
            }
        }

        public async Task<IActionResult> GenerateRapportEssaiExpansion(string refEssai)
        {
            try
            {
                var essai = await _essaisExpansionService.GetEssaiExpansionByRef(refEssai);
                if (essai == null)
                {
                    return NotFound(new { Message = $"Essai d'expansion avec la référence {refEssai} introuvable." });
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
                                column.Item().Text("Rapport pour l'essai d'expansion : " + essai.nomEssai)
                                    .FontSize(20)
                                    .Bold();

                                // Espacement
                                column.Item().PaddingVertical(10);

                                // Référence
                                column.Item().Text("Référence : " + essai.RefEssai)
                                    .FontSize(14);

                                // Espacement
                                column.Item().PaddingVertical(5);

                                // Date
                                column.Item().Text("Date : " + essai.dateEssai.ToString("dd/MM/yyyy"))
                                    .FontSize(12);
                            });
                    });
                }).GeneratePdf();

                // Retourner le PDF
                return File(pdfBytes, "application/pdf", $"rapport_mesure{refEssai}.pdf");
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = $"Erreur lors de la génération du rapport : {ex.Message}" });
            }
        }
    }
}