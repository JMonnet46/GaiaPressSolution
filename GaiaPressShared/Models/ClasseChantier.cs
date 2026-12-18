using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.CompilerServices;
using GaiaPressShared.Data;
using GaiaPressShared.Models;
using GaiaPressShared.Interfaces;

namespace GaiaPressShared.Models
{
    public class UnChantier : INotifyPropertyChanged
    {
        private string _refEntreprise;
        private string _refChantier;
        private string _nomChantier;
        private string _descriptifChantier;
        private DateTime _dateChantier;
        private string _refClient;
        private string _entreprise;
        private string _adresse;
        private string _telephone;
        private string _reference;
        private string _fichierChantier;
        private string _myFile;
        private string _myFileTitle;
        private string _dataSetName;
        private bool _eventsSupendus;
        private bool _isSaved;
        private string _filePath;
        private string _fileTitle;

        [Key]
        public string RefChantier
        {
            get => _refChantier;
            set
            {
                if (_refChantier != value)
                {
                    _refChantier = value;
                    OnPropertyChanged();
                }
            }
        }

        public string NomChantier
        {
            get => _nomChantier;
            set
            {
                if (_nomChantier != value)
                {
                    _nomChantier = value;
                    OnPropertyChanged();
                }
            }
        }

        public string DescriptifChantier
        {
            get => _descriptifChantier;
            set
            {
                if (_descriptifChantier != value)
                {
                    _descriptifChantier = value;
                    OnPropertyChanged();
                }
            }
        }

        public DateTime DateChantier
        {
            get => _dateChantier;
            set
            {
                if (_dateChantier != value)
                {
                    _dateChantier = value;
                    OnPropertyChanged();
                }
            }
        }

        public string RefClient
        {
            get => _refClient;
            set
            {
                if (_refClient != value)
                {
                    _refClient = value;
                    OnPropertyChanged();
                }
            }
        }

        public string Entreprise
        {
            get => _entreprise;
            set
            {
                if (_entreprise != value)
                {
                    _entreprise = value;
                    OnPropertyChanged();
                }
            }
        }

        public string Adresse
        {
            get => _adresse;
            set
            {
                if (_adresse != value)
                {
                    _adresse = value;
                    OnPropertyChanged();
                }
            }
        }

        public string Telephone
        {
            get => _telephone;
            set
            {
                if (_telephone != value)
                {
                    _telephone = value;
                    OnPropertyChanged();
                }
            }
        }

        public string Reference
        {
            get => _reference;
            set
            {
                if (_reference != value)
                {
                    _reference = value;
                    OnPropertyChanged();
                }
            }
        }

        public string RefEntreprise
        {
            get => _refEntreprise;
            set
            {
                if (_refEntreprise != value)
                {
                    _refEntreprise = value;
                    OnPropertyChanged();
                }
            }
        }

        public string FichierChantier
        {
            get => _fichierChantier;
            set
            {
                if (_fichierChantier != value)
                {
                    _fichierChantier = value;
                    OnPropertyChanged();
                }
            }
        }

        public string MyFile
        {
            get => _myFile;
            set
            {
                if (_myFile != value)
                {
                    _myFile = value;
                    OnPropertyChanged();
                }
            }
        }

        public string MyFileTitle
        {
            get => _myFileTitle;
            set
            {
                if (_myFileTitle != value)
                {
                    _myFileTitle = value;
                    OnPropertyChanged();
                }
            }
        }

        public string DataSetName
        {
            get => _dataSetName;
            set
            {
                if (_dataSetName != value)
                {
                    _dataSetName = value;
                    OnPropertyChanged();
                }
            }
        }

        public bool IsSaved
        {
            get => _isSaved;
            set
            {
                if (_isSaved != value)
                {
                    _isSaved = value;
                    OnPropertyChanged();
                }
            }
        }

        public string FilePath
        {
            get => _filePath;
            set
            {
                if (_filePath != value)
                {
                    _filePath = value;
                    OnPropertyChanged();
                }
            }
        }

        public string FileTitle
        {
            get => _fileTitle;
            set
            {
                if (_fileTitle != value)
                {
                    _fileTitle = value;
                    OnPropertyChanged();
                }
            }
        }

        public bool EventsSupendus
        {
            get => _eventsSupendus;
            set
            {
                if (_eventsSupendus != value)
                {
                    _eventsSupendus = value;
                    OnPropertyChanged();
                }
            }
        }

        // Collections
        public List<UnForage> ListForages { get; set; } = new List<UnForage>();
        public List<Essai_Forage> ListEssaiForages { get; set; } = new List<Essai_Forage>();
        public List<MesureEssaiForage> ListMesuresForage { get; set; } = new List<MesureEssaiForage>();
        public List<Sol> ListSols { get; set; } = new List<Sol>();
        public List<Sonde> ListSondes { get; set; } = new List<Sonde>();

        // Propriétés de gestion
        public object MyFenetreChantier { get; set; }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
            if (!EventsSupendus)
            {
                IHaveBeenModified();
            }
        }

        public event EventHandler? HasBeenModified;

        // ⬇️ Constructeur par défaut
        public UnChantier()
        {
            InitialiserNouveauChantier();
        }

        // ⬇️ Méthode pour initialiser un NOUVEAU chantier (réinitialisation complète)
        public void NouveauChantier()
        {
            InitialiserNouveauChantier();
        }

