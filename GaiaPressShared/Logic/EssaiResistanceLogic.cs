using GaiaPressShared.Data;
using GaiaPressShared.Models;
using GaiaPressShared.Services;
//using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuestPDF.Fluent;
using System;
using System.Reflection.Metadata;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

namespace GaiaPressCoreV17.Logic
{
    /// <summary>
    /// Logique métier pour la gestion des essais de résistance.
    /// </summary>
    public class EssaiResistanceLogic : ControllerBase
    {
        private readonly EssaisResistanceDbService _EssaisResistanceDbService;
        private readonly GaiaPress_Db_Context _dbContext;

        /// <summary>
        /// Initialise une nouvelle instance de EssaiResistanceLogic.
        /// </summary>
        /// <param name="EssaisResistanceDbService">Service pour les essais de résistance.</param>
        /// <param name="dbContext">Contexte de base de données.</param>
        public EssaiResistanceLogic(EssaisResistanceDbService EssaisResistanceDbService, GaiaPress_Db_Context dbContext)
        {
            _EssaisResistanceDbService = EssaisResistanceDbService;
            _dbContext = dbContext;
        }

        /// <summary>
        /// Récupère tous les essais de résistance avec une logique métier spécifique.
        /// </summary>
        /// <returns>Liste de tous les essais de résistance.</returns>
        public async Task<IActionResult> GetAllEssaisResistanceDb()
        {
            try
            {
                var essais = await _EssaisResistanceDbService.GetAllEssaisResistanceDb();
                return Ok(essais);
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = $"Erreur lors de la récupération des essais de résistance : {ex.Message}" });
            }
        }

        /// <summary>
        /// Récupère un essai de résistance par sa référence avec une logique métier spécifique.
        /// </summary>
        /// <param name="refEssai">Référence de l'essai de résistance.</param>
        /// <returns>Essai de résistance correspondant ou NotFound.</returns>
        public async Task<IActionResult> GetEssaiResistanceByRef(string refEssai)
        {
            try
            {
                var essai = await _EssaisResistanceDbService.GetEssaiResistanceByRef(refEssai);
                if (essai == null)
                {
                    return NotFound(new { Message = $"Essai de résistance avec la référence {refEssai} introuvable." });
                }
                return Ok(essai);
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = $"Erreur lors de la récupération de l'essai de résistance : {ex.Message}" });
            }
        }

        /// <summary>
        /// Ajoute un essai de résistance avec une logique métier spécifique.
        /// </summary>
        /// <param name="essai">Essai de résistance à ajouter.</param>
        /// <returns>Essai de résistance ajouté ou BadRequest en cas d'erreur.</returns>
        public async Task<IActionResult> AddEssaiResistance(Essai_Resistance essai)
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

                var newEssai = await _EssaisResistanceDbService.AddEssaiResistance(essai);
                return CreatedAtAction(nameof(GetEssaiResistanceByRef), new { refEssai = newEssai.RefEssai }, newEssai);
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = $"Erreur lors de l'ajout de l'essai de résistance : {ex.Message}" });
            }
        }

        /// <summary>
        /// Met à jour un essai de résistance avec une logique métier spécifique.
        /// </summary>
        /// <param name="refEssai">Référence de l'essai à mettre à jour.</param>
        /// <param name="essai">Essai de résistance avec les nouvelles valeurs.</param>
        /// <returns>Ok si la mise à jour a réussi, NotFound ou BadRequest sinon.</returns>
        public async Task<IActionResult> UpdateEssaiResistance(string refEssai, Essai_Resistance essai)
        {
            try
            {
                // Logique métier spécifique avant la mise à jour
                if (string.IsNullOrEmpty(essai.nomEssai))
                {
                    essai.nomEssai = "Essai sans nom";
                }

                var success = await _EssaisResistanceDbService.UpdateEssaiResistance(refEssai, essai);
                if (!success)
                {
                    return NotFound(new { Message = $"Essai de résistance avec la référence {refEssai} introuvable." });
                }
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = $"Erreur lors de la mise à jour de l'essai de résistance : {ex.Message}" });
            }
        }

        /// <summary>
        /// Supprime un essai de résistance par sa référence avec une logique métier spécifique.
        /// </summary>
        /// <param name="refEssai">Référence de l'essai à supprimer.</param>
        /// <returns>Ok si la suppression a réussi, NotFound sinon.</returns>
        public async Task<IActionResult> DeleteEssaiResistance(string refEssai)
        {
            try
            {
                var success = await _EssaisResistanceDbService.DeleteEssaiResistance(refEssai);
                if (!success)
                {
                    return NotFound(new { Message = $"Essai de résistance avec la référence {refEssai} introuvable." });
                }
                return Ok(new { Message = $"Essai de résistance {refEssai} supprimé avec succès." });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = $"Erreur lors de la suppression de l'essai de résistance : {ex.Message}" });
            }
        }

        /// <summary>
        /// Récupère les essais de résistance par référence de forage avec une logique métier spécifique.
        /// </summary>
        /// <param name="refEssai">Référence de l'essai.</param>
        /// <returns>Liste des essais de résistance pour le forage spécifié.</returns>
        public async Task<IActionResult> GetEssaisResistanceDbByForage(string refEssai)
        {
            try
            {
                var essais = await _EssaisResistanceDbService.GetEssaisResistanceDbByRefEssai(refEssai);
                return Ok(essais);
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = $"Erreur lors de la récupération des essais de résistance pour l'essai {refEssai} : {ex.Message}" });
            }
        }

        /// <summary>
        /// Récupère les essais de résistance par référence de sonde avec une logique métier spécifique.
        /// </summary>
        /// <param name="refSonde">Référence de la sonde.</param>
        /// <returns>Liste des essais de résistance pour la sonde spécifiée.</returns>
        public async Task<IActionResult> GetEssaisResistanceDbByrefSonde(string refSonde)
        {
            try
            {
                var essais = await _EssaisResistanceDbService.GetEssaisResistanceDbByRefSonde(refSonde);
                return Ok(essais);
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = $"Erreur lors de la récupération des essais de résistance pour la sonde {refSonde} : {ex.Message}" });
            }
        }

        /// <summary>
        /// Génère un rapport PDF pour un essai de résistance.
        /// </summary>
        /// <param name="refEssai">Référence de l'essai.</param>
        /// <returns>Résultat d'action avec le PDF généré.</returns>
        public async Task<IActionResult> GenerateRapportEssaiResistance(string refEssai)
        {
            try
            {
                var essai = await _EssaisResistanceDbService.GetEssaiResistanceByRef(refEssai);
                if (essai == null)
                {
                    return NotFound(new { Message = $"Essai de résistance avec la référence {refEssai} introuvable." });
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
                                column.Item().Text("Rapport pour l'essai de résistance : " + essai.nomEssai)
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