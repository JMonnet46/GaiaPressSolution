using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace GaiaPressShared.Models
{
    [Table("LesForagesDb", Schema = "dbo")]
    public class UnForage
    {
        [Key]
        public string RefForage { get; set; }
        public string RefEntreprise { get; set; }
        public string RefChantier { get; set; }

        // Propriété de navigation vers le chantier
        [ForeignKey("RefChantier")]
        public virtual UnChantier Chantier { get; set; }

        // Propriétés du forage
        public int NumeroForage { get; set; }
        public string NomForage { get; set; }
        public DateTime DateForage { get; set; }
        public string Materiel { get; set; }
        public string Outil { get; set; }
        public float AbscisseX { get; set; }
        public float OrdonneeY { get; set; }
        public float AltitudeZ { get; set; }
        public float CoteInit { get; set; }
        public float CoteFinale { get; set; }

        // Navigation property vers les essais (optimisée pour EF Core)
        [InverseProperty("Forage")]
        public virtual ICollection<Essai_Forage> Essais { get; set; } = new List<Essai_Forage>();

        // Propriétés NON mappées en base (uniquement en mémoire)
        [NotMapped]
        public bool EventsSuspendus { get; set; }

        [NotMapped]
        public bool IsSaved { get; set; }

        public event Action HasBeenModified;

        // Constructeur
        public UnForage()
        {
            Essais = new List<Essai_Forage>();
        }

        // Méthodes utilitaires
        public string GetRefForage() => RefForage;
        public int GetNumeroForage() => NumeroForage;
        public string GetNomForage() => NomForage;
        public void SetNomForage(string nouveauNom) => NomForage = nouveauNom;

        // Méthode pour créer un nouvel essai
        public Essai_Forage NouveauEssai()
        {
            var newEssai = new Essai_Forage
            {
                RefEssai = GiveMeANewRefEssai(),
                RefForage = this.RefForage,
                RefChantier = this.RefChantier,
                DateEssai = DateTime.Now.Date,
                NomEssai = GiveMeANewNomEssai()
            };

            Essais.Add(newEssai);
            return newEssai;
        }

        // Méthode pour mettre à jour un essai
        public void UpDateEssaiForage(Essai_Forage essai)
        {
            if (essai == null)
                throw new ArgumentNullException(nameof(essai), "L'essai ne peut pas être null");

            var essaiExistant = Essais.FirstOrDefault(e => e.RefEssai == essai.RefEssai);

            if (essaiExistant != null)
            {
                // Mise à jour des propriétés
                essaiExistant.RefForage = essai.RefForage;
                essaiExistant.RefChantier = essai.RefChantier;
                essaiExistant.DateEssai = essai.DateEssai;
                // ... mettre à jour toutes les autres propriétés nécessaires ...
            }
            else
            {
                // Ajouter un nouvel essai
                Essais.Add(essai);
            }
        }

        // Méthodes pour générer des références uniques
        public string GiveMeANewRefEssai() => $"{RefForage}_Essai{DateTime.Now.Ticks.ToString().Substring(0, 4)}";
        public string GiveMeANewNomEssai() => $"Essai_{DateTime.Now.Ticks.ToString().Substring(0, 4)}";

        // Méthode pour notifier les modifications
        public void IHaveBeenModified()
        {
            if (!EventsSuspendus)
            {
                HasBeenModified?.Invoke();
                IsSaved = false;
            }
        }
    }
}