Imports GaiaPressCoreV17.Models

Namespace Services
    Public Interface IForageService
        Function GetAllForages() As IEnumerable(Of UnForage)
        Function GetForageById(id As Integer) As UnForage
        Sub AddForage(forage As UnForage)
        Sub UpdateForage(forage As UnForage)
        Sub DeleteForage(id As Integer)
    End Interface
End Namespace