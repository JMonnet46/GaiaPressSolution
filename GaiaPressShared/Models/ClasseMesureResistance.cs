using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GaiaPressShared.Models
{
    public class MesureResistance
    {
        public string RefEntreprise { get; set; }

        // Définition de la clé primaire de la table LesMesuresResistanceDb
        [Key]
        public int Ind { get; set; }

        [Required]
        public string RefEssai { get; set; }

        [Required]
        public int IndiceMesure { get; set; }

        public float Pression { get; set; }
        public float Volume { get; set; }

        // === NAVIGATION VERS L'ESSAI PARENT ===
        [ForeignKey("RefEssai")]
        public virtual Essai_Resistance EssaiResistance { get; set; }
    }
}