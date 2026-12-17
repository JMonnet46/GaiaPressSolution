using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Data;
using GaiaPressShared.Services;

namespace GaiaPressShared.Models
{
    public class Sonde
    {
        public string RefEntreprise { get; set; }

        // Définition de la clé primaire de la table LesSonde
        [Key]
        public string RefSonde { get; set; }

        public string NomSonde { get; set; }

        public List<Essai_Resistance> Resistance { get; set; }
        public List<Essai_Expansion> Expansion { get; set; }

        public Essai_Expansion MaExpansion { get; set; }
        public Essai_Resistance MaResistance { get; set; }

        public string RefEssai { get; set; }
        public int ClassPrecis { get; set; }
        public float PrecisVolSonde { get; set; }
        public int TypeSonde { get; set; }
        public int TypeDeformee { get; set; }
        public int TypeContrainte { get; set; }
        public float Ls { get; set; }  // Longueur de la cellule de mesure
        public float Lg { get; set; }   // Longueur des cellules de garde
        public float Lt { get; set; }  // Longueur totale de la partie déformable de la sonde
        public float LongInjectePompage { get; set; }
        public float Vs { get; set; }    // Volume de la sonde
        public float Ds { get; set; }    // Diamètre intérieur du Tube de calibration
        public float EpMembraneGarde { get; set; }
        public float PrEpMembraneGarde { get; set; }
        public float EpMembraneMesure { get; set; }
        public float PrEpMembraneMesure { get; set; }
        public float EpTubeFendu { get; set; }
        public float PrEpTubeFendu { get; set; }
        public float EpInitMembrane { get; set; }
        public float PrEpInitMembrane { get; set; }
        public float PrLong { get; set; }
        public float PrDiam { get; set; }
        public float PrP { get; set; }
        public float PrV { get; set; }
        public float PrPV { get; set; }
        public float PrZ { get; set; }
        public float Prt { get; set; }
        public int Pm { get; set; }
        public float A { get; set; }
        public float B { get; set; }
        public float Vc { get; set; }
        public float PrecisA { get; set; }
        public float PrecisB { get; set; }
        public float PrecisVs { get; set; }
        public float PrecisVc { get; set; }

        public event Action HasBeenModified;
        public bool EventsSuspendus { get; set; }
        public ListeSonde MyListe { get; set; }
        public bool IsSaved { get; set; }

        public int ResistanceCount => Resistance?.Count ?? 0;
        public int ExpansionCount => Expansion?.Count ?? 0;

        private DatabaseReadService _readService;

        // === NAVIGATION VERS LES ESSAIS PARENTS ===
        // Aucune relation explicite ici, car gérée par les listes Resistance/Expansion

        // ============================================
        // CONSTRUCTEUR
        // ============================================

        public Sonde()
        {
            Resistance = new List<Essai_Resistance>();
            Expansion = new List<Essai_Expansion>();
            InitialiserParametresParDefaut();
            RefSonde = "refSonde";
            SetRefSonde(RefSonde);
        }

        /// <summary>
        /// Initialise les paramètres dimensionnels par défaut
        /// </summary>
        private void InitialiserParametresParDefaut()
        {
            RefSonde = "RefSonde";
            TypeSonde = TypeDeSonde.SoupleTypeE;
            TypeDeformee = TypeDeDeformee.BallonRugby;
            TypeContrainte = TypeDeContrainte.Moyenne;
            Lt = 450;      // Longueur totale
            Lg = 120;      // Longueur des cellules de garde
            Ls = 210;      // Longueur de la cellule de mesure
            LongInjectePompage = 700;
            Vs = 650;      // Volume de la sonde
            Ds = 60;       // Diamètre intérieur du Tube
            EpMembraneGarde = 5;
            EpMembraneMesure = 1;
            EpInitMembrane = 6;
            EpTubeFendu = 10;
            Pm = 50;

            IsSaved = true;
            EventsSuspendus = false;
        }

