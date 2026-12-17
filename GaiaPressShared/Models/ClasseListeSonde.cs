using System;
using System.Collections.Generic;
using System.Linq;
using GaiaPressShared.Models;

namespace GaiaPressShared.Models
{
    public class SondeListe
    {
        // ------ Tables -----------------------------------------
        public List<Sonde> ListeSonde { get; set; } = new List<Sonde>();

        // ------------------------------------------------------
        public string FichierListeSonde { get; set; }
        public bool EventsSuspendus { get; set; }
        public bool IsSaved { get; set; }
        public event Action HasBeenModified;

        // Instance partagée pour accéder à la liste depuis d'autres classes
        public static SondeListe MyListeSonde { get; set; }
        public static Sonde MySonde { get; set; }
        public static Essai_Forage MyEssaiForage { get; set; }
        public static Essai_Expansion MyExpansion { get; set; }
        public static Essai_Resistance MyResistance { get; set; }

        // ================================================================================
        // Gestion de ListeSonde
        // ================================================================================
        // Add une Sonde
        public void AddSonde(Sonde sonde)
        {
            ListeSonde.Add(sonde);
            // Lier l'essai au forage (si nécessaire)
            MyEssaiForage.refSonde = sonde.RefSonde;
        }

        public Sonde GetSonde(string refSonde)
        {
            return ListeSonde.FirstOrDefault(s => s.RefSonde == refSonde);
        }

        // Delete une Sonde par référence
        public void DeleteSonde(string refSonde)
        {
            var sondeToDelete = GetSonde(refSonde);
            if (sondeToDelete != null)
            {
                ListeSonde.Remove(sondeToDelete);
                IHaveBeenModified();
            }
        }

        /// <summary>
        /// Met à jour une sonde dans la liste ListeSonde.
        /// Si la sonde n'existe pas, elle est ajoutée.
        /// </summary>
        /// <param name="sonde">Instance de Sonde à mettre à jour ou ajouter.</param>
        /// <param name="index">Index de la sonde à mettre à jour (ignoré si la sonde n'existe pas).</param>
        public void SetSonde(Sonde sonde, int index)
        {
            if (sonde == null) return;

            if (index >= 0 && index < ListeSonde.Count)
            {
                ListeSonde[index] = sonde;
            }
            else if (index == ListeSonde.Count)
            {
                ListeSonde.Add(sonde);
            }
        }

        public void UpdateSonde(Sonde sondeToUpdate)
        {
            if (sondeToUpdate == null) return;

            // Vérifier si la sonde existe déjà dans ListeSonde
            var existingSonde = ListeSonde.FirstOrDefault(s => s.RefSonde == sondeToUpdate.RefSonde);

            if (existingSonde != null)
            {
                // Mettre à jour les propriétés de la sonde existante
                existingSonde.RefSonde = sondeToUpdate.RefSonde;
                // Copier les autres propriétés de sondeToUpdate vers existingSonde
                // Exemple :
                // existingSonde.TypeSonde = sondeToUpdate.TypeSonde;
                // existingSonde.NomSonde = sondeToUpdate.NomSonde;
                // existingSonde.ClassPrecis = sondeToUpdate.ClassPrecis;
                // existingSonde.PrecisVolSonde = sondeToUpdate.PrecisVolSonde;
                // existingSonde.TypeDeformee = sondeToUpdate.TypeDeformee;
                // existingSonde.TypeContrainte = sondeToUpdate.TypeContrainte;
                // existingSonde.Ls = sondeToUpdate.Ls;
                // existingSonde.Lg = sondeToUpdate.Lg;
                // existingSonde.Lt = sondeToUpdate.Lt;
                // existingSonde.LongInjectePompage = sondeToUpdate.LongInjectePompage;
                // existingSonde.Vs = sondeToUpdate.Vs;
                // existingSonde.Ds = sondeToUpdate.Ds;
                // existingSonde.EpMembraneGarde = sondeToUpdate.EpMembraneGarde;
                // existingSonde.PrEpMembraneGarde = sondeToUpdate.PrEpMembraneGarde;
                // existingSonde.EpMembraneMesure = sondeToUpdate.EpMembraneMesure;
                // existingSonde.PrEpMembraneMesure = sondeToUpdate.PrEpMembraneMesure;
                // existingSonde.EpTubeFendu = sondeToUpdate.EpTubeFendu;
                // existingSonde.PrEpTubeFendu = sondeToUpdate.PrEpTubeFendu;
                // existingSonde.EpInitMembrane = sondeToUpdate.EpInitMembrane;
                // existingSonde.PrEpInitMembrane = sondeToUpdate.PrEpInitMembrane;
                // existingSonde.PrLong = sondeToUpdate.PrLong;
                // existingSonde.PrDiam = sondeToUpdate.PrDiam;
                // existingSonde.PrP = sondeToUpdate.PrP;
                // existingSonde.PrV = sondeToUpdate.PrV;
                // existingSonde.PrPV = sondeToUpdate.PrPV;
                // existingSonde.PrZ = sondeToUpdate.PrZ;
                // existingSonde.Prt = sondeToUpdate.Prt;
                // existingSonde.Pm = sondeToUpdate.Pm;
                // existingSonde.PrecisA = sondeToUpdate.PrecisA;
                // existingSonde.PrecisB = sondeToUpdate.PrecisB;
                // existingSonde.PrecisVs = sondeToUpdate.PrecisVs;
                // existingSonde.PrecisVc = sondeToUpdate.PrecisVc;
            }
            else
            {
                // Ajouter la nouvelle sonde à la liste
                ListeSonde.Add(sondeToUpdate);
            }
        }

