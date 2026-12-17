using GaiaPressShared.Data;
using GaiaPressShared.Models;
//using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuestPDF.Fluent;
using System.IO;
using System.Linq;
using System.Reflection.Metadata;
using System.Threading.Tasks;

namespace GaiaPressCoreV17.Logic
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
                return CreatedAtAction(nameof(GetEssaiForageByRef), new { refEssai = essai.refEssai }, essai);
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
        public async Task<IActionResult> UpdateForage(string refForage, UnForage forage)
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
            existingForage.numeroForage = forage.numeroForage;
            existingForage.NomForage = forage.NomForage;
            existingForage.dateForage = forage.dateForage;
            existingForage.materiel = forage.materiel;
            existingForage.outil = forage.outil;
            existingForage.abscisseX = forage.abscisseX;
            existingForage.ordonneeY = forage.ordonneeY;
            existingForage.altitudeZ = forage.altitudeZ;
            existingForage.coteInit = forage.coteInit;
            existingForage.coteFinale = forage.coteFinale;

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
                    .FirstOrDefaultAsync(e => e.refEssai == refEssai);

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
            // Récupérer le forage
            var forage = await _dbContext.LesForagesDb
                .FirstOrDefaultAsync(f => f.RefForage == refForage);

            if (forage == null)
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
                            column.Item().Text("Rapport pour le forage : " + forage.NomForage)
                                .FontSize(20)
                                .Bold();

                            // Espacement
                            column.Item().PaddingVertical(10);

                            // Référence
                            column.Item().Text("Référence : " + forage.RefForage)
                                .FontSize(14);

                            // Espacement
                            column.Item().PaddingVertical(5);

                            // Date
                            column.Item().Text("Date : " + forage.dateForage.ToString("dd/MM/yyyy"))
                                .FontSize(12);

                            // Espacement
                            column.Item().PaddingVertical(5);

                            // Chantier associé
                            column.Item().Text("Chantier : " + forage.RefChantier)
                                .FontSize(12);

                            // Espacement
                            column.Item().PaddingVertical(10);

                            // Titre pour les essais
                            column.Item().Text("Essais associés :")
                                .FontSize(16)
                                .Bold();

                            // Liste des essais
                            var essais = _dbContext.ListeEssaiForageDb
                                .Where(e => e.RefForage == refForage)
                                .ToList();

                            foreach (var essai in essais)
                            {
                                column.Item().Text($"- {essai.refEssai} : {essai.nomEssai}")
                                    .FontSize(12);
                            }
                        });
                });
            }).GeneratePdf();

            // Retourner le PDF
            return File(pdfBytes, "application/pdf", $"rapport_forage_{refForage}.pdf");
        }

        /// <summary>
        /// Génère un rapport PDF pour un essai de forage.
        /// </summary>
        /// <param name="refEssai">Référence de l'essai.</param>
        /// <returns>Résultat d'action avec le PDF généré.</returns>
        public async Task<IActionResult> GenerateRapportEssai(string refEssai)
        {
            // Récupérer l'essai
            var essai = await _dbContext.ListeEssaiForageDb
                .FirstOrDefaultAsync(e => e.refEssai == refEssai);

            if (essai == null)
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

                            // Date
                            column.Item().Text("Date : " + essai.dateEssai.ToString("dd/MM/yyyy"))
                                .FontSize(12);
                        });
                });
            }).GeneratePdf();

            // Retourner le PDF
            return File(pdfBytes, "application/pdf", $"rapport_essai_{refEssai}.pdf");
        }
    }
}
