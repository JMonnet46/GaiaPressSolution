using GaiaPressCoreV17.Data;
using GaiaPressCoreV17.Models;
using Microsoft.EntityFrameworkCore;
using GaiaPressBlazorWebAPP.Interfaces; // ✅ Utilise l'interface dans GaiaPressBlazorWebAPP

namespace Services
{ }
public class ForageService : IForageService
{
    private readonly GaiaPress_Db_Context _context;
    public UnForage? CurrentForage { get; set; }

    public ForageService(GaiaPress_Db_Context context)
    {
        _context = context;
    }

    public async Task<List<UnForage>> GetForagesByChantierAsync(string refChantier)
    {
        var forages = await _context.LesForagesDb
            .Where(f => f.RefChantier == refChantier)
            .ToListAsync();

        return forages.Where(f => f != null).ToList()!;
    }

    public async Task<UnForage> GetForageByRefAsync(string refForage)
    {
        var forage = await _context.LesForagesDb
            .FirstOrDefaultAsync(f => f.RefForage == refForage);

        return forage ?? throw new KeyNotFoundException($"Forage avec RefForage '{refForage}' introuvable.");
    }
}
