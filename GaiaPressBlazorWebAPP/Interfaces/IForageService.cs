using GaiaPressCoreV17.Models;

namespace GaiaPressBlazorWebAPP.Interfaces
{
    public interface IForageService
    {
        Task<List<UnForage>> GetForagesByChantierAsync(string refChantier);
        Task<UnForage> GetForageByRefAsync(string refForage);
        UnForage? CurrentForage { get; set; }
    }
}