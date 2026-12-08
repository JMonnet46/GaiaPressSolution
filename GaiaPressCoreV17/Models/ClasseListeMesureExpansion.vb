Namespace Models
    Public Class Liste_MesureExpansion
        Public Property ListeMesureExpansion As New List(Of MesureExpansion)

        Private _items As List(Of MesureExpansion)

        ' =========================================================
        ' Constructeur
        '==========================================================
        Public Sub New()
            _items = New List(Of MesureExpansion)
        End Sub
    End Class
End Namespace