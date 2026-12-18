using GaiaPressShared.Models;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace GaiaPressShared.Services
{
    public class PdfService
    {
        // Méthode pour générer un PDF pour un chantier
        public byte[] GenerateChantierPDF(UnChantier chantier)
        {
            byte[] pdfBytes = Document.Create(doc =>
            {
                doc.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(25);
                    page.DefaultTextStyle(x => x.FontSize(10).FontFamily("Arial"));

                    page.Header()
                        .Text("Rapport de Chantier")
                        .FontSize(18)
                        .Bold()
                        .AlignCenter();

                    page.Content()
                        .PaddingVertical(10)
                        .Column(column =>
                        {
                            column.Item().Text($"Nom du Chantier : {chantier.NomChantier ?? "Non spécifié"}")
                                .FontSize(14)
                                .Bold();

                            column.Item().Text($"Référence : {chantier.RefChantier ?? "Non spécifiée"}")
                                .FontSize(12);

                            column.Item().Text($"Localisation : {chantier.Localisation ?? "Non spécifiée"}")
                                .FontSize(12);

                            column.Item().Text($"Date de début : {chantier.DateDebut:dd/MM/yyyy}")
                                .FontSize(12);

                            column.Item().Text($"Date de fin prévue : {chantier.DateFinPrevue:dd/MM/yyyy}")
                                .FontSize(12);

                            column.Item().PaddingTop(20).AlignCenter().Text($"Généré le : {DateTime.Now:dd/MM/yyyy HH:mm:ss}")
                                .FontSize(8)
                                .Italic();
                        });
                });
            }).GeneratePdf();

            return pdfBytes;
        }
    }
}