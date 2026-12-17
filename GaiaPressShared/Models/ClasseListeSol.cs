using System;
using System.Collections.Generic;
using GaiaPressShared.Models;
using GaiaPressShared.Data;

namespace GaiaPressShared.Models
{
    public class SolListe
    {
        // Instance partagée du gestionnaire de sols
        public static SolListe MyListeSol { get; set; }

        // Indicateur d'initialisation
        private static bool IsInitializingSols = false;
        public List<Sol> ListeSol { get; set; } = new List<Sol>();
        public string FichierListeSol { get; set; }
        public bool EventsSuspendus { get; set; }
        public bool IsSaved { get; set; }

        public event Action HasBeenModified;

        // ================================================================================
        // Gestion de List Sols
        // ================================================================================
        // Add un Sol
        public void AddSol(Sol soil)
        {
            ListeSol.Add(soil);
            // Lier le forage au Chantier (si nécessaire)
            // Myforage.RefSol = soil.RefSol;
        }

        public Sol GetSol(string refSol)
        {
            foreach (var s in ListeSol)
            {
                if (s.RefSol == refSol)
                {
                    return s;
                }
            }
            return null;
        }

        // Delete un Sol par référence
        public void DeleteSol(string refSol)
        {
            var solToDelete = GetSol(refSol);
            if (solToDelete != null)
            {
                ListeSol.Remove(solToDelete);
            }
        }

        // Mettre à jour un Sol
        public void MettreAJourSol(string refSol, string nouveauNom, string nouvelleDate)
        {
            var sol = GetSol(refSol);
            if (sol != null)
            {
                sol.nomSol = nouveauNom;
                // sol.dateEssai = nouvelleDate; // À décommenter si nécessaire
            }
        }

        public static void InitializeListeSol()
        {
            if (IsInitializingSols) return;

            IsInitializingSols = true;

            try
            {
                MyListeSol ??= new SolListe();
            }
            finally
            {
                IsInitializingSols = false;
            }
        }

        public void Show()
        {
            throw new NotSupportedException("L'affichage des sols doit être pris en charge par l'interface utilisateur.");
        }

        public void CloseListeSol()
        {
            MyListeSol = null;
        }

        public void MaskListeSol()
        {
            MyListeSol?.CloseListeSol();
        }

        public string GetFichierName()
        {
            return FichierListeSol;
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