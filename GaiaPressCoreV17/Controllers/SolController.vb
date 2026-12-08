Imports GaiaPressCoreV17.Data
Imports GaiaPressCoreV17.Models
Imports GaiaPressCoreV17.Services
Imports Microsoft.AspNetCore.Mvc
Imports Microsoft.EntityFrameworkCore
Imports System.Linq
Imports System.Threading.Tasks



Namespace Controllers

    ''' <summary>
    ''' Contrôleur API pour la gestion des sols.
    ''' </summary>
    <ApiController>
    <Route("api/[controller]")>
    Public Class SolController

        Inherits ControllerBase

        ' ✅ Déclarer les dépendances
        Public ReadOnly _context As GaiaPress_Db_Context
        Public ReadOnly _ChantierService As ChantierService

        ''' <summary>
        ''' Constructeur avec injection de dépendances.
        Public Sub New(context As GaiaPress_Db_Context, ChantierService As ChantierService)
            _context = context
            _ChantierService = ChantierService
        End Sub


        ' GET: api/Sol
        <HttpGet>
        Public Async Function GetAllSols() As Task(Of IActionResult)
            Try
                Dim sols = Await _context.ListeSolDb.ToListAsync()
                Return Ok(sols)
            Catch ex As Exception
                Return StatusCode(500, $"Erreur lors de la récupération des sols: {ex.Message}")
            End Try
        End Function


        ' ======================
        ' POST: api/Sol
        ' ======================
        ''' <summary>
        ''' Ajoute un nouveau sol.
        ''' </summary>
        ' POST: api/Sol

        <HttpGet("{id}")>
        Public Async Function GetSolById(id As String) As Task(Of IActionResult)
            Try
                Dim sol = Await _context.ListeSolDb.FirstOrDefaultAsync(Function(s) s.RefSol = id)
                If sol Is Nothing Then
                    Return NotFound($"Le sol avec l'ID {id} n'existe pas.")
                End If
                Return Ok(sol)
            Catch ex As Exception
                Return StatusCode(500, $"Erreur lors de la récupération du sol: {ex.Message}")
            End Try
        End Function

        ' POST: api/Sol
        <HttpPost>
        Public Async Function CreateSol(soil As Sol) As Task(Of IActionResult)
            Try
                If soil Is Nothing Then
                    Return BadRequest("Le sol ne peut pas être null.")
                End If

                ' ✅ Correction : AnyAsync avec prédicat valide
                If Await _context.ListeSolDb.AnyAsync(Function(s) s.RefSol = soil.RefSol) Then
                    Return Conflict($"Un sol avec l'ID {soil.RefSol} existe déjà.")
                End If

                _context.ListeSolDb.Add(soil)
                Await _context.SaveChangesAsync()
                Return CreatedAtAction(NameOf(GetSolById), New With {.id = soil.RefSol}, soil)
            Catch ex As Exception
                Return StatusCode(500, $"Erreur lors de la création du sol: {ex.Message}")
            End Try
        End Function


        <HttpDelete("{id}")>
        Public Async Function DeleteSol(id As String) As Task(Of IActionResult)
            Try
                Dim sol = Await _context.ListeSolDb.FirstOrDefaultAsync(Function(s) s.RefSol = id)
                If sol Is Nothing Then
                    Return NotFound($"Le sol avec l'ID {id} n'existe pas.")
                End If

                _context.ListeSolDb.Remove(sol)
                Await _context.SaveChangesAsync()
                Return NoContent()
            Catch ex As Exception
                Return StatusCode(500, $"Erreur lors de la suppression du sol: {ex.Message}")
            End Try
        End Function

        ' ======================
        ' PUT: api/Sol/{id}
        ' ======================
        ''' <summary>
        ''' Met à jour un sol existant.
        ' PUT: api/Sol/{id}
        <HttpPut("{id}")>
        Public Async Function UpdateSol(id As String, sol As Sol) As Task(Of IActionResult)
            Try
                If id <> sol.RefSol Then
                    Return BadRequest("L'ID du sol ne correspond pas à l'ID dans l'URL.")
                End If

                Dim existingSol = Await _context.ListeSolDb.FirstOrDefaultAsync(Function(s) s.RefSol = id)
                If existingSol Is Nothing Then
                    Return NotFound($"Le sol avec l'ID {id} n'existe pas.")
                End If

                _context.Entry(existingSol).CurrentValues.SetValues(sol)
                Await _context.SaveChangesAsync()
                Return NoContent()
            Catch ex As Exception
                Return StatusCode(500, $"Erreur lors de la mise à jour du sol: {ex.Message}")
            End Try
        End Function

        ' ======================
        ' GET: api/Sol/ByChantier/{ChantierId}
        ' ======================
        ''' <summary>
        ''' Récupère tous les sols associés à un Chantier.
        ''' </summary>
        <HttpGet("ByChantier/{ChantierId}")>
        Public Async Function GetSolsByChantier(ChantierId As String) As Task(Of IActionResult)
            Try
                ' ✅ Syntaxe correcte pour votre modèle ( ListSols,  RefChantier)
                Dim Chantier = Await _context.LesChantiersDb _
                .Include(Function(c) c.ListSols) _
                .FirstOrDefaultAsync(Function(c) c.RefChantier = ChantierId)

                If Chantier Is Nothing Then
                    Return NotFound($"Le Chantier avec l'ID {ChantierId} n'existe pas.")
                End If

                Return Ok(Chantier. ListSols)
            Catch ex As Exception
                Return StatusCode(500, $"Erreur lors de la récupération des sols du Chantier: {ex.Message}")
            End Try
        End Function




    End Class
End Namespace
