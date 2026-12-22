using GaiaPressShared.Models;

namespace GaiaPressShared.Interfaces
{
    public interface IEssaiForageService
    {
        Task<IEnumerable<EssaiForage>> GetAllEssaisForageAsync();
        Task<EssaiForage> GetEssaiForageByIdAsync(int id);
        Task AddEssaiForageAsync(EssaiForage essai);
        Task UpDateEssaiForageAsync(EssaiForage essai);
        Task DeleteEssaiForageAsync(int id);
        Task<IEnumerable<EssaiForage>> GetEssaisForageByRefEntrepriseAsync(string refEntreprise); // <-- Ajout pour RefEntreprise
    }
}