        /// <summary>
        /// Réinitialise la sonde aux valeurs par défaut
        /// </summary>
        public void ResetToDefaults()
        {
            InitialiserParametresParDefaut();
        }

        // ============================================
        // PROPRIÉTÉS ET MÉTHODES DE MODIFICATION
        // ============================================

        public void SetRefSonde(string refSond)
        {
            RefSonde = refSond;
            IHaveBeenModified();
        }

        public void SetTypeSonde(string typeSond)
        {
            TypeSonde = (int)Valeurs(typeSond);
            IHaveBeenModified();
        }

        public void SetTypeDeformee(string typeDeforme)
        {
            TypeDeformee = (int)Valeurs(typeDeforme);
            IHaveBeenModified();
        }

        public void SetTypeContrainte(string typeContraint)
        {
            TypeContrainte = (int)Valeurs(typeContraint);
            IHaveBeenModified();
        }

        public void SetLt(float longTotal)
        {
            Lt = longTotal;
            IHaveBeenModified();
        }

        public void SetLg(float longCelGard)
        {
            Lg = longCelGard;
            IHaveBeenModified();
        }

        public void SetLs(float longCelMesur)
        {
            Ls = longCelMesur;
            IHaveBeenModified();
        }

        public void SetLongInjectePompage(float longInjectePompag)
        {
            LongInjectePompage = longInjectePompag;
            IHaveBeenModified();
        }

        public void SetDs(float diamInitia)
        {
            Ds = diamInitia;
            IHaveBeenModified();
        }

        public void SetEpMembraneGarde(float epaisMenbrane)
        {
            EpMembraneGarde = epaisMenbrane;
            IHaveBeenModified();
        }

        public void SetEpMembraneMesure(float epMembraneMes)
        {
            EpMembraneMesure = epMembraneMes;
            IHaveBeenModified();
        }

        public void SetEpaisTubeFendu(float epaisTubeFend)
        {
            EpTubeFendu = epaisTubeFend;
            IHaveBeenModified();
        }

        public void SetVc(float volume)
        {
            Vc = volume;
            IHaveBeenModified();
        }

        public void SetVs(float volume)
        {
            Vs = volume;
            IHaveBeenModified();
        }

        public void SetPm(int p)
        {
            Pm = p;
            IHaveBeenModified();
        }

        public void SetPrecisVolSonde(float p)
        {
            PrecisVolSonde = p;
            IHaveBeenModified();
        }

        public void SetPrDiam(float pr)
        {
            PrDiam = pr;
            IHaveBeenModified();
        }

        public void SetPrEpMembraneGarde(float pr)
        {
            PrEpMembraneGarde = pr;
            IHaveBeenModified();
        }

        public void SetPrEpTubeFendu(float pr)
        {
            PrEpTubeFendu = pr;
            IHaveBeenModified();
        }

        public void SetPrEpMembraneMesure(float pr)
        {
            PrEpMembraneMesure = pr;
            IHaveBeenModified();
        }

        public void SetClassPrecis(int p)
        {
            ClassPrecis = p;
            IHaveBeenModified();
        }

        // ============================================
        // GESTION DES ESSAIS
        // ============================================

        public Essai_Resistance GetFirstResistanceEssai()
        {
            try
            {
                var dataTable = _readService.GetEssaisResistanceDbBySonde(RefSonde);
                if (dataTable.Rows.Count > 0)
                {
                    var firstRow = dataTable.Rows[0];
                    return new Essai_Resistance
                    {
                        RefEssai = firstRow["refEssai"].ToString(),
                        RefSonde = firstRow["refSonde"].ToString(),
                        nomEssai = firstRow["nomEssai"].ToString(),
                        dateEssai = Convert.ToDateTime(firstRow["dateEssai"]),
                        ClassPrecis = Convert.ToInt32(firstRow["ClassPrecis"]),
                        // Autres propriétés...
                    };
                }
                return null;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Erreur GetFirstResistanceEssai: {ex.Message}");
                return null;
            }
        }

