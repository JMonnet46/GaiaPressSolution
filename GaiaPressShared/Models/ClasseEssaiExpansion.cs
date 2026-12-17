using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using GaiaPressShared.Services;

namespace GaiaPressShared.Models
{
    public class Essai_Expansion
    {
        [Key]
        public string RefEssai { get; set; }
        public string RefSonde { get; set; }
        public int ClassPrecis { get; set; }
        public string TypeEssai { get; set; }
        public string NomEssai { get; set; }
        public DateTime DateEssai { get; set; }
        public float DifPresEauAir { get; set; }
        public float HauteurCpv { get; set; }
        public float Di { get; set; }
        public float Vc { get; set; }
        public float Vs { get; set; }
        public float EpMembrane { get; set; }
        public float Prp { get; set; }
        public float PrV { get; set; }
        public float CoefficientA { get; set; }
        public float CoefficientB { get; set; }
        public float PrecisVc { get; set; }
        public float PrecisVs { get; set; }
        public float PrEpMembrane { get; set; }
        public float PrecisA { get; set; }
        public float PrecisB { get; set; }
        public string RefEntreprise { get; set; }

        // Propriétés de navigation
        [ForeignKey("RefSonde")]
        public virtual Sonde MySonde { get; set; }

        [InverseProperty("EssaiExpansion")]
        public virtual List<MesureExpansion> ListeMesureExpansion { get; set; } = new List<MesureExpansion>();

        public bool EventsSuspendus { get; set; }

        //-------------------------------------------------------------------------------
        // Constructeur
        //-------------------------------------------------------------------------------
        public EssaiExpansion()
        {
            DateEssai = DateTime.Today;
        }

        //-------------------------------------------------------------------------------
        // Méthodes de récupération des propriétés
        //-------------------------------------------------------------------------------
        public string GetRefEssai() => RefEssai;
        public string GetRefSonde() => RefSonde;
        public int GetClassPrecis() => ClassPrecis;
        public string GetNomEssai() => NomEssai;
        public string GetDateEssai() => DateEssai.ToString();
        public float GetDifPresEauAir() => DifPresEauAir;
        public float GetHauteurCpv() => HauteurCpv;
        public float GetDi() => Di;

        //-------------------------------------------------------------------------------
        // Méthodes de recherche dans les tables (simulées ici pour l'instant)
        //-------------------------------------------------------------------------------
        public float GetVc()
        {
            // Logique simulée pour l'instant
            return Vc;
        }

        public float GetVs()
        {
            // Logique simulée pour l'instant
            return Vs;
        }

        public float GetPrecisVc()
        {
            // Logique simulée pour l'instant
            return PrecisVc;
        }

        public float GetPrecisVs()
        {
            // Logique simulée pour l'instant
            return PrecisVs;
        }

        public float GetEpMembraneCentre()
        {
            // Logique simulée pour l'instant
            return EpMembrane;
        }

        public float GetPrEpMembraneCentre()
        {
            // Logique simulée pour l'instant
            return PrEpMembrane;
        }

        public float GetCoefficientA()
        {
            // Logique simulée pour l'instant
            return CoefficientA;
        }

        public float GetCoefficientB()
        {
            // Logique simulée pour l'instant
            return CoefficientB;
        }

        public float GetPrecisA()
        {
            // Logique simulée pour l'instant
            return PrecisA;
        }

        public float GetPrecisB()
        {
            // Logique simulée pour l'instant
            return PrecisB;
        }

        public int GetMesureCount() => ListeMesureExpansion?.Count ?? 0;

        //-------------------------------------------------------------------------------
        // Méthodes de mise à jour des propriétés
        //-------------------------------------------------------------------------------
        public void SetRefEssai(string refEssa)
        {
            RefEssai = refEssa;
            IHaveBeenModified();
        }

        public void SetRefSonde(string refSond)
        {
            RefSonde = refSond;
            IHaveBeenModified();
        }

        public void SetClassPrecis(int precis)
        {
            ClassPrecis = precis;
            IHaveBeenModified();
        }

        public void SetNomEssai(string nomEssa)
        {
            NomEssai = nomEssa;
            IHaveBeenModified();
        }

        public void SetDateEssai(string dateEssa)
        {
            if (DateTime.TryParse(dateEssa, out DateTime result))
            {
                DateEssai = result;
            }
            IHaveBeenModified();
        }

        public void SetDifPresEauAir(float difPresEauAi)
        {
            DifPresEauAir = difPresEauAi;
            IHaveBeenModified();
        }

