using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GaiaPressShared.Models
{
    /// <summary>
    /// Représente une mesure associée à un essai pressiométrique.
    /// </summary>
    public class MesureEssaiForage
    {
        public string RefEntreprise { get; set; }

        // Définition de la clé primaire de la table LesMesureEssaiForage
        [Key]
        public int Ind { get; set; }

        [Required]
        public string RefEssai { get; set; }

        [Required]
        public int IndiceMesure { get; set; }

        public float? Pression { get; set; }
        public float? Volume15 { get; set; }
        public float? Volume30 { get; set; }
        public float? Volume60 { get; set; }
        public float? ContrainteRadiale { get; set; }
        public float? ContrainteVerticale { get; set; }
        public float? Deformation { get; set; }
        public float? PNF { get; set; }
        public float? VNF { get; set; }
        public float? Qi { get; set; }
        public float? Pi { get; set; }
        public float? Qp { get; set; }
        public float? Pp { get; set; }

        // === NAVIGATION VERS L'ESSAI PARENT ===
        [ForeignKey("RefEssai")]
        public virtual Essai_Forage Essai_Forage { get; set; }

        /// <summary>
        /// Constructeur par défaut.
        /// </summary>
        public MesureEssaiForage()
        {
            // Initialisation par défaut
        }

        /// <summary>
        /// Constructeur avec paramètres.
        /// </summary>
        public MesureEssaiForage(string refEssai, int indiceMesure)
        {
            RefEssai = refEssai;
            IndiceMesure = indiceMesure;
        }
    }
}