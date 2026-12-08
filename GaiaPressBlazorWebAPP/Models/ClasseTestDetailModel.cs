namespace GaiaPressBlazorWebAPP.Models
{
    public class TestDetailModel
    {
        public string Reference { get; set; } = "";
        public string NomEssai { get; set; } = "";
        public DateTime DateEssai { get; set; } = DateTime.Today;
        public DateTime HeureEssai { get; set; } = DateTime.Now;
        public double DiffPression { get; set; }
        public double HauteurControleur { get; set; }
        public float P0 { get; set; }
        public double ProfondeurNappe { get; set; }
        public double ProfondeurSonde { get; set; }
        public double PoidsVolumique { get; set; }
        public double PoidsVolumiqueDejauge { get; set; }
        public double CoefficientPoisson { get; set; }
        public string Enregistreur { get; set; } = "";
        public string Operateur { get; set; } = "";
        public string ClassePrecision { get; set; } = "B";
        public double PrecisionLongueur { get; set; }
        public double PrecisionDiametre { get; set; }
        public double PrecisionPression { get; set; }
        public double PrecisionEpaisseur { get; set; }
        public double PrecisionVolume { get; set; }
        public double PrecisionPoidsVol { get; set; }
        public double PrecisionProfondeur { get; set; }
        public double PrecisionTemps { get; set; }
    }
}
