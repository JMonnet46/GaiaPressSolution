namespace GaiaPressShared.Models
{
    public class PrecisionType
    {
        public readonly struct Valeurs
        {
            public readonly double PrP;   // Précision pression
            public readonly double PrV;   // Précision volume
            public readonly double PrZ;   // Précision profondeur
            public readonly double PrG;   // Précision poids volumique
            public readonly double PrL;   // Précision longueur
            public readonly double PrD;   // Précision diamètre
            public readonly double PrT;   // Précision temps

            public Valeurs(double prP, double prV, double prZ, double prG,
                          double prL, double prD, double prT)
            {
                PrP = prP;
                PrV = prV;
                PrZ = prZ;
                PrG = prG;
                PrL = prL;
                PrD = prD;
                PrT = prT;
            }
        }

        /// <summary>
        /// Retourne les valeurs de précision associées à une classe (A, B ou C).
        /// </summary>
        public static Valeurs GetValeurs(string classe)
        {
            return classe?.ToUpperInvariant() switch
            {
                "A" => new Valeurs(25, 2, 0.2, 0.1, 1, 0.1, 1),
                "B" => new Valeurs(15, 1, 0.2, 0.1, 1, 0.1, 0.5),
                _ => new Valeurs(10, 0.1, 0.2, 0.1, 1, 0.1, 0.5) // "C" et valeur inconnue
            };
        }
    }
}