        // Propriété pour obtenir le nombre de sondes
        public int Count => ListeSonde.Count;

        // Indexeur pour accéder aux sondes par index
        public Sonde this[int index]
        {
            get => MyListeSonde?.ListeSonde[index];
            set
            {
                if (MyListeSonde != null && index >= 0 && index < MyListeSonde.ListeSonde.Count)
                {
                    MyListeSonde.ListeSonde[index] = value;
                }
            }
        }

        public void CloseListeSonde()
        {
            // Effacement de la référence vers le chantier
            MyListeSonde = null;
        }

        public void NouvelleSonde(bool newSonde, bool newTable)
        {
            // newSonde est vrai quand on crée une nouvelle sonde ; sinon faux
            // newTable est vrai quand on crée une nouvelle table ; sinon faux

            Sonde nouvelleSonde = null;

            if (nouvelleSonde == null)
            {
                nouvelleSonde = new Sonde();
            }

            // Enregistrement de la nouvelle sonde dans la liste
            if (MyListeSonde?.ListeSonde != null)
            {
                MyListeSonde.ListeSonde.Add(nouvelleSonde);
            }

            // Enregistrement de la liste auprès de la nouvelle sonde
            nouvelleSonde.SetMyListe(this);

            // Attribution d'une référence à la nouvelle sonde
            nouvelleSonde.SuspendreEvents();
            nouvelleSonde.SetRefSonde(GiveMeANewRefSonde());
            nouvelleSonde.RetablirEvents();

            if (MySonde != null)
            {
                MySonde = new Sonde();
            }

            MySonde = nouvelleSonde;

            // Appel de la procédure indiquant que des modifications ont eu lieu
            IHaveBeenModified();
        }

        public bool SupSonde(string refSonde)
        {
            try
            {
                var index = GetIndexSonde(refSonde);
                if (index != -1)
                {
                    // Décalage des sondes suivantes d'une case (simulé en C# avec List.RemoveAt)
                    ListeSonde.RemoveAt(index);
                    IHaveBeenModified();
                    return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return false;
            }
        }

        public Essai_Expansion GetEssaiExpansionParRef(string refSonde, string refExpansion)
        {
            foreach (var sonde in ListeSonde)
            {
                if (sonde.RefSonde == refSonde && sonde.MaExpansion != null)
                {
                    foreach (var essai in sonde.Expansion)
                    {
                        if (essai != null && essai.RefEssai.ToString() == refExpansion)
                        {
                            MyExpansion = essai;
                            sonde.MaExpansion = essai;
                            return essai;
                        }
                    }
                }
            }
            return null;
        }

        public Essai_Resistance GetEssaiResistanceParRef(string refSonde, string refResistance)
        {
            foreach (var sonde in ListeSonde)
            {
                if (sonde.RefSonde == refSonde && sonde.MaResistance != null)
                {
                    foreach (var essai in sonde.Resistance)
                    {
                        if (essai != null && essai.RefEssai == refResistance)
                        {
                            MyResistance = essai;
                            sonde.MaResistance = essai;
                            return essai;
                        }
                    }
                }
            }
            return null;
        }

        public int GetIndexSonde(string refSonde)
        {
            for (int i = 0; i < ListeSonde.Count; i++)
            {
                if (ListeSonde[i].RefSonde == refSonde)
                {
                    return i;
                }
            }
            return -1;
        }

        public string GiveMeANewRefSonde()
        {
            int k = 1;
            while (!IsRefUnique($"RefSonde {k}"))
            {
                k++;
            }
            return $"RefSonde {k}";
        }

        public bool IsRefUnique(string refSonde)
        {
            return !ListeSonde.Any(s => s.RefSonde == refSonde);
        }

        public void IHaveBeenModified()
        {
            if (!EventsSuspendus)
            {
                HasBeenModified?.Invoke();
                IsSaved = false;
            }
        }

        public int GetSondeCount()
        {
            return ListeSonde.Count;
        }

        public string GetFichierName()
        {
            return FichierListeSonde;
        }

        public void Show()
        {
            // À implémenter côté interface utilisateur
            throw new NotSupportedException("L'affichage des sondes doit être pris en charge par l'interface utilisateur.");
        }

        public void MaskListeSonde()
        {
            // À implémenter si nécessaire
        }

        public Sonde GetSondeParIndex(int index)
        {
            if (index >= 0 && index < ListeSonde.Count)
            {
                return ListeSonde[index];
            }
            return null;
        }

        public Sonde GetSondeParRef(string refSonde)
        {
            int i = GetIndexSonde(refSonde);
            if (i == -1)
            {
                Console.WriteLine("La sonde n'a pas été trouvée.");
                return null;
            }
            return ListeSonde[i];
        }
    }
}