using System;
using System.Collections.Generic;
using GaiaPressShared.Services;

namespace GaiaPressShared.Models
{
    public class EssaiExpansionListe
    {
        // Propriétés de la liste
        public List<Essai_Expansion> ListeEssaiExpansionsDb { get; set; } = new List<Essai_Expansion>();
        public string FichierListeEssaiExpansionsDb { get; set; }
        public bool EventsSuspendus { get; set; }
        public bool IsSaved { get; set; }

        // Liste interne
        private List<Essai_Expansion> _items;

        public event Action HasBeenModified;

        public EssaiExpansionListe()
        {
            _items = new List<Essai_Expansion>();
        }

        // Gestion des essais d'expansion
        public void AddExpansion(Essai_Expansion essaiExpansion)
        {
            ListeEssaiExpansionsDb.Add(essaiExpansion);
        }

        public Essai_Expansion GetEssaiExpansionParRefEssai(string refEssai)
        {
            foreach (var essai in ListeEssaiExpansionsDb)
            {
                if (essai.GetRefEssai() == refEssai)
                {
                    return essai;
                }
            }
            return null;
        }

        public Essai_Expansion GetEssaiExpansionParRefSonde(string refSonde, int rang)
        {
            int i = 0;
            foreach (var essai in ListeEssaiExpansionsDb)
            {
                if (essai.GetRefSonde() == refSonde && i >= rang)
                {
                    return essai;
                }
                i++;
            }
            return null;
        }

        // Suppression d'un essai par référence
        public void DeleteEssaiExpansion(string refEssai)
        {
            var essaiADelete = GetEssaiExpansionParRefEssai(refEssai);
            if (essaiADelete != null)
            {
                ListeEssaiExpansionsDb.Remove(essaiADelete);
            }
        }

        // Mise à jour d'un essai
        public void MettreAJourEssaiExpansion(string refEssai, Essai_Expansion nouvelEssai)
        {
            var essaiExpansion = GetEssaiExpansionParRefEssai(refEssai);
            if (essaiExpansion != null)
            {
                // Mise à jour des propriétés de l'essai existant
                essaiExpansion.RefForage = nouvelEssai.RefForage;
                essaiExpansion.RefChantier = nouvelEssai.RefChantier;
                essaiExpansion.DateEssai = nouvelEssai.DateEssai;
                // ... ajouter d'autres propriétés si nécessaire
            }
        }

        public void CloseListeEssaiExpansionsDb()
        {
            // Fermeture de la liste des essais (fermeture de sa fenêtre)
            // MyListeSonde.CloseChantier();

            // Extinction des menus liés au chantier
            // ActivationMenus(false);

            // Effacement de la référence vers le chantier
            MyListeEssaiExpansionSession = null;

            // Nettoyage de l'arborescence
            // TreeViewArbo.Nodes.Clear();
        }

        public void Show()
        {
            MyListeSonde.Show();
        }

        public string GetFichierName()
        {
            return FichierListeEssaiExpansionsDb;
        }

        public void IHaveBeenModified()
        {
            if (!EventsSuspendus)
            {
                HasBeenModified?.Invoke();
                IsSaved = false;
            }
        }
    }
}