using GaiaPressShared.Models;

namespace GaiaPressShared.Interfaces
{
    public interface IForageService
    {
        Task<List<UnForage>> GetForagesByChantierAsync(string refChantier);
        Task<UnForage> GetForageByRefAsync(string refForage);
        Task<List<UnForage>> GetForagesByRefEntrepriseAsync(string refEntreprise); // <-- Ajout
        UnForage? CurrentForage { get; set; }
    }
}