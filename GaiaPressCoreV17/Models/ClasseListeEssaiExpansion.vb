Imports Microsoft.EntityFrameworkCore
Imports GaiaPressCoreV17.Services

Namespace Models

    Public Class ListeEssaiExpansion

        ' ======= Propriétés de Liste ===========
        'Public Property ListeEssaiExpansionsDb As New List(Of EssaiExpansion)
        Public Property ListeEssaiExpansionsDb As New List(Of Essai_Expansion)

        Public FichierListeEssaiExpansionsDb As String
        'Public MyListeEssaiExpansionsDb As FrmExpansion
        Public EventsSuspendus As Boolean

        Public IsSaved As Boolean

        ' ✅ Liste interne
        Private _items As List(Of Essai_Expansion)

        Public Sub New()
            _items = New List(Of Essai_Expansion)
        End Sub

        Public Event HasBeenModified()


        ' ================================================================================
        ' Gestion de List Expansion
        ' ================================================================================
        ' Add un Sol

        Public Sub AddExpansion(EssaiExpansion As Essai_Expansion)
            Me.ListeEssaiExpansionsDb.Add(EssaiExpansion)
            ' Lier le forage au Chantier (si nécessaire)
            'EssaiExpansion.SetRefEssaiExpansion(EssaiExpansion.GetRefEssai)
        End Sub

        Public Function GetEssaiExpansionParRefEssai(refEssai As String) As Essai_Expansion
            For Each E As Essai_Expansion In Me.ListeEssaiExpansionsDb
                If E.GetRefEssai = refEssai Then
                    Return E
                End If
            Next
            Return Nothing
        End Function

        Public Function GetEssaiExpansionParRefSonde(refSonde As String, rang As Integer) As Essai_Expansion
            Dim i As Integer
            For Each E As Essai_Expansion In Me.ListeEssaiExpansionsDb
                If E.GetRefSonde = refSonde And i >= rang Then
                    Return E
                End If
                i = i + 1
            Next
            Return Nothing
        End Function

        ' Delete un Essai par référence
        Public Sub DeleteEssaiExpansion(refEssai As String)
            Dim EssaiADelete As Essai_Expansion = GetEssaiExpansionParRefEssai(refEssai)
            If EssaiADelete IsNot Nothing Then
                Me.ListeEssaiExpansionsDb.Remove(EssaiADelete)
            End If
        End Sub


        ' Mettre à jour un Essai
        Public Sub MettreAJourEssaiExpansion(refEssai As String, nouvelEssai As Essai_Expansion)
            Dim EssaiExpansion As Essai_Expansion = GetEssaiExpansionParRefEssai(refEssai)
            If EssaiExpansion IsNot Nothing Then
                EssaiExpansion = nouvelEssai
                'Sol. dateEssai = nouvelleDate
            End If
        End Sub

        Public Sub CloseListeEssaiExpansionsDb()

            ' fermeture de la Liste des Sondes (fermeture de sa fenêtre)
            'Call MyListeSonde.CloseChantier()

            ' Extinction des menus liés au Chantier
            'Call ActivationMenus(False)

            ' Effacement de la référence vers le Chantier
            MyListeEssaiExpansionSession = Nothing

            ' Nettoyage de l'arborescence
            'TreeViewArbo.Nodes.Clear()
        End Sub

        Public Sub Show()
            MyListeSonde.Show()
        End Sub


        Public Function GetFichierName()
            GetFichierName = FichierListeEssaiExpansionsDb
        End Function

        Public Sub IHaveBeenModified()
            ' Génère un événement indiquant que des modifications ont eu lieu
            If Not EventsSuspendus Then
                RaiseEvent HasBeenModified()
                IsSaved = False
            End If
        End Sub

    End Class
End Namespace