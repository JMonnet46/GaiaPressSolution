using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GaiaPressShared.Models
{
    public class Sol
    {
        public string RefEntreprise { get; set; }
        public string RefChantier { get; set; }

        // Définition de la clé primaire de la table Sols
        [Key]
        public string RefSol { get; set; }

        public string nomSol { get; set; }
        public string zoneGeo { get; set; }
        public string famille { get; set; }
        public string ClasseDuSol { get; set; }
        public int SousClasse { get; set; }
        public string ClasseInférieure { get; set; }
        public int SousClasseInférieure { get; set; }
        public string nomSolNormalise { get; set; }
        public float Dmax { get; set; }
        public float Tamisat50mm { get; set; }
        public float Tamisat2mm { get; set; }
        public float tamisat80microns { get; set; }
        public float VBS { get; set; }
        public float Ip { get; set; }
        public float Es { get; set; }
        public float Phimu { get; set; }
    }
}