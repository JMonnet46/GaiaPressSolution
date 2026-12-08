Imports GaiaPressCoreV17.Services

Namespace Models

    Public Class Liste_Chantier
        Public Property ListeChantierSession As New List(Of UnChantier)

        ' =========================================================
        ' Constructeur
        '==========================================================
        Public Sub New()
            '_items = New List(Of Chantier)
            ' ✅ Correction : Suppression de la référence à _items
            ' Initialisation déjà faite par la déclaration de la propriété
        End Sub

        Public Function IsRefChantierUnique(ByVal ref As String) As Boolean
            ' Vérification de l'unicité d'une référence
            ' Donne une référence unique au nouveau forage
            Dim i As Integer
            Dim unique As Boolean

            unique = True

            ' i est le Numéro du Forage à vérifierh
            Do While (i < ListeChantierSession.Count) And unique
                unique = (ListeChantierSession(i).RefChantier <> ref)
                If unique Then Exit Do
                i = i + 1
            Loop

            If MyChantier Is Nothing Then
                MyChantier = New UnChantier
            End If

            If unique Then MyChantier = ListeChantierSession(i)

            IsRefChantierUnique = unique
        End Function

    End Class
End Namespace
