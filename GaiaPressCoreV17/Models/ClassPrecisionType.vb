Namespace Models

    Public Class PrecisionType

        Public Structure Valeurs
            Public ReadOnly PrP As Double   ' Précision pression
            Public ReadOnly PrV As Double   ' Précision volume
            Public ReadOnly PrZ As Double   ' Précision profondeur
            Public ReadOnly PrG As Double   ' Précision poids volumique
            Public ReadOnly PrL As Double   ' Précision longueur
            Public ReadOnly PrD As Double   ' Précision diamètre
            Public ReadOnly PrT As Double   ' Précision temps

            Public Sub New(prP As Double, prV As Double, prZ As Double, prG As Double,
                           prL As Double, prD As Double, prT As Double)
                Me.PrP = prP
                Me.PrV = prV
                Me.PrZ = prZ
                Me.PrG = prG
                Me.PrL = prL
                Me.PrD = prD
                Me.PrT = prT
            End Sub
        End Structure

        ''' <summary>
        ''' Retourne les valeurs de précision associées à une classe (A, B ou C).
        ''' </summary>
        Public Shared Function GetValeurs(classe As String) As Valeurs
            Select Case classe?.ToUpperInvariant()
                Case "A"
                    Return New Valeurs(25, 2, 0.2, 0.1, 1, 0.1, 1)
                Case "B"
                    Return New Valeurs(15, 1, 0.2, 0.1, 1, 0.1, 0.5)
                Case Else ' "C" et valeur inconnue
                    Return New Valeurs(10, 0.1, 0.2, 0.1, 1, 0.1, 0.5)
            End Select
        End Function

    End Class

End Namespace