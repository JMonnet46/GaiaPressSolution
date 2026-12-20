using System;
using System.Collections.Generic;
using System.Linq;
using GaiaPressShared.Models;

namespace GaiaPressShared.Models
{
    public class SondeListe
    {
        public List<Sonde> ListeSonde { get; set; } = new List<Sonde>();

        public string FichierListeSonde { get; set; }
        public bool EventsSuspendus { get; set; }
        public bool IsSaved { get; set; }
        public event Action HasBeenModified;

        public static SondeListe MyListeSonde { get; set; }
        public static Sonde MySonde { get; set; }
        public static Essai_Forage MyEssaiForage { get; set; }
        public static Essai_Expansion MyExpansion { get; set; }
        public static Essai_Resistance MyResistance { get; set; }

        // AJOUT : utilisée par Sonde.CalculeVolNF (MyListe.MaExpansion)
        public Essai_Expansion MaExpansion { get; set; }

        public void AddSonde(Sonde sonde)
        {
            ListeSonde.Add(sonde);
            MyEssaiForage.RefSonde = sonde.RefSonde;   // était : refSonde
        }

        public Sonde GetSonde(string refSonde)
        {
            return ListeSonde.FirstOrDefault(s => s.RefSonde == refSonde);
        }

        public void DeleteSonde(string refSonde)
        {
            var sondeToDelete = GetSonde(refSonde);
            if (sondeToDelete != null)
            {
                ListeSonde.Remove(sondeToDelete);
                IHaveBeenModified();
            }
        }

        public void SetSonde(Sonde sonde, int index)
        {
            if (sonde == null) return;

            if (index >= 0 && index < ListeSonde.Count)
                ListeSonde[index] = sonde;
            else if (index == ListeSonde.Count)
                ListeSonde.Add(sonde);
        }

        public void UpdateSonde(Sonde sondeToUpdate)
        {
            if (sondeToUpdate == null) return;

            var existingSonde = ListeSonde.FirstOrDefault(s => s.RefSonde == sondeToUpdate.RefSonde);
            if (existingSonde != null)
            {
                existingSonde.RefSonde = sondeToUpdate.RefSonde;
                // Copier ici les autres propriétés si nécessaire
            }
            else
            {
                ListeSonde.Add(sondeToUpdate);
            }
        }

        public int Count => ListeSonde.Count;

        public Sonde this[int index]
        {
            get => MyListeSonde?.ListeSonde[index];
            set
            {
                if (MyListeSonde != null && index >= 0 && index < MyListeSonde.ListeSonde.Count)
                    MyListeSonde.ListeSonde[index] = value;
            }
        }

        public void CloseListeSonde()
        {
            MyListeSonde = null;
        }

        public void NouvelleSonde(bool newSonde, bool newTable)
        {
            Sonde nouvelleSonde = null;

            if (nouvelleSonde == null)
            {
                nouvelleSonde = new Sonde();
            }

            if (MyListeSonde?.ListeSonde != null)
            {
                MyListeSonde.ListeSonde.Add(nouvelleSonde);
            }

            nouvelleSonde.SetMyListe(this);

            nouvelleSonde.SuspendreEvents();
            nouvelleSonde.SetRefSonde(GiveMeANewRefSonde());
            nouvelleSonde.RetablirEvents();

            if (MySonde != null)
            {
                MySonde = new Sonde();
            }

            MySonde = nouvelleSonde;

            IHaveBeenModified();
        }

        public bool SupSonde(string refSonde)
        {
            try
            {
                var index = GetIndexSonde(refSonde);
                if (index != -1)
                {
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
                    return i;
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

        public int GetSondeCount() => ListeSonde.Count;
        public string GetFichierName() => FichierListeSonde;

        public void Show()
        {
            throw new NotSupportedException("L'affichage des sondes doit être pris en charge par l'interface utilisateur.");
        }

        public void MaskListeSonde() { }

        public Sonde GetSondeParIndex(int index)
        {
            if (index >= 0 && index < ListeSonde.Count)
                return ListeSonde[index];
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