        public void SetHauteurCpv(float hauteurCp)
        {
            HauteurCpv = hauteurCp;
            IHaveBeenModified();
        }

        public void SetDi(float d)
        {
            Di = d;
            IHaveBeenModified();
        }

        public void SetVc(float v)
        {
            Vc = (float)Math.Round(v, 1);
            IHaveBeenModified();
        }

        public void SetPrecisVc(float v)
        {
            PrecisVc = (float)Math.Round(v, 1);
            IHaveBeenModified();
        }

        public void SetVs(float v)
        {
            Vs = (float)Math.Round(v, 1);
            IHaveBeenModified();
        }

        public void SetEpMembraneCentre(float ep)
        {
            EpMembrane = (float)Math.Round(ep, 3);
            IHaveBeenModified();
        }

        public void SetPrEpMembraneCentre(float prEp)
        {
            PrEpMembrane = (float)Math.Round(prEp, 3);
            IHaveBeenModified();
        }

        public void SetPrecisVs(float v)
        {
            PrecisVs = (float)Math.Round(v, 1);
            IHaveBeenModified();
        }

        public void SetCoefficientA(float coefficient)
        {
            CoefficientA = (float)Math.Round(coefficient, 7);
            IHaveBeenModified();
        }

        public void SetCoefficientB(float coefficient)
        {
            CoefficientB = (float)Math.Round(coefficient, 9);
            IHaveBeenModified();
        }

        public void SetPrecisA(float v)
        {
            PrecisA = (float)Math.Round(v, 8);
            IHaveBeenModified();
        }

        public void SetPrecisB(float v)
        {
            PrecisB = (float)Math.Round(v, 10);
            IHaveBeenModified();
        }

        public void SetMySonde(Sonde sonde)
        {
            MySonde = sonde;
            if (sonde != null)
            {
                RefSonde = sonde.GetRefSonde();
            }
        }

        //-------------------------------------------------------------------------------
        // Méthodes de gestion des mesures
        //-------------------------------------------------------------------------------
        public void AddMesures(string @ref, int indMesure, float pression, float volume)
        {
            if (ListeMesureExpansion == null)
            {
                ListeMesureExpansion = new List<MesureExpansion>();
            }

            // Ajout d'une nouvelle mesure
            ListeMesureExpansion.Add(new MesureExpansion
            {
                RefEssai = RefEssai,
                IndiceMesure = indMesure,
                Pression = pression,
                Volume = volume
            });

            IHaveBeenModified();
        }

        public void AddMesureExpansion(MesureExpansion nouvelleMesure)
        {
            if (ListeMesureExpansion == null)
            {
                ListeMesureExpansion = new List<MesureExpansion>();
            }

            ListeMesureExpansion.Add(nouvelleMesure);
            IHaveBeenModified();
        }

        public void SupprimeListeMesureExpansion(string @ref, int indMesure, float pression, float volume)
        {
            if (ListeMesureExpansion == null || indMesure < 0 || indMesure >= ListeMesureExpansion.Count)
            {
                return;
            }

            ListeMesureExpansion.RemoveAt(indMesure);
            IHaveBeenModified();
        }

        public MesureExpansion GetMesure(int colonne)
        {
            return ListeMesureExpansion?.ElementAtOrDefault(colonne);
        }

        public void ChargeMesures(string referenceEssai)
        {
            if (ListeMesureExpansion == null)
            {
                return;
            }

            // Logique simulée pour l'instant
            // À adapter selon la logique métier réelle
        }

        //-------------------------------------------------------------------------------
        // Méthodes de calcul des coefficients
        //-------------------------------------------------------------------------------
        public void CalculeCoefExpansion()
        {
            if (ListeMesureExpansion == null || ListeMesureExpansion.Count == 0)
            {
                return;
            }

            // Logique simulée pour l'instant
            // À adapter selon la logique métier réelle
        }

        public void CalculeCoefEcrasement()
        {
            if (ListeMesureExpansion == null || ListeMesureExpansion.Count == 0)
            {
                return;
            }

            // Logique simulée pour l'instant
            // À adapter selon la logique métier réelle
        }

        //-------------------------------------------------------------------------------
        // Méthodes utilitaires
        //-------------------------------------------------------------------------------
        private void IHaveBeenModified()
        {
            if (!EventsSuspendus)
            {
                MySonde?.IHaveBeenModified();
            }
        }

        public void SuspendreEvents() => EventsSuspendus = true;
        public void RetablirEvents() => EventsSuspendus = false;
    }
}