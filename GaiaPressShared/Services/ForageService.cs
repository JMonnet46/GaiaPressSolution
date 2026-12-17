using GaiaPressShared.Data;
using GaiaPressShared.Models;
using Microsoft.EntityFrameworkCore;
using GaiaPressShared.Interfaces;
using GaiaPressShared.Services; // <-- Ajout pour AuthService

namespace Services
{
    public class ForageService : IForageService
    {
        private readonly GaiaPress_Db_Context _context;
        private readonly AuthService _authService; // <-- Injection de AuthService
        public UnForage? CurrentForage { get; set; }

        public ForageService(
            GaiaPress_Db_Context context,
            AuthService authService) // <-- Injection de AuthService
        {
            _context = context;
            _authService = authService;
        }

        public async Task<List<UnForage>> GetForagesByChantierAsync(string refChantier)
        {
            var currentRefEntreprise = _authService.CurrentRefEntreprise; // <-- Récupération de RefEntreprise

            var forages = await _context.LesForagesDb
                .Where(f => f.RefChantier == refChantier && f.RefEntreprise == currentRefEntreprise) // <-- Filtrage par RefEntreprise
                .ToListAsync();

            return forages.Where(f => f != null).ToList()!;
        }

        public async Task<UnForage> GetForageByRefAsync(string refForage)
        {
            var currentRefEntreprise = _authService.CurrentRefEntreprise; // <-- Récupération de RefEntreprise

            var forage = await _context.LesForagesDb
                .FirstOrDefaultAsync(f => f.RefForage == refForage && f.RefEntreprise == currentRefEntreprise); // <-- Filtrage par RefEntreprise

            return forage ?? throw new KeyNotFoundException($"Forage avec RefForage '{refForage}' introuvable.");
        }

        // <-- Nouvelle méthode pour récupérer les forages par RefEntreprise
        public async Task<List<UnForage>> GetForagesByRefEntrepriseAsync(string refEntreprise)
        {
            var forages = await _context.LesForagesDb
                .Where(f => f.RefEntreprise == refEntreprise)
                .ToListAsync();

            return forages.Where(f => f != null).ToList()!;
        }
    }
}