Using GaiaPressCoreV17.Models;
Using System.Collections.Generic;

Namespace GaiaPressCoreV17.Services
{
    /// <summary>
    /// Interface pour la gestion des chantiers.
    /// </summary>
    Public Interface IChantierService
    {
        IEnumerable<UnChantier> GetAllChantiers();
        UnChantier GetChantierById(int id);
        IEnumerable<UnChantier> GetChantiersByRefEntreprise(string refEntreprise);
        void AddChantier(UnChantier chantier);
        void UpdateChantier(UnChantier chantier);
        void DeleteChantier(int id);
    }
}