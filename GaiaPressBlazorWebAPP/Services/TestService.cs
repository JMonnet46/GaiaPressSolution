// TestService.cs
using GaiaPressBlazorWebAPP.Interfaces;
using GaiaPressCoreV17.Data;
using GaiaPressCoreV17.Models;
using Microsoft.EntityFrameworkCore;

namespace GaiaPressBlazorWebAPP.Services
{
    public class TestService : ITestService
    {
        private readonly GaiaPress_Db_Context _context;

        public TestService(GaiaPress_Db_Context context)
        {
            _context = context;
        }

        public async Task<List<Essai_Forage>> GetEssaisByForageRefAsync(string refForage)
        {
            return await _context.ListeEssaiForageDb
                .Where(e => e.RefForage == refForage)
                .ToListAsync();
        }

        public async Task<Essai_Forage> GetEssaiByRefAsync(string refEssai)
        {
            return await _context.ListeEssaiForageDb
                .FirstOrDefaultAsync(e => e.RefEssai == refEssai);
        }

        public async Task AddEssaiAsync(Essai_Forage essai)
        {
            _context.ListeEssaiForageDb.Add(essai);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateEssaiAsync(Essai_Forage essai)
        {
            var existant = await _context.ListeEssaiForageDb
                .FirstOrDefaultAsync(e => e.RefEssai == essai.RefEssai);

            if (existant == null)
                throw new InvalidOperationException($"Essai {essai.RefEssai} introuvable.");

            // Copier les valeurs modifiées sur l'instance déjà suivie
            _context.Entry(existant).CurrentValues.SetValues(essai);

            await _context.SaveChangesAsync();
        }

        public async Task DeleteEssaiAsync(string refEssai)
        {
            var essai = await _context.ListeEssaiForageDb.FindAsync(refEssai);
            if (essai != null)
            {
                _context.ListeEssaiForageDb.Remove(essai);
                await _context.SaveChangesAsync();
            }
        }
    }
}
