using System.IO;
using System.Threading;
using System.Threading.Tasks;
using GaiaPressShared.Data;
using GaiaPressShared.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuestPDF.Fluent;
using QuestPDF.Infrastructure;

namespace GaiaPressShared.Logic
{
    /// <summary>
    /// Classe de logique métier pour la gestion des mesures d'essais de forage.
    /// </summary>
    public class MesureEssaiForageLogic : ControllerBase
    {
        private readonly GaiaPress_Db_Context _context;

        /// <summary>
        /// Initialise une nouvelle instance de MesureEssaiForageLogic.
        /// </summary>
        /// <param name="context">Contexte de base de données.</param>
        public MesureEssaiForageLogic(GaiaPress_Db_Context context)
        {
            _context = context;
        }

        // Propriétés pour stocker la mesure et l'essai associés
        public MesureEssaiForage CurrentMesure { get; set; }
        public Essai_Forage CurrentEssaiForage { get; set; }

        /// <summary>
        /// Ajoute une mesure à un essai de forage.
        /// </summary>
        /// <param name="refEssai">Référence de l'essai.</param>
        /// <param name="mesure">Mesure à ajouter.</param>
        /// <returns>Résultat de l'opération.</returns>
        public async Task<IActionResult> AddMesureToEssai(string refEssai, MesureEssaiForage mesure)
        {
            try
            {
                // Vérification des arguments
                if (string.IsNullOrEmpty(refEssai))
                {
                    return BadRequest(new { Message = "La référence de l'essai ne peut pas être vide." });
                }

                if (mesure == null)
                {
                    return BadRequest(new { Message = "La mesure ne peut pas être vide." });
                }

                // Assignation de la référence
                mesure.RefEssai = refEssai;

                // Ajout de la mesure
                _context.ListeMesureEssaiForageDb.Add(mesure);

                // Sauvegarde asynchrone
                await _context.SaveChangesAsync();

                // Retour avec CreatedAtAction
                return CreatedAtAction(nameof(GetMesureByIndice), new { indice = mesure.IndiceMesure }, mesure);
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = $"Erreur : {ex.Message}" });
            }
        }

        /// <summary>
        /// Récupère une mesure par son indice.
        /// </summary>
        /// <param name="indice">Indice de la mesure.</param>
        /// <returns>Mesure correspondante ou NotFound.</returns>
        public async Task<IActionResult> GetMesureByIndice(int indice)
        {
            try
            {
                var mesure = await _context.ListeMesureEssaiForageDb
                    .FirstOrDefaultAsync(m => m.IndiceMesure == indice);

                if (mesure == null)
                {
                    return NotFound();
                }

                return Ok(mesure);
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = $"Erreur : {ex.Message}" });
            }
        }

        /// <summary>
        /// Récupère une mesure par son indice.
        /// </summary>
        /// <param name="indice">Indice de la mesure.</param>
        /// <returns>Mesure correspondante ou NotFound.</returns>
        public async Task<IActionResult> GetMesure(int indice)
        {
            var mesure = await _context.ListeMesureEssaiForageDb
                .FirstOrDefaultAsync(m => m.IndiceMesure == indice);

            if (mesure == null)
            {
                return NotFound();
            }

            return Ok(mesure);
        }

        /// <summary>
        /// Met à jour une mesure.
        /// </summary>
        /// <param name="indice">Indice de la mesure à mettre à jour.</param>
        /// <param name="mesure">Données de la mesure mises à jour.</param>
        /// <returns>Résultat de l'opération.</returns>
        public async Task<IActionResult> UpdateMesure(int indice, MesureEssaiForage mesure)
        {
            var existingMesure = await _context.ListeMesureEssaiForageDb
                .FirstOrDefaultAsync(m => m.IndiceMesure == indice);

            if (existingMesure == null)
            {
                return NotFound();
            }

            // Mise à jour des propriétés
            existingMesure.IndiceMesure = mesure.IndiceMesure;
            existingMesure.RefEssai = mesure.RefEssai;
            // Ajoutez d'autres propriétés selon votre modèle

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

        /// <summary>
        /// Supprime une mesure par son indice.
        /// </summary>
        /// <param name="indice">Indice de la mesure à supprimer.</param>
        /// <returns>Résultat de l'opération.</returns>
        public async Task<IActionResult> DeleteMesure(int indice)
        {
            var mesure = await _context.ListeMesureEssaiForageDb
                .FirstOrDefaultAsync(m => m.IndiceMesure == indice);

            if (mesure == null)
            {
                return NotFound();
            }

            _context.ListeMesureEssaiForageDb.Remove(mesure);

            try
            {
                await _context.SaveChangesAsync();
                return NoContent();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// Récupère toutes les mesures pour un essai spécifique.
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

        /// <summary>
        /// Génère un rapport PDF pour une mesure spécifique.
        /// </summary>
        /// <param name="indice">Indice de la mesure.</param>
        /// <returns>Résultat d'action avec le PDF généré.</returns>
        public async Task<IActionResult> GenerateRapportMesure(int indice)
        {
            // Récupérer la mesure
            var mesure = await _context.ListeMesureEssaiForageDb
                .FirstOrDefaultAsync(m => m.IndiceMesure == indice);

            if (mesure == null)
            {
                return NotFound();
            }

            // Récupérer l'essai associé
            var essai = await _context.ListeEssaiForageDb
                .FirstOrDefaultAsync(e => e.RefEssai == mesure.RefEssai, CancellationToken.None);

            string essaiNom = essai != null ? essai.NomEssai : "Inconnu";

            // Générer le PDF avec QuestPDF
            byte[] pdfBytes = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Content().PaddingVertical(20).Column(column =>
                    {
                        // Titre
                        column.Item().Text($"Rapport pour la mesure : Indice {indice}")
                            .FontSize(20)
                            .Bold();

                        // Espacement
                        column.Item().PaddingVertical(10);

                        // Référence de l'essai
                        column.Item().Text($"Essai : {essaiNom} ({mesure.RefEssai})")
                            .FontSize(14);

                        // Espacement
                        column.Item().PaddingVertical(5);

                        // Indice de la mesure
                        column.Item().Text($"Indice : {mesure.IndiceMesure}")
                            .FontSize(12);

                        // Ajoutez d'autres propriétés de la mesure ici
                        // Exemple : column.Item().Text($"Valeur : {mesure.Valeur}").FontSize(12);
                    });
                });
            }).GeneratePdf();

            // Retourner le PDF
            return File(pdfBytes, "application/pdf", $"rapport_mesure_{indice}.pdf");
        }

        /// <summary>
        /// Génère un rapport PDF pour toutes les mesures d'un essai.
        /// </summary>
        /// <param name="refEssai">Référence de l'essai.</param>
        /// <returns>Résultat d'action avec le PDF généré.</returns>
        public async Task<IActionResult> GenerateRapportMesuresByEssai(string refEssai)
        {
            try
            {
                // Récupérer les mesures associées à l'essai
                var mesures = await _context.ListeMesureEssaiForageDb
                    .Where(m => m.RefEssai == refEssai)
                    .ToListAsync(CancellationToken.None);

                if (mesures == null || mesures.Count == 0)
                {
                    return NotFound(new { Message = $"Aucune mesure trouvée pour l'essai {refEssai}." });
                }

                // Récupérer l'essai associé
                var essai = await _context.ListeEssaiForageDb
                    .FirstOrDefaultAsync(e => e.RefEssai == refEssai, CancellationToken.None);

                string essaiNom = essai != null ? essai.NomEssai : "Inconnu";

                // Générer le PDF avec QuestPDF
                byte[] pdfBytes = Document.Create(container =>
                {
                    container.Page(page =>
                    {
                        page.Content().PaddingVertical(20).Column(column =>
                        {
                            // Titre
                            column.Item().Text($"Rapport des mesures pour l'essai : {essaiNom}")
                                .FontSize(20)
                                .Bold();

                            // Espacement
                            column.Item().PaddingVertical(10);

                            // Référence de l'essai
                            column.Item().Text($"Essai : {refEssai}")
                                .FontSize(14);

                            // Espacement
                            column.Item().PaddingVertical(5);

                            // Nombre de mesures
                            column.Item().Text($"Nombre de mesures : {mesures.Count}")
                                .FontSize(12);

                            // Espacement
                            column.Item().PaddingVertical(10);

                            // Titre pour les mesures
                            column.Item().Text("Liste des mesures :")
                                .FontSize(16)
                                .Bold();

                            // Espacement
                            column.Item().PaddingVertical(5);

                            // En-tête du tableau des mesures
                            column.Item().Row(row =>
                            {
                                row.RelativeItem().Column(col => col.Item().Text("Indice").FontSize(12).Bold());
                                row.RelativeItem().Column(col => col.Item().Text("Pression").FontSize(12).Bold());
                                row.RelativeItem().Column(col => col.Item().Text("Volume15").FontSize(12).Bold());
                                row.RelativeItem().Column(col => col.Item().Text("Volume30").FontSize(12).Bold());
                                row.RelativeItem().Column(col => col.Item().Text("Volume60").FontSize(12).Bold());
                                row.RelativeItem().Column(col => col.Item().Text("Contrainte Radiale").FontSize(12).Bold());
                                row.RelativeItem().Column(col => col.Item().Text("Déformation").FontSize(12).Bold());
                                row.RelativeItem().Column(col => col.Item().Text("PNF").FontSize(12).Bold());
                                row.RelativeItem().Column(col => col.Item().Text("VNF").FontSize(12).Bold());
                            });

                            // Espacement
                            column.Item().PaddingVertical(5);

                            // Ligne de séparation
                            column.Item().Row(row =>
                            {
                                for (int i = 0; i < 9; i++)
                                {
                                    row.RelativeItem().Column(col => col.Item().Text("-----").FontSize(12));
                                }
                            });

                            // Espacement
                            column.Item().PaddingVertical(5);

                            // Liste des mesures
                            foreach (var m in mesures)
                            {
                                column.Item().Row(row =>
                                {
                                    row.RelativeItem().Column(col => col.Item().Text(m.IndiceMesure.ToString()).FontSize(10));
                                    row.RelativeItem().Column(col => col.Item().Text(m.Pression.HasValue ? m.Pression.Value.ToString("0.00") : "N/A").FontSize(10));
                                    row.RelativeItem().Column(col => col.Item().Text(m.Volume15.HasValue ? m.Volume15.Value.ToString("0.00") : "N/A").FontSize(10));
                                    row.RelativeItem().Column(col => col.Item().Text(m.Volume30.HasValue ? m.Volume30.Value.ToString("0.00") : "N/A").FontSize(10));
                                    row.RelativeItem().Column(col => col.Item().Text(m.Volume60.HasValue ? m.Volume60.Value.ToString("0.00") : "N/A").FontSize(10));
                                    row.RelativeItem().Column(col => col.Item().Text(m.ContrainteRadiale.HasValue ? m.ContrainteRadiale.Value.ToString("0.00") : "N/A").FontSize(10));
                                    row.RelativeItem().Column(col => col.Item().Text(m.Deformation.HasValue ? m.Deformation.Value.ToString("0.0000") : "N/A").FontSize(10));
                                    row.RelativeItem().Column(col => col.Item().Text(m.PNF.HasValue ? m.PNF.Value.ToString("0.00") : "N/A").FontSize(10));
                                    row.RelativeItem().Column(col => col.Item().Text(m.VNF.HasValue ? m.VNF.Value.ToString("0.00") : "N/A").FontSize(10));
                                });
                            }
                        });
                    });
                }).GeneratePdf();

                // Retourner le PDF
                return File(pdfBytes, "application/pdf", $"rapport_mesures_{refEssai}.pdf");
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = $"Erreur : {ex.Message}" });
            }
        }
    }
}