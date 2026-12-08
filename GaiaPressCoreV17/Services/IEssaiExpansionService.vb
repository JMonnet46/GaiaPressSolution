Namespace GaiaPressCoreV17.Services
    Public Interface IEssaiExpansionService
        Function GetAllEssaisExpansion() As IEnumerable(Of Models.Essai_Expansion)
        Function GetEssaiExpansionById(id As Integer) As Models.Essai_Expansion
        Sub AddEssaiExpansion(essai As Models.Essai_Expansion)
        Sub UpdateEssaiExpansion(essai As Models.Essai_Expansion)
        Sub DeleteEssaiExpansion(id As Integer)
    End Interface
End Namespace
