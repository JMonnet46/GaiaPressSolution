// GaiaPressShared/Services/DataService.cs
using GaiaPressShared.Interfaces;
using GaiaPressShared.Models;
using Microsoft.EntityFrameworkCore;

namespace GaiaPressShared.Services;

public class DataService
{
    private readonly IGaiaPressDbContext _context;

    public DataService(IGaiaPressDbContext context)
    {
        _context = context;
    }

    // Récupère tous les chantiers
    public List<UnChantier> GetAllChantier()
    {
        return _context.LesChantiersDb.ToList();
    }

    // Sauvegarde tous les chantiers (ajout ou mise à jour)
    public bool SaveAllChantiers(List<UnChantier> chantiers)
    {
        try
        {
            foreach (var chantier in chantiers)
            {
                var existant = _context.LesChantiersDb.Find(chantier.RefChantier);
                if (existant == null)
                    _context.LesChantiersDb.Add(chantier);
                else
                    _context.Entry(chantier).State = EntityState.Modified;
            }
            _context.SaveChanges();
            return true;
        }
        catch
        {
            return false;
        }
    }
}