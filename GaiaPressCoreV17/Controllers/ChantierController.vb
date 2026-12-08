Imports GaiaPressCoreV17.Models
Imports GaiaPressCoreV17.Controllers
Imports GaiaPressCoreV17.Services
Imports GaiaPressCoreV17.Logic
Imports Microsoft.AspNetCore.Mvc
Imports Microsoft.EntityFrameworkCore
Imports System.IO
Imports System
Imports GaiaPressCoreV17.Data

Namespace Controllers
    <ApiController>
    <Route("api/[controller]")>
    Public Class ChantierController
        Inherits ControllerBase

        ' Déclaration des dépendances avec injection de dépendances
        Private ReadOnly _context As GaiaPress_Db_Context
        Private ReadOnly _ChantierLogic As ChantierLogic

        ' Constructeur avec injection de dépendances
        Private ReadOnly _ChantierAssocie As UnChantier
        Private ReadOnly _ListeChantierAssocie As Liste_Chantier

        Private ReadOnly _dataService As DataService  ' Ajoutez cette ligne
        Private ReadOnly _pdfService As PdfService  ' ✅ Déclaration

        Public Sub New(context As GaiaPress_Db_Context)
            _context = context
            _dataService = New DataService(_context)  ' ✅ Passez _context à DataService
            _ChantierAssocie = New UnChantier()
            '_ChantierAssocie = New Chantier(_dataService, _context)
        End Sub

        ' Récupérer la liste des Chantiers
        <HttpGet>
        Public Function GetChantiers() As IActionResult
            Try
                ' Option 1: Utiliser directement le contexte pour récupérer les chantiers
                Dim chantiers = _context.LesChantiersDb.ToList() ' Assurez-vous que _context.LesChantiersDb existe
                If chantiers Is Nothing OrElse chantiers.Count = 0 Then
                    Return NotFound("Aucun chantier trouvé.")
                End If
                Return Ok(chantiers)
            Catch ex As Exception
                Return StatusCode(500, $"Erreur lors de la récupération des chantiers: {ex.Message}")
            End Try
        End Function

        ''Public Function GetAllChantiers() As IActionResult
        ''    Try
        ''        Dim ChantiersAssocies As List(Of Chantier) = _ListeChantierAssocie.GetAllChantier()  ' ✅ Utilise l'instance
        ''        If ChantiersAssocies Is Nothing Then
        ''            Return NotFound("Aucun Chantier trouvé.")
        ''        End If
        ''        Return Ok(ChantiersAssocies)
        ''    Catch ex As Exception
        ''        Return StatusCode(500, $"Erreur lors de la récupération des Chantiers: {ex.Message}")
        ''    End Try
        ''End Function

        <HttpGet("{id}/pdf")>
        Public Function GeneratePDF(RefChantier As String) As IActionResult
            Try
                ' Utiliser FirstOrDefault pour rechercher un chantier par RefChantier
                Dim chantier = _context.LesChantiersDb.FirstOrDefault(Function(c) c.RefChantier = RefChantier)

                If chantier Is Nothing Then
                    Return NotFound($"Le chantier avec l'ID {RefChantier} n'existe pas.")
                End If

                Dim pdfBytes = _pdfService.GenerateChantierPDF(chantier)
                If pdfBytes Is Nothing OrElse pdfBytes.Length = 0 Then
                    Return BadRequest("Impossible de générer le PDF.")
                End If

                Return File(pdfBytes, "application/pdf", $"Chantier_{RefChantier}.pdf")
            Catch ex As Exception
                Return StatusCode(500, $"Erreur lors de la génération du PDF: {ex.Message}")
            End Try
        End Function


        ' Recevoir une capture d'écran du client
        <HttpPost("screenshot")>
        Public Function SaveScreenshot(<FromBody> model As ScreenshotModel) As IActionResult
            Try
                ' Vérification des données reçues
                If model Is Nothing OrElse model.ImageData Is Nothing OrElse model.ImageData.Length = 0 Then
                    Return BadRequest("Aucune donnée d'image reçue.")
                End If

                ' Sauvegarder l'image dans le dossier temporaire
                Dim tempPath As String = Path.Combine(Path.GetTempPath(), $"Screenshot_{DateTime.Now:yyyyMMdd_HHmmss}.png")
                System.IO.File.WriteAllBytes(tempPath, model.ImageData)

                Return Ok(New With {.Message = "Capture d'écran enregistrée avec succès.", .Path = tempPath})
            Catch ex As Exception
                Return StatusCode(500, $"Erreur lors de l'enregistrement de la capture d'écran: {ex.Message}")
            End Try
        End Function
    End Class
End Namespace