using GaiaPressShared.Data;
using GaiaPressShared.Models;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;

namespace GaiaPressCoreV17.Services
{
    /// <summary>
    /// Service métier pour accéder aux données via Entity Framework Core
    /// </summary>
    public class Data_Service
    {
        private readonly GaiaPress_Db_Context _dbContext;

        // Déclaration des DataTables (optionnel, pour compatibilité legacy)
        public DataTable ObjetDataConstructionsSitesDb = new DataTable();
        public DataTable ObjetDataLesForages = new DataTable();
        public DataTable ObjetDataLesEssaiForage = new DataTable();
        public DataTable ObjetDataMesuresForage = new DataTable();
        public DataTable ObjetDataSols = new DataTable();
        public DataTable ObjetDataListeSonde = new DataTable();
        public DataTable ObjetDataLesEssaisResistanceDbPropre = new DataTable();
        public DataTable ObjetDataLesMesuresResistanceDbPropre = new DataTable();
        public DataTable ObjetDataLesEssaisExpansionPropre = new DataTable();
        public DataTable ObjetDataLesMesuresExpansionPropre = new DataTable();

        // ================================================================
        // Constructeur
        // ================================================================

        // Constructeur : injecter le DbContext
        public DataService(GaiaPress_Db_Context dbContext)
        {
            _dbContext = dbContext;
        }

        // ============================================================
        // MÉTHODES Chantier
        // ============================================================

        /// <summary>
        /// Récupère tous les Chantiers depuis la base de données.
        /// </summary>
        public List<UnChantier> GetAllChantier()
        {
            return _dbContext.LesChantiersDb.ToList();
        }

        /// <summary>
        /// Récupère un Chantier par sa référence.
        /// </summary>
        public UnChantier GetChantierByRef(string RefChantier)
        {
            return _dbContext.LesChantiersDb.FirstOrDefault(c => c.RefChantier == RefChantier);
        }

        /// <summary>
        /// Ajoute un nouveau Chantier.
        /// </summary>
        public void AddChantier(UnChantier Chantier)
        {
            if (Chantier == null) return;
            _dbContext.LesChantiersDb.Add(Chantier);
            _dbContext.SaveChanges();
        }

        /// <summary>
        /// Met à jour un Chantier existant.
        /// </summary>
        public void UpDateChantier(UnChantier Chantier)
        {
            if (Chantier == null) return;
            _dbContext.LesChantiersDb.Update(Chantier);
            _dbContext.SaveChanges();
        }

        /// <summary>
        /// Supprime un Chantier.
        /// </summary>
        public void DeleteChantier(string RefChantier)
        {
            var Chantier = GetChantierByRef(RefChantier);
            if (Chantier != null)
            {
                _dbContext.LesChantiersDb.Remove(Chantier);
                _dbContext.SaveChanges();
            }
        }

        /// <summary>
        /// Sauvegarde tous les Chantiers.
        /// </summary>
        public bool SaveAllChantiers()
        {
            try
            {
                _dbContext.SaveChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }

        // ============================================================
        // MÉTHODES FORAGE
        // ============================================================

        public List<UnForage> GetAllForage()
        {
            return _dbContext.LesForagesDb.ToList();
        }

        public List<UnForage> GetForagesByChantier(string ChantierId)
        {
            return _dbContext.LesForagesDb
                .Where(f => f.RefChantier == ChantierId)
                .ToList();
        }

        // ============================================================
        // MÉTHODES ESSAI FORAGE
        // ============================================================

        public Essai_Forage GetEssaiForage(string refEssai)
        {
            return _dbContext.ListeEssaiForageDb
                .FirstOrDefault(e => e.refEssai == refEssai);
        }

        public List<Essai_Forage> GetAllEssaiForage()
        {
            return _dbContext.ListeEssaiForageDb.ToList();
        }

        // ============================================================
        // MÉTHODES UTILITAIRES
        // ============================================================

        public string GenerateReferenceEssai(int typeEssai)
        {
            var random = new Random();
            return $"ESSAI-{typeEssai}-{random.Next(1000, 9999)}";
        }

        public bool ValidateModel(object model)
        {
            return true; // À adapter selon vos besoins
        }

        /// <summary>
        /// Charge les données depuis la base de données (pour initialisation)
        /// </summary>
        public void LoadDataFromDatabase(string ChantierId)
        {
            // Les données sont accessibles via _dbContext directement
            // Cette méthode peut rester vide si on utilise EF Core partout
        }

        //----------------------------------------------------------
        // Lecture des données sur la Base de données externe
        //----------------------------------------------------------
    }
}