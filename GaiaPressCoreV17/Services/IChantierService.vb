Imports GaiaPressCoreV17.GaiaPressCoreV17.Models
Imports GaiaPressCoreV17.Models

Namespace GaiaPressCoreV17.Services
    Public Interface IChantierService
        Function GetAllChantiers() As IEnumerable(Of UnChantier)
        Function GetChantierById(id As Integer) As UnChantier
        Sub AddChantier(chantier As UnChantier)
        Sub UpdateChantier(chantier As UnChantier)
        Sub DeleteChantier(id As Integer)
    End Interface
End Namespace
