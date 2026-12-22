using GaiaPressShared.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace GaiaPressShared.Interfaces
{
    public interface ITestService
    {
        Task<List<EssaiForage>> GetEssaisByForageRefAsync(string refForage);
        Task<EssaiForage> GetEssaiByRefAsync(string refEssai);
        Task AddEssaiAsync(EssaiForage essai);
        Task UpDateEssaiAsync(EssaiForage essai);
        Task DeleteEssaiAsync(string refEssai);
    }
}
