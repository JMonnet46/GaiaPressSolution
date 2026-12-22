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

        [Key]
        public string RefSonde { get; set; }

        public string NomSonde { get; set; }

        public List<EssaiResistance> Resistance { get; set; }
        public List<EssaiExpansion> Expansion { get; set; }

        public EssaiExpansion MaExpansion { get; set; }
        public EssaiResistance MaResistance { get; set; }

        // AJOUT : propriété utilisée par ClasseEssaiResistance.cs (lignes 273-297, 396-397)
        public EssaiResistance MyResistance { get; set; }

        public string RefEssai { get; set; }
        public int ClassPrecis { get; set; }
        public float PrecisVolSonde { get; set; }
        public int TypeSonde { get; set; }
        public int TypeDeformee { get; set; }
        public int TypeContrainte { get; set; }
        public float Ls { get; set; }
        public float Lg { get; set; }
        public float Lt { get; set; }
        public float LongInjectePompage { get; set; }
        public float Vs { get; set; }
        public float Ds { get; set; }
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
        public float Pm { get; set; }
        public float A { get; set; }
        public float B { get; set; }
        public float Vc { get; set; }
        public float PrecisA { get; set; }
        public float PrecisB { get; set; }
        public float PrecisVs { get; set; }
        public float PrecisVc { get; set; }

        public event Action HasBeenModified;
        public bool EventsSuspendus { get; set; }
        public SondeListe MyListe { get; set; }
        public bool IsSaved { get; set; }

        public int ResistanceCount => Resistance?.Count ?? 0;
        public int ExpansionCount => Expansion?.Count ?? 0;

        // Champ utilisé par GetFirstResistanceEssai / GetFirstExpansionEssai
        private readonly DatabaseReadService _readService;

        public Sonde()
        {
            Resistance = new List<EssaiResistance>();
            Expansion = new List<EssaiExpansion>();
            InitialiserParametresParDefaut();
            RefSonde = "refSonde";
            SetRefSonde(RefSonde);
        }

        // Constructeur avec injection du service de lecture
        public Sonde(DatabaseReadService readService) : this()
        {
            _readService = readService;
        }

        private void InitialiserParametresParDefaut()
        {
            RefSonde = "RefSonde";
            TypeSonde = TypeDeSonde.SoupleTypeE;
            TypeDeformee = TypeDeDeformee.BallonRugby;
            TypeContrainte = TypeDeContrainte.Moyenne;
            Lt = 450;
            Lg = 120;
            Ls = 210;
            LongInjectePompage = 700;
            Vs = 650;
            Ds = 60;
            EpMembraneGarde = 5;
            EpMembraneMesure = 1;
            EpInitMembrane = 6;
            EpTubeFendu = 10;
            Pm = 50;

            IsSaved = true;
            EventsSuspendus = false;
        }

        public void ResetToDefaults()
        {
            InitialiserParametresParDefaut();
        }

        // AJOUT : méthode appelée par ClasseListeSonde.cs ligne 167
        public void SetMyListe(SondeListe liste)
        {
            MyListe = liste;
            IHaveBeenModified();
        }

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

        public void SetLt(float longTotal) { Lt = longTotal; IHaveBeenModified(); }
        public void SetLg(float longCelGard) { Lg = longCelGard; IHaveBeenModified(); }
        public void SetLs(float longCelMesur) { Ls = longCelMesur; IHaveBeenModified(); }
        public void SetLongInjectePompage(float v) { LongInjectePompage = v; IHaveBeenModified(); }
        public void SetDs(float diamInitia) { Ds = diamInitia; IHaveBeenModified(); }
        public void SetEpMembraneGarde(float v) { EpMembraneGarde = v; IHaveBeenModified(); }
        public void SetEpMembraneMesure(float v) { EpMembraneMesure = v; IHaveBeenModified(); }
        public void SetEpaisTubeFendu(float v) { EpTubeFendu = v; IHaveBeenModified(); }
        public void SetVc(float volume) { Vc = volume; IHaveBeenModified(); }
        public void SetVs(float volume) { Vs = volume; IHaveBeenModified(); }
        public void SetPm(int p) { Pm = p; IHaveBeenModified(); }
        public void SetPrecisVolSonde(float p) { PrecisVolSonde = p; IHaveBeenModified(); }
        public void SetPrDiam(float pr) { PrDiam = pr; IHaveBeenModified(); }
        public void SetPrEpMembraneGarde(float pr) { PrEpMembraneGarde = pr; IHaveBeenModified(); }
        public void SetPrEpTubeFendu(float pr) { PrEpTubeFendu = pr; IHaveBeenModified(); }
        public void SetPrEpMembraneMesure(float pr) { PrEpMembraneMesure = pr; IHaveBeenModified(); }
        public void SetClassPrecis(int p) { ClassPrecis = p; IHaveBeenModified(); }

        public EssaiResistance GetFirstResistanceEssai()
        {
            try
            {
                var dataTable = _readService.GetEssaisResistanceDbBySonde(RefSonde);
                if (dataTable.Rows.Count > 0)
                {
                    var firstRow = dataTable.Rows[0];
                    return new EssaiResistance
                    {
                        RefEssai = firstRow["refEssai"].ToString(),
                        RefSonde = firstRow["refSonde"].ToString(),
                        NomEssai = firstRow["NomEssai"].ToString(),
                        DateEssai = Convert.ToDateTime(firstRow["DateEssai"]),
                        ClassPrecis = Convert.ToInt32(firstRow["ClassPrecis"]),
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

        public EssaiResistance? GetFirstResistanceEssai(string refEssai)
        {
            try
            {
                var row = _readService.GetEssaiResistanceByRef(refEssai);
                if (row != null)
                {
                    return new EssaiResistance
                    {
                        RefEssai = row["refEssai"].ToString(),
                        RefSonde = row["refSonde"].ToString(),
                        NomEssai = row["NomEssai"].ToString(),
                        DateEssai = Convert.ToDateTime(row["DateEssai"]),
                        ClassPrecis = Convert.ToInt32(row["ClassPrecis"]),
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

        public EssaiExpansion GetFirstExpansionEssai()
        {
            try
            {
                var dataTable = _readService.GetEssaisExpansionBySonde(RefSonde);
                if (dataTable.Rows.Count > 0)
                {
                    var firstRow = dataTable.Rows[0];
                    return new EssaiExpansion
                    {
                        RefEssai = firstRow["refEssai"].ToString(),
                        RefSonde = firstRow["refSonde"].ToString(),
                        NomEssai = firstRow["NomEssai"].ToString(),
                        DateEssai = Convert.ToDateTime(firstRow["DateEssai"]),
                        ClassPrecis = Convert.ToInt32(firstRow["ClassPrecis"]),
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

        public void SuspendreEvents() { EventsSuspendus = true; }
        public void RetablirEvents() { EventsSuspendus = false; }

        public void IHaveBeenModified()
        {
            if (!EventsSuspendus)
            {
                IsSaved = false;
                MyListe?.IHaveBeenModified();
                HasBeenModified?.Invoke();
            }
        }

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
                    SondeListe.MySonde.MaExpansion = MaExpansion;   // était : MySonde.Expansion = MaExpansion;
                    Vs = MaExpansion.Vs;
                    PrecisVs = MaExpansion.PrecisVs;
                }
                else
                {
                    Vc = SondeListe.MySonde.Vc;                     // était : MySonde.Vc
                    Vs = SondeListe.MySonde.Vs;                     // était : MySonde.Vs
                }
            }
        }

        private float Valeurs(object value)
        {
            if (value == null || value == DBNull.Value) return 0;
            return Convert.ToSingle(value);
        }
    }

    public static class TypeDeSonde
    {
        public const int SoupleTypeE = 0;
        public const int SoupleTypeG = 1;
        public const int TubeFenduCourte = 2;
        public const int TubeFenduLongue = 3;
        public const int Autre = 4;   // AJOUT : corrige le CS0117 ligne 332 de ClasseEssaiResistance.cs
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