using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using GaiaPressShared.Services;

namespace GaiaPressShared.Models
{
    public class Essai_Forage
    {
        [Key]
        public string RefEssai { get; set; }
        public string RefEntreprise { get; set; }

        // Propriétés simples (colonnes existantes dans la table SQL)
        public string RefChantier { get; set; }
        public string RefForage { get; set; }
        public string RefSonde { get; set; }
        public string RefEssaiResistancePropre { get; set; }
        public string RefEssaiExpansionPropre { get; set; }
        public string RefEssaiPerteDeCharge { get; set; }
        public string RefSol { get; set; }
        public string NomEssai { get; set; }
        public DateTime? DateEssai { get; set; }
        public TimeSpan? HeureEssai { get; set; }
        public string Enregistreur { get; set; }
        public string Operateur { get; set; }
        public float VolSonde { get; set; }
        public int ClassPrecis { get; set; }
        public float PrecisVolSonde { get; set; }
        public float DifPresEauAir { get; set; }
        public float HauteurCpv { get; set; }
        public float PresP0 { get; set; }
        public float PresFluage { get; set; }
        public float PresLimite { get; set; }
        public float? PresLimiteNf { get; set; }
        public float? PresLimiteTheo { get; set; }
        public float? PrecisVolume { get; set; }
        public float? PrecisPression { get; set; }
        public float? PoidsVol { get; set; }
        public float? PoidsVolDejauge { get; set; }
        public float? CoefPoisson { get; set; }
        public float? ModPressio { get; set; }
        public float? ModPressioNf { get; set; }
        public float? ModElastique { get; set; }
        public float? ModElastiqueNf { get; set; }
        public float? Cohesion { get; set; }
        public float? Frottement { get; set; }
        public float? FrottementIntergranulaire { get; set; }
        public float? U0 { get; set; }
        public float? ProfNappe { get; set; }
        public float? ProfSonde { get; set; }
        public float? CoteZeroGeomeca { get; set; }

        // Propriétés de navigation
        [ForeignKey("RefChantier")]
        public virtual UnChantier Chantier { get; set; }

        [ForeignKey("RefForage")]
        public virtual UnForage Forage { get; set; }

        [ForeignKey("RefSol")]
        public virtual Sol MonSol { get; set; }

        [ForeignKey("RefSonde")]
        public virtual Sonde MaSonde { get; set; }

        // Liste des mesures
        public virtual List<MesureEssaiForage> Mesures { get; set; }

        // Propriétés de navigation pour les essais de résistance et d'expansion
        public virtual EssaiResistance MaResistance { get; set; }
        public virtual EssaiExpansion MaExpansion { get; set; }

        // Autres propriétés
        public bool EventsSuspendus { get; set; }
        public bool IsSaved { get; set; }
        public float? Ds { get; set; }
        public float? Pe { get; set; }
        public int Ie { get; set; }

        // Événement
        public event Action HasBeenModified;

        // === CONSTRUCTEURS ===
        public EssaiForage()
        {
            Mesures = new List<MesureEssaiForage>();
            DateEssai = DateTime.Today;
            HeureEssai = DateTime.Now.TimeOfDay;
            Enregistreur = "";
            Operateur = "";
            Ds = 60;
        }

        public void InitialiserDepuisContexte()
        {
            RefChantier = MyChantier.GetRefChantier();
            RefForage = MyForage.GetRefForage();
            RefEssai = MyForage.GiveMeANewRefEssai();
            NomEssai = MyForage.GiveMeANewNomEssai();

            MaSonde = new Sonde();
            RefSonde = MaSonde.GetRefSonde();
            MaResistance = MaSonde.MaResistance;
            MaExpansion = MaSonde.MaExpansion;
        }

        public bool IsRefUnique(string @ref)
        {
            // Logique simulée pour l'instant
            return true;
        }

        public bool IsNomUnique(string nom)
        {
            // Logique simulée pour l'instant
            return true;
        }

        public int GetMesureCount() => Mesures?.Count ?? 0;

        public string GetRefSonde() => RefSonde;

        public float GetPrEpMembraneGarde() => MaSonde?.GetPrEpMembraneGarde() ?? 0;

        public float GetPrEpMembraneMesure() => MaSonde?.GetPrEpMembraneMesure() ?? 0;

        public float GetPrEpTubeFendu() => MaSonde?.GetPrEpTubeFendu() ?? 0;

        public int GetTypeSonde() => MaSonde?.GetTypeSonde() ?? 0;

        public string GetNomTypeSonde()
        {
            if (MaSonde == null) return "";
            switch (MaSonde.GetTypeSonde())
            {
                case TypeDeSonde.SoupleTypeE:
                    return Lang == 0 ? "Flexible, Structure E" : "Souple, Structure E";
                case TypeDeSonde.SoupleTypeG:
                    return Lang == 0 ? "Flexible, Structure G" : "Souple, Structure G";
                case TypeDeSonde.TubeFenduCourte:
                    return Lang == 0 ? "Short Slotted Tube" : "Tube fendu, courte";
                case TypeDeSonde.TubeFenduLongue:
                    return Lang == 0 ? "Long Slotted Tube" : "Tube fendu, longue";
                default:
                    return "";
            }
        }

