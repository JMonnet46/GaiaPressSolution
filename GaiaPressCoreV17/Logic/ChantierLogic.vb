' Imports pour ASP.NET Core MVC
Imports System.Collections.Generic
Imports System.IO
Imports System.Linq
Imports System.Threading.Tasks
'Imports GaiaPressCoreV17.
Imports GaiaPressCoreV17.Models
Imports GaiaPressCoreV17.Services
Imports GaiaPressCoreV17.Data
Imports Microsoft.AspNetCore.Mvc
' Imports pour Entity Framework Core
Imports Microsoft.EntityFrameworkCore
' Imports pour QuestPDF
Imports QuestPDF.Fluent
Imports QuestPDF.Helpers
Imports QuestPDF.Infrastructure


Namespace Logic
    ''' <summary>
    ''' Classe de logique métier pour la gestion des Chantiers.
    ''' </summary>
    Public Class ChantierLogic
        Inherits ControllerBase



        Private ReadOnly _context As GaiaPress_Db_Context
        Public Property MyChantier As UnChantier

        ''' <summary>
        ''' Constructeur pour injecter le contexte de base de données.
        ''' </summary>
        ''' <param name="context">Contexte de base de données GaiaPress.</param>
        Public Sub New(context As GaiaPress_Db_Context)
            _context = context
        End Sub

        ''' <summary>
        ''' Définit le Chantier courant.
        ''' </summary>
        ''' <param name="chant">Chantier à définir comme courant.</param>
        Public Sub SetMyChantier(chant As UnChantier)
            MyChantier = chant
        End Sub

        Public Async Function GenerateRapport(ChantierId As Integer) As Task(Of IActionResult)
            ' Récupérer le Chantier
            Dim ChantierAssocie = Await _context.LesChantiersDb.FindAsync(ChantierId)
            If ChantierAssocie Is Nothing Then
                Return NotFound()
            End If

            ' Générer le PDF avec QuestPDF (syntaxe moderne et correcte)
            Dim pdfBytes = Document.Create(Sub(doc)
                                               doc.Page(Sub(page)
                                                            page.Content().
                PaddingVertical(20).
                Column(Sub(column)
                           ' Titre
                           column.Item().Text("Rapport pour le Chantier : " & ChantierAssocie.NomChantier).
                        FontSize(20).
                        Bold()

                           ' Espacement
                           column.Item().PaddingVertical(10)

                           ' Date
                           column.Item().Text("Date : " & DateTime.Now.ToString("dd/MM/yyyy HH:mm")).
                        FontSize(14)

                           ' Espacement
                           column.Item().PaddingVertical(5)

                           ' Référence
                           column.Item().Text("Référence : " & ChantierAssocie.RefChantier).
                        FontSize(12)
                       End Sub)
                                                        End Sub)
                                           End Sub).GeneratePdf()

            ' Retourner le PDF
            Return File(pdfBytes, "application/pdf", "rapport_Chantier.pdf")
        End Function

        ''' Récupère un Chantier par son ID.
        Public Async Function GetChantier(ChantierId As Integer) As Task(Of IActionResult)
            Dim ChantierAssocie = Await _context.LesChantiersDb.FindAsync(ChantierId)
            If ChantierAssocie Is Nothing Then
                Return NotFound()
            End If
            Return Ok(ChantierAssocie)
        End Function

        ''' <summary>
        Public Async Function UpDateChantier(ChantierId As Integer, Chantier As UnChantier) As Task(Of IActionResult)
            Dim ChantierAssocie = Await _context.LesChantiersDb.FindAsync(ChantierId)
            If ChantierAssocie Is Nothing Then
                Return NotFound()
            End If

            ' Mise à jour des propriétés
            ChantierAssocie.NomChantier = Chantier.NomChantier
            ChantierAssocie.DescriptifChantier = Chantier.DescriptifChantier
            ChantierAssocie.RefClient = Chantier.RefClient
            ChantierAssocie.Entreprise = Chantier.Entreprise
            ChantierAssocie.Adresse = Chantier.Adresse
            ChantierAssocie.Telephone = Chantier.Telephone
            ChantierAssocie.Reference = Chantier.Reference

            Try
                Await _context.SaveChangesAsync()
                Return NoContent()
            Catch ex As DbUpdateConcurrencyException
                Return Conflict()
            End Try
        End Function
    End Class
End Namespace

