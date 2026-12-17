using GaiaPressShared.Data;
using GaiaPressShared.Models;
using GaiaPressShared.Interfaces;
using Microsoft.EntityFrameworkCore;
using GaiaPressShared.Services; // Pour AuthService

namespace GaiaPressShared.Services
{
    public class EssaiForageService : IEssaiForageService
    {
        private readonly GaiaPress_Db_Context _context;
        private readonly AuthService _authService; // Injection de AuthService

        public EssaiForageService(
            GaiaPress_Db_Context context,
            AuthService authService)
        {
            _context = context;
            _authService = authService;
        }

        public async Task<IEnumerable<Essai_Forage>> GetAllEssaisForageAsync()
        {
            var currentRefEntreprise = _authService.CurrentRefEntreprise;
            return await _context.ListeEssaiForageDb
                .Where(e => e.RefEntreprise == currentRefEntreprise)
                .ToListAsync();
        }

        public async Task<Essai_Forage> GetEssaiForageByIdAsync(int id)
        {
            var currentRefEntreprise = _authService.CurrentRefEntreprise;
            return await _context.ListeEssaiForageDb
                .FirstOrDefaultAsync(e => e.Ie == id && e.RefEntreprise == currentRefEntreprise)
                ?? throw new KeyNotFoundException($"EssaiForage avec Id {id} introuvable.");
        }

        public async Task AddEssaiForageAsync(Essai_Forage essai)
        {
            essai.RefEntreprise = _authService.CurrentRefEntreprise; // <-- Ajout de RefEntreprise
            _context.ListeEssaiForageDb.Add(essai);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateEssaiForageAsync(Essai_Forage essai)
        {
            essai.RefEntreprise = _authService.CurrentRefEntreprise; // <-- Mise à jour de RefEntreprise
            _context.ListeEssaiForageDb.Update(essai);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteEssaiForageAsync(int id)
        {
            var essai = await GetEssaiForageByIdAsync(id);
            _context.ListeEssaiForageDb.Remove(essai);
            await _context.SaveChangesAsync();
        }

        // <-- Nouvelle méthode pour filtrer par RefEntreprise
        public async Task<IEnumerable<Essai_Forage>> GetEssaisForageByRefEntrepriseAsync(string refEntreprise)
        {
            return await _context.ListeEssaiForageDb
                .Where(e => e.RefEntreprise == refEntreprise)
                .ToListAsync();
        }
    }
}