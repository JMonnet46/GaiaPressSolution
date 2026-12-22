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
        Task<List<EssaiResistance>> GetAllEssaisResistanceAsync();
        Task<EssaiResistance> GetEssaiResistanceByRefAsync(string refEssai);
        Task<EssaiResistance> AddEssaiResistanceAsync(EssaiResistance essai);
        Task<bool> UpDateEssaiResistanceAsync(string refEssai, EssaiResistance essai);
        Task<bool> DeleteEssaiResistanceAsync(string refEssai);
        Task<List<EssaiResistance>> GetEssaisResistanceByRefEssaiAsync(string refEssai);
        Task<List<EssaiResistance>> GetEssaisResistanceByRefSondeAsync(string refSonde);
        Task<List<EssaiResistance>> GetEssaisResistanceByRefEntrepriseAsync(string refEntreprise); // <-- Ajout
    }
}