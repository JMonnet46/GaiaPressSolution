using GaiaPressShared.Models;

namespace GaiaPressShared.Interfaces
{
    public interface IEssaiForageService
    {
        Task<IEnumerable<Essai_Forage>> GetAllEssaisForageAsync();
        Task<Essai_Forage> GetEssaiForageByIdAsync(int id);
        Task AddEssaiForageAsync(Essai_Forage essai);
        Task UpdateEssaiForageAsync(Essai_Forage essai);
        Task DeleteEssaiForageAsync(int id);
        Task<IEnumerable<Essai_Forage>> GetEssaisForageByRefEntrepriseAsync(string refEntreprise); // <-- Ajout pour RefEntreprise
    }
}