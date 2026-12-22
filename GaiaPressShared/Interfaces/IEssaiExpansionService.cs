using GaiaPressShared.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace GaiaPressShared.Interfaces
{
    /// <summary>
    /// Interface pour la gestion des essais d'expansion.
    /// </summary>
    public interface IEssaiExpansionService
    {
        Task<List<EssaiExpansion>> GetAllEssaisExpansionAsync();
        Task<EssaiExpansion> GetEssaiExpansionByRefAsync(string refEssai);
        Task<EssaiExpansion> AddEssaiExpansionAsync(EssaiExpansion essai);
        Task<bool> UpDateEssaiExpansionAsync(string refEssai, EssaiExpansion essai);
        Task<bool> DeleteEssaiExpansionAsync(string refEssai);
        Task<List<EssaiExpansion>> GetEssaisExpansionByRefEssaiAsync(string refEssai);
        Task<List<EssaiExpansion>> GetEssaisExpansionByRefSondeAsync(string refSonde);
        Task<List<EssaiExpansion>> GetEssaisExpansionByRefEntrepriseAsync(string refEntreprise); // <-- Ajout
    }
}