        public int GetTypeDeformee() => MaSonde?.GetTypeDeformee() ?? 0;

        public string GetNomTypeDeformee()
        {
            if (MaSonde == null) return "";
            switch (MaSonde.GetTypeDeformee())
            {
                case 0: // Nue
                    return Lang == 0 ? "Rugby ball" : "Ballon Rugby";
                case 1: // Lanternee
                    return Lang == 0 ? "Slotted tube" : "Tube Lanterné";
                default:
                    return "";
            }
        }

        public int GetTypeContrainte() => MaSonde?.GetTypeContrainte() ?? 0;

        public string GetNomTypeContrainte()
        {
            if (MaSonde == null) return "";
            switch (MaSonde.GetTypeContrainte())
            {
                case TypeDeContrainte.Moyenne:
                    return Lang == 0 ? "Mean Stress" : "Contrainte moyenne";
                case TypeDeContrainte.Lame:
                    return Lang == 0 ? "On board" : "Contrainte sur les lames";
                default:
                    return "";
            }
        }

        public float GetLt() => Lt;
        public float GetLg() => Lg;
        public float GetLs() => Ls;
        public float GetLongInjectePompage() => MaSonde?.GetLongInjectePompage() ?? 0;
        public float GetVc() => MaSonde?.GetVc() ?? 0;
        public float GetVs() => VolSonde;
        public float GetDs() => Ds ?? 0;
        public float GetEpMembraneGarde() => MaSonde?.GetEpMembraneGarde() ?? 0;
        public float GetEpMembraneMesure() => MaSonde?.GetEpMembraneMesure() ?? 0;
        public float GetEpaisTubeFendu() => MaSonde?.GetEpaisTubeFendu() ?? 0;
        public float GetPrEpMembraneCentre() => MaSonde?.GetPrEpMembraneCentre() ?? 0;
        public int GetPm() => MaSonde?.GetPm() ?? 0;
        public int GetClassPrecis() => MaSonde?.GetClassPrecis() ?? 0;
        public float GetPrecisVolSonde() => MaSonde?.GetPrecisVolSonde() ?? 0;

        public object GetEssai(string refNom, int typeEssai)
        {
            // Logique simulée pour l'instant
            return null;
        }

        public object GetMyliste() => MaSonde?.GetMyliste();

        public bool GetIsSaved() => MaSonde?.GetIsSaved() ?? false;

        // Méthodes de gestion des essais
        public EssaiResistance GetEssaiResistanceParIndex(int index, int typeEssai)
        {
            if (MaSonde?.Resistance == null || index < 0 || index >= MaSonde.Resistance.Count)
                return null;

            return MaSonde.Resistance[index];
        }

        public EssaiExpansion GetEssaiExpansionParIndex(int index, int typeEssai)
        {
            if (MaSonde?.Expansion == null || index < 0 || index >= MaSonde.Expansion.Count)
                return null;

            return MaSonde.Expansion[index];
        }

        public EssaiExpansion GetEssaiExpansionParRef(string @ref, int typeEssai)
        {
            if (MaSonde?.Expansion == null) return null;

            return MaSonde.Expansion.FirstOrDefault(e => e.RefEssai == @ref);
        }

        public EssaiResistance GetEssaiResistanceParRef(string @ref, int typeEssai)
        {
            if (MaSonde?.Resistance == null) return null;

            return MaSonde.Resistance.FirstOrDefault(e => e.RefEssai == @ref);
        }

        public object GetEssaiParRef(string refNom, int typeEssai)
        {
            // Logique simulée pour l'instant
            return null;
        }

        public int GetIndexSondeEssai(string @ref, int typeEssai)
        {
            // Logique simulée pour l'instant
            return -1;
        }

        public int GetIndexEssai(string @ref, int typeEssai)
        {
            // Logique simulée pour l'instant
            return -1;
        }

        public int GetMySondeIndexEssai(string @ref, int typeEssai)
        {
            // Logique simulée pour l'instant
            return -1;
        }

        public int GetEssaiCount(int typeEssai)
        {
            if (MaSonde == null) return 0;

            return typeEssai == EssaiCalib.Resistance ? MaSonde.Resistance?.Count ?? 0 :
                   typeEssai == EssaiCalib.Expansion ? MaSonde.Expansion?.Count ?? 0 : 0;
        }

