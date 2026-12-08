Namespace GaiaPressCoreV17.Services
    Public Interface IEssaiResistanceService
        Function GetAllEssaisResistance() As IEnumerable(Of Models.Essai_Resistance)
        Function GetEssaiResistanceById(id As Integer) As Models.Essai_Resistance
        Sub AddEssaiResistance(essai As Models.Essai_Resistance)
        Sub UpdateEssaiResistance(essai As Models.Essai_Resistance)
        Sub DeleteEssaiResistance(id As Integer)
    End Interface
End Namespace