        public Essai_Expansion GetFirstExpansionEssai()
        {
            try
            {
                var dataTable = _readService.GetEssaisExpansionBySonde(RefSonde);
                if (dataTable.Rows.Count > 0)
                {
                    var firstRow = dataTable.Rows[0];
                    return new Essai_Expansion
                    {
                        RefEssai = firstRow["refEssai"].ToString(),
                        RefSonde = firstRow["refSonde"].ToString(),
                        nomEssai = firstRow["nomEssai"].ToString(),
                        dateEssai = Convert.ToDateTime(firstRow["dateEssai"]),
                        ClassPrecis = Convert.ToInt32(firstRow["ClassPrecis"]),
                        // Autres propriétés...
                    };
                }
                return null;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Erreur GetFirstExpansionEssai: {ex.Message}");
                return null;
            }
        }

        public void SuspendreEvents()
        {
            EventsSuspendus = true;
        }

        public void RetablirEvents()
        {
            EventsSuspendus = false;
        }

        public void IHaveBeenModified()
        {
            if (!EventsSuspendus)
            {
                IsSaved = false;
                MyListe?.IHaveBeenModified();
                HasBeenModified?.Invoke();
            }
        }

        // ============================================
        // MÉTHODES DE CALCUL
        // ============================================

        public void CalculeVol()
        {
            float E = (TypeDeformee == TypeDeDeformee.BallonRugby) ? 0 : EpTubeFendu;
            Vs = (float)Math.Round(0.001 * Math.PI * Ls * Math.Pow(Ds / 2 - EpMembraneGarde - EpMembraneMesure - E, 2), 1);
        }

        public void CalculeVolNF()
        {
            float E = (TypeDeformee == TypeDeDeformee.BallonRugby) ? 0 : EpTubeFendu;
            if (MaExpansion != null)
            {
                Vc = MaExpansion.Vc;
                var Di = MaExpansion.Di;
                Vs = (float)Math.Round(0.001 * Math.PI * Ls * Math.Pow(Di / 2, 2), 1) - Vc;
                MaExpansion.Vs = Vs;
                MaExpansion.SetVs(Vs);
                MyListe.MaExpansion = MaExpansion;
                Vs = MaExpansion.Vs;
                PrecisVs = MaExpansion.PrecisVs;
            }
            else
            {
                MaExpansion = MyListe.MaExpansion;
                if (MaExpansion != null)
                {
                    Vc = MaExpansion.Vc;
                    var Di = MaExpansion.Di;
                    Vs = (float)Math.Round(0.001 * Math.PI * Ls * Math.Pow(Di / 2, 2), 1) - Vc;
                    MaExpansion.Vs = Vs;
                    MaExpansion.SetVs(Vs);
                    MyListe.MaExpansion = MaExpansion;
                    Vs = MaExpansion.Vs;
                    PrecisVs = MaExpansion.PrecisVs;
                }
                else
                {
                    Vc = MyListe.Vc;
                    Vs = MyListe.Vs;
                }
            }
        }

        // Méthodes utilitaires pour la conversion des valeurs
        private float Valeurs(object value)
        {
            if (value == null || value == DBNull.Value) return 0;
            return Convert.ToSingle(value);
        }
    }

    // Classes utilitaires pour les types
    public static class TypeDeSonde
    {
        public const int SoupleTypeE = 0;
        public const int SoupleTypeG = 1;
        public const int TubeFenduCourte = 2;
        public const int TubeFenduLongue = 3;
    }

    public static class TypeDeDeformee
    {
        public const int BallonRugby = 0;
        public const int TubeLanterne = 1;
    }

    public static class TypeDeContrainte
    {
        public const int Moyenne = 0;
        public const int Lame = 1;
    }

    public static class EssaiCalib
    {
        public const int Resistance = 0;
        public const int Expansion = 1;
    }
}