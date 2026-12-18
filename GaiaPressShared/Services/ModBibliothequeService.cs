using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Reflection;
using GaiaPressShared.Models;

namespace GaiaPressShared.Services
{
    /// <summary>
    /// Service centralisant les structures, variables et fonctions communes
    /// issues de ModBibliotheque.vb (GaiaPressCoreV17).
    /// </summary>
    public static class MobBibliothequeService
    {
        // ******************************************************************************
        // Structures de données
        // *****************************************************************************

        public struct Sols
        {
            public float Dmax;
            public float Tamisat50mm;
            public float Tamisat2mm;
            public float Tamisat80m;
            public float VBS;
            public float Ip;
            public float Es;
            public string ClasseSol;
            public float SousClasse;
            public string ClasseInf;
            public float SousClasseInf;
            public float Phimu;
        }

        public struct ClasseDuSol
        {
            public string Classe1;
            public int SousClasse1;
            public string Classe2;
            public int SousClasse2;
            public string NomClasse;
            public float Phimu;
            public bool Erreur;
        }

        public struct SousClasseDuSol
        {
            public string classe;
            public int SousClasse;
            public string NomClasse;
            public float Phimu;
            public bool Erreur;
        }

        public struct Inertie
        {
            public float PresInertie;
            public bool Erreur;
        }

        public struct PerteCharge
        {
            public float dH;
            public bool Erreur;
        }

        public struct Courbe
        {
            public float Pres;
            public float Def;
            public float Pf;
            public float Plim;
            public float Pmax;
            public float UaMax;
            public float Erreur;
        }

        public struct Solution
        {
            public float X1;
            public float X2;
            public bool Erreur;
        }

        public struct Solution3D
        {
            public float x;
            public float X1;
            public float X2;
            public bool Erreur;
        }

        public struct Polynome
        {
            public float A0;
            public float A1;
            public float A2;
            public float A3;
            public float A4;
            public float A5;
            public bool Erreur;
        }

        public struct Diagonalisation
        {
            public double[,] A;
            public double[] B;
            public int N;
        }

        public enum NoeudType
        {
            NoeudChantier = 0,
            NoeudForage = 1,
            NoeudEssai = 2
        }

        public struct Cisaillement
        {
            public float Phi;
            public float Coh;
            public float Plim;
            public float Pf;
            public bool Erreur;
        }

        public struct Statistique
        {
            public float Moyenne;
            public float Variance;
            public bool Erreur;
        }

        public struct Regression
        {
            public float A;
            public float B;
            public float SigA;
            public float SigB;
            public float SigR;
            public bool Erreur;
        }

        public struct Minimum
        {
            public float Valeur;
            public int Indice;
        }

        public struct ValeurPression
        {
            public float Valeur;
            public float Precis;
        }

        public struct Optimise
        {
            public float Eelast;
            public float Phi;
            public float Coh;
            public float U0;
            public float Plim;
            public bool Erreur;
        }

        public enum TypeDeSonde
        {
            SoupleTypeE = 0,
            SoupleTypeG = 1,
            TubeFenduCourte = 2,
            TubeFenduLongue = 3,
            Autre = 4
        }

        public struct CoefResistance
        {
            public float A0;
            public float A1;
            public float A2;
            public float A3;
        }

        public enum EssaiCalib
        {
            Expansion = 0,
            Resistance = 1
        }

        public enum TypeDeDeformee
        {
            BallonRugby = 0,
            Lanterne = 1
        }

        public enum TypeDeContrainte
        {
            Moyenne = 0,
            Lame = 1
        }

        public enum TypeDePrecision
        {
            A = 0,
            B = 1,
            C = 2
        }

        public struct PrecisionElast
        {
            public float PMax;
            public float PMin;
            public float VMax;
            public float VMin;
            public float DEm_P;
            public float DEm_V;
            public float DEm_Vs;
            public float VL;
            public float PrVL;
        }

        // ******************************************************************************
        // Variables globales (équivalent aux variables publiques du Module VB)
        // ******************************************************************************

        public static bool isLoading = false;

        public const float Pi = 3.14159265358979f;
        public const float GammaW = 9.81f;
        public static string sFile = "";
        public static int Lang = 0; // 1 = Français; 0 = Anglais

