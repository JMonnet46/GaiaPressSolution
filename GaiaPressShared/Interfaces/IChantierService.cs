using GaiaPressShared.Models;

namespace GaiaPressShared.Interfaces
{
    /// <summary>
    /// Interface pour la gestion des chantiers.
    /// </summary>
    public interface IChantierService
    {
        IEnumerable<UnChantier> GetAllChantiers();
        UnChantier GetChantierById(int id);
        IEnumerable<UnChantier> GetChantiersByRefEntreprise(string refEntreprise);
        void AddChantier(UnChantier chantier);
        void UpdateChantier(UnChantier chantier);
        void DeleteChantier(int id);
    }
}