using GaiaPressShared.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace GaiaPressShared.interfaces
{
    /// <summary>
    /// Interface pour la gestion des essais de résistance.
    /// </summary>
    public interface IEssaiResistanceService
    {
        Task<List<Essai_Resistance>> GetAllEssaisResistanceAsync();
        Task<Essai_Resistance> GetEssaiResistanceByRefAsync(string refEssai);
        Task<Essai_Resistance> AddEssaiResistanceAsync(Essai_Resistance essai);
        Task<bool> UpDateEssaiResistanceAsync(string refEssai, Essai_Resistance essai);
        Task<bool> DeleteEssaiResistanceAsync(string refEssai);
        Task<List<Essai_Resistance>> GetEssaisResistanceByRefEssaiAsync(string refEssai);
        Task<List<Essai_Resistance>> GetEssaisResistanceByRefSondeAsync(string refSonde);
        Task<List<Essai_Resistance>> GetEssaisResistanceByRefEntrepriseAsync(string refEntreprise); // <-- Ajout
    }
}