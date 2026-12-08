Namespace GaiaPressCoreV17.Services
    Public Interface IEssaiForageService
        Function GetAllEssaisForage() As IEnumerable(Of Models.Essai_Forage)
        Function GetEssaiForageById(id As Integer) As Models.Essai_Forage
        Sub AddEssaiForage(essai As Models.Essai_Forage)
        Sub UpdateEssaiForage(essai As Models.Essai_Forage)
        Sub DeleteEssaiForage(id As Integer)
    End Interface
End Namespace