        public void SetRefSonde(string refSond)
        {
            RefSonde = refSond;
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

        public void SetDs(float diamInitia)
        {
            Ds = diamInitia;
            IHaveBeenModified();
        }

        public void SetVs(float volume)
        {
            VolSonde = volume;
            IHaveBeenModified();
        }

        public void NouvelleMesure(bool nouvelleSerie, int indice, int indiceMesure, float pression, float volume15, float volume30, float volume60, float contrainteRadiale, float contrainteVerticale, float deformation, float pnf, float vnf, float qi, float pi, float qp, float pp)
        {
            if (Mesures == null)
                Mesures = new List<MesureEssaiForage>();

            var mesure = new MesureEssaiForage(RefEssai, indiceMesure)
            {
                Ind = indice,
                Pression = pression,
                Volume15 = volume15,
                Volume30 = volume30,
                Volume60 = volume60,
                ContrainteRadiale = contrainteRadiale,
                ContrainteVerticale = contrainteVerticale,
                Deformation = deformation,
                PNF = pnf,
                VNF = vnf,
                Qi = qi,
                Pi = pi,
                Qp = qp,
                Pp = pp,
                EssaiForage = this
            };

            Mesures.Add(mesure);
            IHaveBeenModified();
        }

        public object SetEssai(int typeEssai, object essai, int indice)
        {
            // Logique simulée pour l'instant
            IHaveBeenModified();
            return null;
        }

        public void SetMySonde(Sonde sonde)
        {
            MaSonde = sonde;
        }

        public void SetMyListe(ListeSonde liste)
        {
            MyListeSonde = liste;
        }

        // Traitement de l'événement IHaveBeenModified
        public void IHaveBeenModified()
        {
            if (!EventsSuspendus)
            {
                IsSaved = false;
                MyListeSonde?.IHaveBeenModified();
                HasBeenModified?.Invoke();
            }
        }

        public void Show()
        {
            // Logique simulée pour l'instant
        }

        public void SuspendreEvents() => EventsSuspendus = true;
        public void RetablirEvents() => EventsSuspendus = false;

        public object NouvelEssai(int typeEssai)
        {
            object nouvelEssai = null;

            switch (typeEssai)
            {
                case EssaiCalib.Resistance:
                    var essaiResistance = new EssaiResistance
                    {
                        RefEssai = GiveMeANewRefEssai(typeEssai),
                        MaSonde = MaSonde
                    };

                    ModBibliotheque.MyListeEssaiResistanceSession.Add(essaiResistance);
                    MaResistance = essaiResistance;

                    if (MaSonde.Resistance == null)
                        MaSonde.Resistance = new List<EssaiResistance>();

                    MaSonde.Resistance.Add(essaiResistance);
                    nouvelEssai = essaiResistance;
                    break;

                case EssaiCalib.Expansion:
                    var essaiExpansion = new EssaiExpansion
                    {
                        RefEssai = GiveMeANewRefEssai(typeEssai),
                        MySonde = MaSonde
                    };

                    ModBibliotheque.MyListeEssaiExpansionSession.Add(essaiExpansion);
                    MaExpansion = essaiExpansion;

                    if (MaSonde.Expansion == null)
                        MaSonde.Expansion = new List<EssaiExpansion>();

                    MaSonde.Expansion.Add(essaiExpansion);
                    nouvelEssai = essaiExpansion;
                    break;
            }

            IHaveBeenModified();
            return nouvelEssai;
        }

        public void SupEssaiDansListe(string @ref, int typeEssai)
        {
            // Logique simulée pour l'instant
            IHaveBeenModified();
        }

        public void SupSondeEssai(int index, int typeEssai)
        {
            if (MaSonde == null) return;

            switch (typeEssai)
            {
                case EssaiCalib.Resistance:
                    if (index >= 0 && index < MaSonde.Resistance?.Count)
                        MaSonde.Resistance.RemoveAt(index);
                    break;

                case EssaiCalib.Expansion:
                    if (index >= 0 && index < MaSonde.Expansion?.Count)
                        MaSonde.Expansion.RemoveAt(index);
                    break;
            }
        }

        public string GiveMeANewRefEssai(int typeEssai)
        {
            int k = 1;
            string refType = typeEssai == EssaiCalib.Resistance ? "Resistance" : "Expansion";
            var listeEssais = new ListeEssaiForage { ListeEssaiForageSession = MyListeEssaiForageSession };

            while (!listeEssais.IsRefEssaiUnique($"{refType} {k}"))
                k++;

            return $"{refType} {k}";
        }

        public string GiveMeANewNomEssai(int typeEssai)
        {
            int k = 0;
            string nomType = typeEssai == EssaiCalib.Resistance ? "Resistance" : "Expansion";
            var listeEssais = new ListeEssaiForage { ListeEssaiForageSession = MyListeEssaiForageSession };

            while (!listeEssais.IsNomEssaiUnique($"{nomType} {k}"))
                k++;

            return $"{nomType} {k}";
        }

        public void CalculeVol()
        {
            // Logique simulée pour l'instant
        }

        public void CalculeVolNF()
        {
            // Logique simulée pour l'instant
        }

        public void UpdateMesureEssaiForage(int indice, MesureEssaiForage mesure)
        {
            if (indice >= 0 && indice < Mesures.Count)
                Mesures[indice] = mesure;
            else
                Mesures.Add(mesure);
        }
    }
}