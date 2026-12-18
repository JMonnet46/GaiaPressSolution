using GaiaPressShared.Data;
using GaiaPressShared.Models;
using GaiaPressShared.Services;
using Microsoft.EntityFrameworkCore;
using QuestPDF.Fluent ;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection.Metadata;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using QuestPdfDocument = QuestPDF.Fluent.Document;


// Namespace adapté pour C#
namespace GaiaPressShared.Logic
{
    /// <summary>
    /// Classe de logique métier pour la gestion des Chantiers.
    /// </summary>
    /// 
    
    public class ChantierLogic : ControllerBase
    {
        private readonly GaiaPress_Db_Context _context;
        public UnChantier MyChantier { get; set; }

        /// <summary>
        /// Constructeur pour injecter le contexte de base de données.
        /// </summary>
        /// <param name="context">Contexte de base de données GaiaPress.</param>
        public ChantierLogic(GaiaPress_Db_Context context)
        {
            _context = context;
        }

        /// <summary>
        /// Définit le Chantier courant.
        /// </summary>
        /// <param name="chant">Chantier à définir comme courant.</param>
        public void SetMyChantier(UnChantier chant)
        {
            MyChantier = chant;
        }

        public async Task<IActionResult> GenerateRapport(int ChantierId)
        {
            //var document = QuestPDF.Fluent.Document;
            // Récupérer le Chantier
            var ChantierAssocie = await _context.LesChantiersDb.FindAsync(ChantierId);
            if (ChantierAssocie == null)
            {
                return NotFound();
            }

            // Générer le PDF avec QuestPDF
            var pdfBytes = QuestPDF.Fluent.Document.Create(doc =>
            {
                doc.Page(page =>
                {
                    page.Content()
                        .PaddingVertical(20)
                        .Column(column =>
                        {
                            // Titre
                            column.Item().Text("Rapport pour le Chantier : " + ChantierAssocie.NomChantier)
                                .FontSize(20)
                                .Bold();

                            // Espacement
                            column.Item().PaddingVertical(10);

                            // Date
                            column.Item().Text("Date : " + System.DateTime.Now.ToString("dd/MM/yyyy HH:mm"))
                                .FontSize(14);

                            // Espacement
                            column.Item().PaddingVertical(5);

                            // Référence
                            column.Item().Text("Référence : " + ChantierAssocie.RefChantier)
                                .FontSize(12);
                        });
                });
            }).GeneratePdf();

            // Retourner le PDF
            return File(pdfBytes, "application/pdf", "rapport_Chantier.pdf");
        }

        /// <summary>
        /// Récupère un Chantier par son ID.
        /// </summary>
        public async Task<IActionResult> GetChantier(int ChantierId)
        {
            var ChantierAssocie = await _context.LesChantiersDb.FindAsync(ChantierId);
            if (ChantierAssocie == null)
            {
                return NotFound();
            }
            return Ok(ChantierAssocie);
        }

        /// <summary>
        /// Met à jour un Chantier.
        /// </summary>
        public async Task<IActionResult> UpdateChantier(int ChantierId, UnChantier chantier)
        {
            var ChantierAssocie = await _context.LesChantiersDb.FindAsync(ChantierId);
            if (ChantierAssocie == null)
            {
                return NotFound();
            }

            // Mise à jour des propriétés
            ChantierAssocie.NomChantier = chantier.NomChantier;
            ChantierAssocie.DescriptifChantier = chantier.DescriptifChantier;
            ChantierAssocie.RefClient = chantier.RefClient;
            ChantierAssocie.Entreprise = chantier.Entreprise;
            ChantierAssocie.Adresse = chantier.Adresse;
            ChantierAssocie.Telephone = chantier.Telephone;
            ChantierAssocie.Reference = chantier.Reference;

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
    }
}