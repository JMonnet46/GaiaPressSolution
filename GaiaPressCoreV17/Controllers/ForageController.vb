Imports System.Linq
Imports System.Threading
Imports System.Threading.Tasks
Imports GaiaPressCoreV17.Data
Imports GaiaPressCoreV17.Models
Imports Microsoft.AspNetCore.Mvc
Imports Microsoft.EntityFrameworkCore

Namespace Controllers

    <ApiController>
    <Route("api/[controller]")>
    Public Class ForageController
        Inherits ControllerBase

        Public ReadOnly _dbContext As GaiaPress_Db_Context

        Public Sub New(dbContext As GaiaPress_Db_Context)
            _dbContext = dbContext
        End Sub

        ''' <summary>
        ''' Ajoute un nouveau forage.
        ''' </summary>
        <HttpPost>
        Public Async Function AddForage(forageSession As UnForage) As Task(Of IActionResult)
            Try
                If forageSession Is Nothing Then
                    Return BadRequest(New With {Key .Message = "Le modèle de forage est vide."})
                End If

                ' Vérification de la référence
                If String.IsNullOrWhiteSpace(forageSession.RefForage) Then
                    Return BadRequest(New With {Key .Message = "La référence du forage est requise."})
                End If

                ' Vérification d'existence
                If Await _dbContext.LesForagesDb.AnyAsync(Function(f) f.RefForage = forageSession.RefForage) Then
                    Return Conflict(New With {Key .Message = $"Un forage avec la référence '{forageSession.RefForage}' existe déjà."})
                End If

                ' Ajout et sauvegarde
                _dbContext.LesForagesDb.Add(forageSession)
                Await _dbContext.SaveChangesAsync()

                ' Retourne la réponse avec l'URL de la nouvelle ressource (utilise RefForage comme clé)
                Return CreatedAtAction(
            actionName:="GetForageByRef",
            routeValues:=New With {Key .refForage = forageSession.RefForage},
            value:=forageSession)
            Catch ex As DbUpdateException
                Return BadRequest(New With {Key .Message = $"Erreur de base de données : {ex.Message}"})
            Catch ex As Exception
                Return StatusCode(500, New With {Key .Message = $"Erreur interne : {ex.Message}"})
            End Try
        End Function

        ''' <summary>
        ''' Récupère un forage par sa référence.
        <HttpGet("{refForage}")>
        Public Async Function GetForageByRef(refForages As String) As Task(Of IActionResult)
            Try
                Dim forage = Await _dbContext.LesForagesDb.FirstOrDefaultAsync(Function(f) f.RefForage = refForages, CancellationToken.None)

                If forage Is Nothing Then
                    Return NotFound(New With {Key .Message = $"Forage avec la référence {refForages} introuvable."})
                End If
                Return Ok(forage)
            Catch ex As Exception
                Return BadRequest(New With {Key .Message = $"Erreur : {ex.Message}"})
            End Try
        End Function
    End Class
End Namespace