        // Variables d'aide
        public static string helpfile = "";
        public static string helpcontent = "";
        public static string helpindex = "";

        // DataView
        public static DataView DaVi = null;

        // Variables de Chantier
        public static DataSet MonChantier = new DataSet();
        public static UnChantier MyChantier = new UnChantier();
        public static List<UnChantier> MyListeChantierSession = new List<UnChantier>();
        public static DataSet MesSondes = new DataSet();
        public static DataTable ObjetDataConstructionsSitesDb = new DataTable();
        public static DataTable ObjetDataLesForages = new DataTable();
        public static DataTable ObjetDataEssai = new DataTable();
        public static DataTable ObjetDataMesures = new DataTable();
        public static bool AncienChantier = false;

        // Variables de Sol
        public static Sols MySol;
        public static DataTable ObjetDataListeSol = new DataTable();
        public static List<Sol> MyListeSolSession = new List<Sol>();
        public static DataSet MaListeSol = new DataSet();
        public static bool IsInitializingSols = false;

        // Variables de Forage
        public static UnForage MyForage = new UnForage();
        public static List<UnForage> MyListeForageSession = new List<UnForage>();

        // Variables de Sonde
        public static Sonde MySonde = new Sonde();
        public static SondeListe MyListeSonde = new SondeListe();
        public static List<Sonde> MyListeSondeSession = new List<Sonde>();
        public static DataSet MaListeSonde = new DataSet();
        public static DataTable ObjetDataListeSonde = new DataTable();
        public static DataTable ObjetDataLesEssaisResistanceDbPropre = new DataTable();
        public static DataTable ObjetDataLesMesuresResistanceDbPropre = new DataTable();
        public static DataTable ObjetDataLesEssaisExpansionPropre = new DataTable();
        public static DataTable ObjetDataLesMesuresExpansionPropre = new DataTable();
        public static int MyListeSondeCount = 0;
        public static bool AncienneSonde = false;

        // Variables d'Essai — **Celles-ci résolvent ton erreur CS0103**
        public static List<Essai_Forage> MyListeEssaiForageSession = new List<Essai_Forage>();
        public static List<Essai_Expansion> MyListeEssaiExpansionSession = new List<Essai_Expansion>();
        public static List<Essai_Resistance> MyListeEssaiResistanceSession = new List<Essai_Resistance>();
        public static List<Essai_Forage> MyListeMesureEssaiForageSession = new List<Essai_Forage>();
        public static List<Essai_Expansion> MyListeMesureEssaiExpansionSession = new List<Essai_Expansion>();
        public static List<Essai_Resistance> MyListeMesureEssaiResistanceSession = new List<Essai_Resistance>();
        public static Essai_Forage MyEssaiForage = new Essai_Forage();
        public static Essai_Forage MyTest = new Essai_Forage();
        public static Essai_Forage MonEssai = new Essai_Forage();
        public static Essai_Resistance MyResistance = new Essai_Resistance();
        public static Essai_Expansion MyExpansion = new Essai_Expansion();
        public static string MyRefEssai = "";
        public static string refEssaiResistancePropre = "";
        public static string refEssaiExpansionPropre = "";
        public static int MyEssaiForageExpansionCount = 0;
        public static int MyEssaiForageResistanceCount = 0;
        public static int TypeRefEssai = 0;

        // Variables de Resistance
        public static float A0, A1, A2, A3, Pel, Pe;

        // Variables d'Expansion
        public static float Di, A;
        public static bool Dilatap, CompMemb;

        // Variables de Sonde
        public static float Ls, Ds, Lg, Lt, Vs;

        // Variable d'eau
        public static float PoidsVol;

        // Variables de Précision
        public static float PrLong, PrDiam, PrPV, PrProf, PrTemps, PrVs, PrVc, PrRegres, PrecisVs, PrRegresPl, PrA, PrB, PrP, PrV, PrEps, PrEMenard, PrEPressio, PrEelast, PrEelastNF;
        public static float PrPlMenard, PrPl, PrVariance;
        public static TypeDePrecision ClassePrecision;

