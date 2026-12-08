using GaiaPressCoreV17.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace GaiaPressBlazorWebAPP.Interfaces
{
    public interface ITestService
    {
        Task<List<Essai_Forage>> GetEssaisByForageRefAsync(string refForage);
        Task<Essai_Forage> GetEssaiByRefAsync(string refEssai);
        Task AddEssaiAsync(Essai_Forage essai);
        Task UpdateEssaiAsync(Essai_Forage essai);
        Task DeleteEssaiAsync(string refEssai);
    }
}
