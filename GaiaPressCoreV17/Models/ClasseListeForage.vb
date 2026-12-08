''' <summary>
''' Classe dédiée à la gestion d'une liste de forages en mémoire
''' </summary>
''' Imports System.Collections.Generic
Imports System.Collections.Generic
Imports System.Linq
Imports ContexteForages = GaiaPressCoreV17.Data
Imports GaiaPressCoreV17.Models
Imports GaiaPressCoreV17.Data

Public Class ListeForages


    ''' <summary>
    ''' Liste des forages en session (en mémoire)
    ''' </summary>
    Public Property LesForagesDbSession As New List(Of UnForage)


    Public Sub New()

    End Sub


    ''' <summary>
    ''' Charge tous les forages depuis la base de données
    ''' </summary>
    Public Sub LoadForages(context As GaiaPress_Db_Context)
        LesForagesDbSession = context.LesForagesDb.ToList()
    End Sub

    ''' <summary>
    ''' Ajoute un nouveau forage à la liste et à la base de données
    ''' </summary>
    Public Sub AddForage(forage As UnForage, context As GaiaPress_Db_Context)
        context.LesForagesDb.Add(forage)
        context.SaveChanges()

        LesForagesDbSession.Add(forage)
    End Sub

    Public Function IsRefForageUnique(
    ByVal ref As String,
        context As GaiaPress_Db_Context) As Boolean

        Return Not context.LesForagesDb.Any(
        Function(f) f.RefForage = ref)
    End Function

    ''' <summary>
    ''' Met à jour un forage existant dans la liste et en base de données
    ''' </summary>
    Public Sub UpdateForage(forageToUpdate As UnForage, context As GaiaPress_Db_Context)
        Dim existingForage = Me.LesForagesDbSession.FirstOrDefault(
            Function(f) f.RefForage = forageToUpdate.RefForage
        )

        If existingForage IsNot Nothing Then
            context.Entry(existingForage).CurrentValues.SetValues(forageToUpdate)
            context.SaveChanges()
        Else
            AddForage(forageToUpdate, context)
        End If
    End Sub

    ''' <summary>
    ''' Supprime un forage de la liste et de la base de données
    ''' </summary>
    Public Sub DeleteForage(refForage As String, context As GaiaPress_Db_Context)
        Dim forageToDelete = Me.LesForagesDbSession.FirstOrDefault(
            Function(f) f.RefForage = refForage
        )

        If forageToDelete IsNot Nothing Then
            Me.LesForagesDbSession.Remove(forageToDelete)
            ' ✅ Correction : Utilisation de ForagesDb
            context.LesForagesDb.Remove(forageToDelete)
            context.SaveChanges()
        End If
    End Sub

    ''' <summary>
    ''' Recherche un forage par sa référence
    ''' </summary>
    Public Function GetForageByRef(refForage As String) As UnForage
        Return Me.LesForagesDbSession.FirstOrDefault(
            Function(f) f.RefForage = refForage
        )
    End Function
End Class
