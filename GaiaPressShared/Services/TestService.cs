// TestService.cs
using GaiaPressShared.Data;
using GaiaPressShared.Models;
using Microsoft.EntityFrameworkCore;

namespace GaiaPressShared.Interfaces
{
    public class TestService : ITestService
    {
        private readonly GaiaPressDbContext _context;

        public TestService(GaiaPressDbContext context)
        {
            _context = context;
        }

        public async Task<List<EssaiForage>> GetEssaisByForageRefAsync(string refForage)
        {
            return await _context.ListeEssaiForageDb
                .Where(e => e.RefForage == refForage)
                .ToListAsync();
        }

        public async Task<EssaiForage> GetEssaiByRefAsync(string refEssai)
        {
            return await _context.ListeEssaiForageDb
                .FirstOrDefaultAsync(e => e.RefEssai == refEssai);
        }

        public async Task AddEssaiAsync(EssaiForage essai)
        {
            _context.ListeEssaiForageDb.Add(essai);
            await _context.SaveChangesAsync();
        }

        public async Task UpDateEssaiAsync(EssaiForage essai)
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