        // Variables de Fichier et Base de Données
        public static string FichierSondes = "";
        public static string FichierSols = "";
        public static string FichierChantier = "";
        public static bool ChargeChantier = false, Chargeforage = false, ChargeEssai = false, ChargeMesure = false, ChargeListeSonde = false, ChargeListeSol = false;
        public static string[] Onglet = Array.Empty<string>();
        public static int iTable = 0, Tab = 0, NbTab = 0;
        public static bool NouveauChantier = false, NouveauForage = false, NouvelEssai = false, NouvelleMesure = false;
        public static string GaiaPressDbConnection = "Server=localhost\\SQLEXPRESS;Database=GaiaPress;Trusted_Connection=True;TrustServerCertificate=True";

        // Constantes pour l'aide HTML
        public const int HH_DISPLAY_TOPIC = 0x0;
        public const int HH_HELP_CONTEXT = 0xF;

        // ******************************************************************************
        // Fonctions et méthodes
        // ******************************************************************************

        /// <summary>
        /// Teste la connexion à la base de données GaiaPress.
        /// </summary>
        public static void TestConnexion()
        {
            try
            {
                using (var connection = new SqlConnection(GaiaPressDbConnection))
                {
                    connection.Open();
                    Console.WriteLine("Connexion réussie à la base de données !");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erreur de connexion : " + ex.Message);
            }
        }

        /// <summary>
        /// Lance l'aide HTML avec le fichier et le sujet spécifiés.
        /// </summary>
        public static bool LaunchHTMLHelp(string HelpFile, long WindowHandle = 0, long Topic = 0)
        {
            // ⚠️ Cette fonction utilise HtmlHelpA (Hhctrl.ocx), obsolète sous .NET Core.
            // À remplacer par un système d'aide moderne si nécessaire.
            return false;
        }

        /// <summary>
        /// Retourne le chemin vers le fichier Sondes0.mdb.
        /// </summary>
        public static string GetFichierSondes()
        {
            if (!string.IsNullOrEmpty(FichierSondes))
                return FichierSondes;

            string directory = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);

            int i = directory.LastIndexOf("\\Projet GaiaPressRef", StringComparison.Ordinal);
            if (i == -1) i = directory.LastIndexOf("\\GaiaPressRef", StringComparison.Ordinal);
            if (i == -1) return FichierSondes;

            directory = directory.Substring(0, i + "\\GaiaPressRef".Length);
            FichierSondes = Path.Combine(directory, "Sondes", "Sondes0.mdb");
            return FichierSondes;
        }

        /// <summary>
        /// Retourne une chaîne vide si la valeur est DBNull ou null.
        /// </summary>
        public static string GetSafeString(object value)
        {
            return value == DBNull.Value || value == null ? string.Empty : value.ToString();
        }

        /// <summary>
        /// Retourne la valeur maximale de 0.001 à 1000.
        /// </summary>
        public static float Maximum10(float Nombre)
        {
            float max = 0.001f;
            for (int i = 0; i <= 1000; i++)
            {
                if (Nombre < max) break;
                max *= 10;
            }
            return max;
        }

        /// <summary>
        /// Retourne l'indice et la valeur minimale d'un tableau de float.
        /// </summary>
        public static Minimum MinimumTableau(float[] X, int N)
        {
            int ind = 0;
            float min = X[0];
            for (int i = 1; i < N; i++)
            {
                if (X[i] < min)
                {
                    min = X[i];
                    ind = i;
                }
            }
            return new Minimum { Indice = ind, Valeur = min };
        }

        /// <summary>
        /// Retourne le chemin vers le fichier Sols0.mdb.
        /// </summary>
        public static string GetFichierSols()
        {
            if (!string.IsNullOrEmpty(FichierSols))
                return FichierSols;

            string directory = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);

            int i = directory.LastIndexOf("\\Projet GaiaPressRef", StringComparison.Ordinal);
            if (i == -1) i = directory.LastIndexOf("\\GaiaPressRef", StringComparison.Ordinal);
            if (i == -1) return FichierSols;

            directory = directory.Substring(0, i + "\\GaiaPressRef".Length);

            // Gestion des anciennes versions (ex: GaiaPressV16)
            i = directory.LastIndexOf("\\GaiaPressV16", StringComparison.Ordinal);
            if (i == -1) i = directory.LastIndexOf("\\GaiaPressV15", StringComparison.Ordinal);
            if (i != -1)
            {
                directory = directory.Substring(0, i);
            }

