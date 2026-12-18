using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using GaiaPressShared.Models;
using GaiaPressShared.Data;
using GaiaPressShared.Interfaces;

using GaiaPressShared.Services; // Pour AuthService et DataService

namespace GaiaPressShared.Services
{
    /// <summary>
    /// Service de gestion en mémoire des chantiers.
    /// Cette classe remplace l'ancien contexte LesSols pour la gestion des chantiers.
    /// </summary>
    public class ChantierService : IChantierService
    {
        private readonly DataService _dataService;
        private readonly GaiaPress_Db_Context _dbContext;
        private readonly AuthService _authService; // Injection de AuthService

        public List<UnChantier> LesChantier { get; set; }
        public string FichierListeLesChantier { get; set; }
        public bool EventsSuspendus { get; set; }
        public bool IsSaved { get; set; }

        public event Action HasBeenModified;

        public ChantierService(
            DataService dataService,
            GaiaPress_Db_Context dbContext,
            AuthService authService) // Injection de AuthService
        {
            _dataService = dataService;
            _dbContext = dbContext;
            _authService = authService; // Initialisation
            LesChantier = new List<UnChantier>();
            FichierListeLesChantier = string.Empty;
            EventsSuspendus = false;
            IsSaved = true;
        }

        /// <summary>
        /// Ajoute un chantier à la liste en mémoire.
        /// </summary>
        public void AddChantier(UnChantier chantier)
        {
            if (chantier == null) return;

            LesChantier.Add(chantier);
            IHaveBeenModified();
        }

        /// <summary>
        /// Recherche un chantier par sa référence.
        /// </summary>
        public UnChantier GetChantierbyRef(string refChantier)
        {
            return _dbContext.LesChantiersDb.FirstOrDefault(c => c.RefChantier == refChantier);
        }

        /// <summary>
        /// Retourne tous les chantiers filtrés par RefEntreprise.
        /// </summary>
        public IEnumerable<UnChantier> GetAllChantiers()
        {
            var currentRefEntreprise = _authService.CurrentRefEntreprise;

            if (string.IsNullOrEmpty(currentRefEntreprise))
            {
                return new List<UnChantier>();
            }

            return _dataService.GetAllChantier()
                .Where(c => c.RefEntreprise == currentRefEntreprise)
                .ToList();
        }

        /// <summary>
        /// Retourne les chantiers filtrés par RefEntreprise.
        /// </summary>
        public IEnumerable<UnChantier> GetChantiersByRefEntreprise(string refEntreprise)
        {
            if (string.IsNullOrEmpty(refEntreprise))
            {
                return new List<UnChantier>();
            }

            return _dataService.GetAllChantier()
                .Where(c => c.RefEntreprise == refEntreprise)
                .ToList();
        }

        public UnChantier GetChantierById(int id)
        {
            return _dbContext.LesChantiersDb.FirstOrDefault(c => c.Id == id);
        }

        /// <summary>
        /// Génère une nouvelle référence de chantier unique.
        /// </summary>
        public string GiveMeANewRefChantier()
        {
            int k = 1;
            string nouvelleReference;

            do
            {
                nouvelleReference = "Chantier " + k.ToString();
                k++;
            } while (!IsRefChantierUnique(nouvelleReference));

            return nouvelleReference;
        }

        /// <summary>
        /// Vérifie qu'une référence n'est pas déjà utilisée.
        /// </summary>
        public bool IsRefChantierUnique(string refChantier)
        {
            return !LesChantier.Any(c => c != null && c.RefChantier == refChantier);
        }

        /// <summary>
        /// Met à jour le chantier correspondant à la référence fournie.
        /// </summary>
        public void UpdateChantier(UnChantier chantier)
        {
            if (chantier == null) return;

            var chantierExistant = GetChantierbyRef(chantier.RefChantier);
            if (chantierExistant == null)
            {
                LesChantier.Add(chantier);
            }
            else
            {
                int index = LesChantier.IndexOf(chantierExistant);
                LesChantier[index] = chantier;
            }

            IHaveBeenModified();
        }

        /// <summary>
        /// Supprime un chantier de la liste en mémoire.
        /// </summary>
        public void DeleteChantier(UnChantier chantier)
        {
            if (chantier == null) return;

            if (LesChantier.Remove(chantier))
            {
                IHaveBeenModified();
            }
        }

        public void DeleteChantier(int id)
        {
            var chantier = GetChantierById(id);
            if (chantier != null)
            {
                DeleteChantier(chantier);
            }
        }

        public void SaveChantier(UnChantier chantier)
        {
            chantier.RefEntreprise = _authService.CurrentRefEntreprise; // Assure que RefEntreprise est toujours à jour
            _dbContext.LesChantiersDb.Update(chantier);
            _dbContext.SaveChanges();
        }

        /// <summary>
        /// Recharge les chantiers depuis la base de données.
        /// </summary>
        public void ChargerDepuisBase()
        {
            if (_dataService == null) return;

            var chantier = _dataService.GetAllChantier();
            if (chantier == null)
            {
                LesChantier = new List<UnChantier>();
            }
            else
            {
                LesChantier = new List<UnChantier>(chantier);
            }

            IsSaved = true;
        }

        /// <summary>
        /// Enregistre les chantiers dans la base de données.
        /// </summary>
        public bool EnregistreLesChantier(UnChantier myChantier)
        {
            try
            {
                _dataService.SaveAllChantiers();
                return true;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Retourne le nom du fichier associé à la liste des chantiers.
        /// </summary>
        public string GetFichierName()
        {
            if (string.IsNullOrWhiteSpace(FichierListeLesChantier)) return string.Empty;
            return Path.GetFileName(FichierListeLesChantier);
        }

        /// <summary>
        /// Indique que les données ont été modifiées.
        /// </summary>
        public void IHaveBeenModified()
        {
            if (!EventsSuspendus)
            {
                IsSaved = false;
                HasBeenModified?.Invoke();
            }
        }

        /// <summary>
        /// Suspend la notification des modifications.
        /// </summary>
        public void SuspendreEvents()
        {
            EventsSuspendus = true;
        }

        /// <summary>
        /// Rétablit la notification des modifications.
        /// </summary>
        public void RetablirEvents()
        {
            EventsSuspendus = false;
        }
    }
}