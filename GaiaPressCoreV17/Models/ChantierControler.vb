Imports System.Drawing
Imports System.Drawing.Imaging
'Imports GaiaPressCoreV17.Data
Imports GaiaPressCoreV17.Logic
Imports GaiaPressCoreV17.Models
Imports GaiaPressCoreV17.Data
Imports GaiaPressCoreV17.Services  ' Remplacez par le namespace correct de vos services

Imports Microsoft.AspNetCore.Mvc



<ApiController>
<Route("api/[controller]")>
Public Class ChantierController
    Inherits ControllerBase
    Private ReadOnly _context As GaiaPress_Db_Context
    Private ReadOnly _chantierLogic As ChantierLogic
    Private ReadOnly _chantierService As ChantierService   ' ← nouveau

    Public Sub New(context As GaiaPress_Db_Context, chantierService As ChantierService)
        _context = context
        _chantierService = chantierService
        _chantierLogic = New GaiaPressCoreV17.Logic.ChantierLogic(_context)
    End Sub

    ' Récupérer la liste des chantiers
    <HttpGet>
    Public Function GetChantiers(refChantier As String) As IActionResult
        'Dim refChantier As String = "VOTRE_REFERENCE"  ' Remplacez par la référence du chantier
        'Dim Chantier As UnChantier = ChantierService.GetChantierbyRef(refChantier)
        Dim Chantier As UnChantier = _chantierService.GetChantierbyRef(refChantier)
        Return Ok(Chantier)
    End Function

    ' Générer un PDF pour un chantier
    <HttpGet("{id}/pdf")>
    Public Function GeneratePDF(refChantier As String) As IActionResult
        'Dim chantier As UnChantier = ChantierService.GetChantierbyRef(refChantier)
        Dim chantier As UnChantier = _chantierService.GetChantierbyRef(refChantier)
        Dim pdfBytes As Byte() = PdfService.GenerateChantierPDF(chantier)
        Return File(pdfBytes, "application/pdf", $"Chantier_{refChantier}.pdf")
    End Function

    ' Recevoir une capture d'écran du client
    <HttpPost("screenshot")>
    Public Function SaveScreenshot(<FromBody> model As ScreenshotModel) As IActionResult
        ' Sauvegarder l'image reçue du client
        Dim imageBytes As Byte() = model.ImageData

        System.IO.File.WriteAllBytes($"C:\Temp\Screenshot_{DateTime.Now:yyyyMMdd_HHmmss}.png", imageBytes)
        Return Ok()
    End Function
End Class