            directory = directory.Substring(directory.LastIndexOf('\\') + 1);
            FichierSols = Path.Combine(directory, "Sols", "Sols0.mdb");
            return FichierSols;
        }

        /// <summary>
        /// Convertit une chaîne en DateTime.
        /// </summary>
        public static DateTime StringToDate(string Chaine)
        {
            try
            {
                if (string.IsNullOrEmpty(Chaine))
                    return DateTime.Today;

                if (Chaine.Contains("."))
                {
                    // Gestion spécifique si nécessaire
                    return DateTime.Parse(Chaine.Replace(".", "/"));
                }

                return DateTime.Parse(Chaine);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erreur de conversion : " + ex.Message);
                return DateTime.Today;
            }
        }

        /// <summary>
        /// Vérifie si une chaîne ne contient que des chiffres.
        /// </summary>
        public static bool OnlyNumbers(string Chaine)
        {
            return Len(Chaine) == Len(Valeurs(Chaine).ToString());
        }

        /// <summary>
        /// Incrémente une valeur entière.
        /// </summary>
        public static int Inc(int Valeur)
        {
            return Valeur + 1;
        }

        /// <summary>
        /// Convertit une chaîne en float (gestion de la virgule).
        /// </summary>
        public static float Valeurs(string Chaine)
        {
            if (Chaine == ",") return 0f;
            if (!Chaine.Contains(",")) return (float)double.Parse(Chaine);
            return (float)double.Parse(Chaine.Replace(",", "."));
        }

        /// <summary>
        /// Formate un nombre à un nombre de décimales donné.
        /// </summary>
        public static float FormatNombre(float Nombre, int decimale)
        {
            Nombre = (float)Math.Round(Nombre * Math.Pow(10, decimale));
            return Nombre / (float)Math.Pow(10, decimale);
        }

        /// <summary>
        /// Calcule le logarithme décimal.
        /// </summary>
        public static float Log10(float x)
        {
            return (float)(Math.Log(x) / Math.Log(10));
        }

        /// <summary>
        /// Retourne le nom de fichier sans extension.
        /// </summary>
        public static string myfilenameWithoutExtension(string path)
        {
            int pos = path.LastIndexOf('\\');
            if (pos <= 0) return "";
            string filename = path.Substring(pos + 1);
            int dotPos = filename.LastIndexOf('.');
            return dotPos > 0 ? filename.Substring(0, dotPos) : filename;
        }

        /// <summary>
        /// Retourne le nom de fichier avec extension.
        /// </summary>
        public static string myfilenameWithExtension(string path)
        {
            int pos = path.LastIndexOf('\\');
            return pos > 0 ? path.Substring(pos + 1) : "";
        }

        /// <summary>
        /// Retourne le répertoire parent d'un chemin de fichier.
        /// </summary>
        public static string GetDirectoryFromPathFilename(string path)
        {
            int pos = path.LastIndexOf('\\');
            return pos > 0 ? path.Substring(0, pos) : "";
        }

        /// <summary>
        /// Nettoie une chaîne pour conversion en float (remplace "." par "", puis "," par ".").
        /// </summary>
        public static float Nettoyage(string str)
        {
            str = str.Replace(".", "").Replace(",", ".");
            if (str.EndsWith("-"))
                return float.Parse("-" + str.Substring(0, str.Length - 1));
            return float.Parse(str);
        }

        /// <summary>
        /// Calcule la viscosité de l'eau en fonction de la température (en °C).
        /// </summary>
        public static float Viscosite(float Theta)
        {
            return (float)(0.00179 / (1 + 0.03368 * Theta + 0.00022 * Math.Pow(Theta, 2)));
        }

        /// <summary>
        /// Calcule la densité de l'eau en fonction de la température (en g/cm³).
        /// </summary>
        public static float RhoW(float Theta)
        {
            return (float)((2 * Math.Pow(10, -5) * Math.Pow(Theta, 3) - 0.0058 * Math.Pow(Theta, 2) + 0.0237 * Theta + 1000) / 1000);
        }

        // ******************************************************************************
        // Helpers utilitaires
        // ******************************************************************************

        private static int Len(string s) => s?.Length ?? 0;
    }
}