        private void InitialiserNouveauChantier()
        {
            ListForages = new List<UnForage>();
            ListEssaiForages = new List<Essai_Forage>();
            ListMesuresForage = new List<MesureEssaiForage>();
            ListSols = new List<Sol>();
            ListSondes = new List<Sonde>();

            FichierChantier = "à remplir";
            RefChantier = "à remplir";
            NomChantier = "Nouveau Chantier";
            DescriptifChantier = "à remplir";
            RefClient = "à remplir";
            Entreprise = "à remplir";
            Adresse = "à remplir";
            Telephone = "à remplir";
            Reference = "à remplir";
            MyFile = "";
            MyFileTitle = "à remplir";
            DataSetName = "à remplir";
            EventsSupendus = true;
            IsSaved = false;
        }

        // Méthodes de gestion des collections
        public void AddForage(UnForage forage)
        {
            ListForages.Add(forage);
            forage.RefChantier = RefChantier;
        }

        public void DeleteForage(string refForage)
        {
            var forageADelete = GetForageParRef(refForage);
            if (forageADelete != null)
            {
                ListForages.Remove(forageADelete);
            }
        }

        public UnForage GetForageParRef(string refForage)
        {
            return ListForages.FirstOrDefault(f => f.RefForage == refForage);
        }

        public void MettreAJourForage(UnForage forageModifie, IGaiaPressDbContext context)
        {
            var forage = context.LesForagesDb.Find(forageModifie.RefForage);
            if (forage != null)
            {
                // Mise à jour des propriétés
                forage.RefChantier = forageModifie.RefChantier;
                forage.numeroForage = forageModifie.numeroForage;
                forage.NomForage = forageModifie.NomForage;
                forage.dateForage = forageModifie.dateForage;
                forage.materiel = forageModifie.materiel;
                forage.outil = forageModifie.outil;
                forage.abscisseX = forageModifie.abscisseX;
                forage.ordonneeY = forageModifie.ordonneeY;
                forage.altitudeZ = forageModifie.altitudeZ;
                forage.coteInit = forageModifie.coteInit;
                forage.coteFinale = forageModifie.coteFinale;
                forage.EventsSuspendus = forageModifie.EventsSuspendus;

                context.SaveChanges();
                forage.IsSaved = true;
            }
            else
            {
                throw new Exception($"Forage avec RefForage={forageModifie.RefForage} introuvable en base de données.");
            }
        }

        // ... [Les autres méthodes (AddEssaiForage, MettreAJourEssaiForage, etc.) restent inchangées, voir version précédente]

        public void IHaveBeenModified()
        {
            if (!EventsSupendus)
            {
                OnPropertyChanged(nameof(IsSaved));
                HasBeenModified?.Invoke(this, EventArgs.Empty);
            }
        }

        public void SuspendreEvents() => EventsSupendus = true;
        public void RetablirEvents() => EventsSupendus = false;

        public bool NouveauFichier(string fichierChantier)
        {
            string racine = AppDomain.CurrentDomain.BaseDirectory;
            racine = System.IO.Path.GetFullPath(System.IO.Path.Combine(racine, @"..\..\..\.."));
            fichierChantier = System.IO.Path.Combine(racine, @"Chantier", $"{fichierChantier}.mdb");
            string nomFichierInitial = System.IO.Path.Combine(racine, @"Ressources\Chantier.mdb");

            try
            {
                System.IO.File.Copy(nomFichierInitial, fichierChantier, true);
                return true;
            }
            catch
            {
                return false;
            }
        }

        // Méthodes utilitaires
        public string GetRefChantier() => RefChantier;
        public string GetNomChantier() => NomChantier;
        public string GetDescriptifChantier() => DescriptifChantier;
        public string GetRefClient() => RefClient;
        public string GetEntreprise() => Entreprise;
        public string GetAdresse() => Adresse;
        public string GetTelephone() => Telephone;
        public int GetForagesCount() => ListForages.Count;

        public void SetRefChantier(string @ref) => RefChantier = @ref;
        public void SetNomChantier(string nom) => NomChantier = nom;
        public void SetDescriptifChantier(string descriptif) => DescriptifChantier = descriptif;
        public void SetRefClient(string @ref) => RefClient = @ref;
        public void SetEntreprise(string entrep) => Entreprise = entrep;

        public void SetAdresse(string adr)
        {
            Adresse = adr;
            if (!EventsSupendus)
            {
                IHaveBeenModified();
            }
        }

        public void SetTelephone(string tel)
        {
            Telephone = tel;
            if (!EventsSupendus)
            {
                IHaveBeenModified();
            }
        }

        public void CloseChantier()
        {
            for (int i = 0; i < ListForages.Count; i++)
            {
                ListForages[i] = null;
            }
        }

        public void SupForage(int ind)
        {
            if (ind >= 0 && ind < ListForages.Count)
            {
                ListForages[ind] = null;
                for (int j = ind; j < ListForages.Count - 1; j++)
                {
                    ListForages[j] = ListForages[j + 1];
                }

                if (ListForages.Count > 1)
                {
                    ListForages.RemoveAt(ListForages.Count - 1);
                }
                else
                {
                    ListForages.Clear();
                }

                IHaveBeenModified();
            }
        }

        public int GetIndexNomForage(string nom)
        {
            if (string.IsNullOrEmpty(nom)) return 0;
            for (int i = 0; i < ListForages.Count; i++)
            {
                if (ListForages[i]?.NomForage == nom)
                {
                    return i;
                }
            }
            return 0;
        }

        public int GetIndexRefForage(string @ref)
        {
            if (string.IsNullOrEmpty(@ref)) return 0;
            for (int i = 0; i < ListForages.Count; i++)
            {
                if (ListForages[i]?.GetRefForage() == @ref)
                {
                    return i;
                }
            }
            return 0;
        }
    }
}