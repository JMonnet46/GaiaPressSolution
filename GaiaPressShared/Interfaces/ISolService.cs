using GaiaPressShared.Models;

namespace GaiaPressShared.Interfaces;

public interface ISolService
{
    Task<List<Sol>> GetAllSols();
    Task<Sol?> GetSolByRefSol(string refSol);
    Task<Sol> AddSol(Sol sol);
    Task<bool> UpdateSol(string refSol, Sol sol);
    Task<bool> DeleteSolByRefSol(string refSol);
    Task<bool> DeleteSolsByRefChantier(string refChantier);
}