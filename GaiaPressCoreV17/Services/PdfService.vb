Imports System.IO ' ✅ Pour MemoryStream
Imports System.Threading
Imports GaiaPressCoreV17.Models
Imports GaiaPressShared.Models
Imports iText.Kernel.Pdf ' ✅ Pour PdfWriter, PdfDocument
Imports iText.Layout ' ✅ Pour Document
Imports iText.Layout.Element ' ✅ Pour Paragraph
Imports Microsoft.AspNetCore.Mvc
Imports Microsoft.EntityFrameworkCore

Namespace Services
    Public Class PdfService
        Inherits DbContext

        ' Méthode pour générer un PDF pour un Chantier
        Public Shared Function GenerateChantierPDF(ChantierAssocie As UnChantier) As Byte()
            Using stream = New MemoryStream()
                Dim writer = New PdfWriter(stream)
                Dim pdf = New PdfDocument(writer)
                Dim document = New Document(pdf)

                ' Add un titre
                document.Add(New Paragraph("Fiche du Chantier").SetFontSize(18).SetBold())

                ' Add les détails du Chantier (exemple)
                document.Add(New Paragraph($"Nom : {ChantierAssocie.NomChantier}"))
                document.Add(New Paragraph($"RefChantier. : {ChantierAssocie.RefChantier}"))
                document.Add(New Paragraph($"Descriptif : {ChantierAssocie.DescriptifChantier}"))
                document.Add(New Paragraph($"RefClient : {ChantierAssocie.RefClient}"))
                document.Add(New Paragraph($"Entreprise : {ChantierAssocie.Entreprise}"))
                document.Add(New Paragraph($"Adresse : {ChantierAssocie.Adresse}"))
                document.Add(New Paragraph($"Telephone : {ChantierAssocie.Telephone}"))
                document.Add(New Paragraph($"Reference : {ChantierAssocie.Reference}"))

                ' Fermer le document
                document.Close()

                ' Retourner le PDF sous forme de tableau d'octets
                Return stream.ToArray()
            End Using
        End Function
    End Class
End Namespace