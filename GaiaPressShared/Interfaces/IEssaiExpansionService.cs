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
        Task<List<Essai_Expansion>> GetAllEssaisExpansionAsync();
        Task<Essai_Expansion> GetEssaiExpansionByRefAsync(string refEssai);
        Task<Essai_Expansion> AddEssaiExpansionAsync(Essai_Expansion essai);
        Task<bool> UpdateEssaiExpansionAsync(string refEssai, Essai_Expansion essai);
        Task<bool> DeleteEssaiExpansionAsync(string refEssai);
        Task<List<Essai_Expansion>> GetEssaisExpansionByRefEssaiAsync(string refEssai);
        Task<List<Essai_Expansion>> GetEssaisExpansionByRefSondeAsync(string refSonde);
        Task<List<Essai_Expansion>> GetEssaisExpansionByRefEntrepriseAsync(string refEntreprise); // <-- Ajout
    }
}