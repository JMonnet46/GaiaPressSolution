using GaiaPressShared.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace GaiaPressShared.Interfaces
{
    public interface ITestService
    {
        Task<List<Essai_Forage>> GetEssaisByForageRefAsync(string refForage);
        Task<Essai_Forage> GetEssaiByRefAsync(string refEssai);
        Task AddEssaiAsync(Essai_Forage essai);
        Task UpDateEssaiAsync(Essai_Forage essai);
        Task DeleteEssaiAsync(string refEssai);
    }
}
