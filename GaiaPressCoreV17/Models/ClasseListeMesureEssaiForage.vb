Namespace Models

    Public Class Liste_MesureEssaiForage
        Public Property ListeMesureEssaiForageSession As New List(Of MesureEssaiForage)
        Public Property RefEssai As String
        Public Overridable Property Essai As Essai_Forage

        Private _items As List(Of MesureEssaiForage)

        ' =========================================================
        ' Constructeur
        '==========================================================
        Public Sub New()
            _items = New List(Of MesureEssaiForage)
        End Sub
    End Class
End Namespace

