using System;
using System.Collections.Generic;
using System.Linq;
using GaiaPressShared.Data;
using GaiaPressShared.Models;

namespace GaiaPressShared.Models
{
    public class EssaiForageListe
    {
        // Propriétés de la liste
        public List<Essai_Forage> ListeEssaiForageSession { get; set; }

        // Méthode pour charger les essais depuis la base de données
        public List<Essai_Forage> LoadEssaiForage(GaiaPress_Db_Context context)
        {
            ListeEssaiForageSession = context.ListeEssaiForageDb.ToList();
            return ListeEssaiForageSession;
        }

        public string FichierListeEssaiExpansionsDb { get; set; }
        public bool EventsSuspendus { get; set; }
        public bool IsSaved { get; set; }

        public event Action HasBeenModified;

        public EssaiForageListe()
        {
            ListeEssaiForageSession = new List<Essai_Forage>();
        }

        // Gestion des essais de forage
        public bool AddEssai(GaiaPress_Db_Context context, Essai_Forage essai)
        {
            try
            {
                context.ListeEssaiForageDb.Add(essai);
                context.SaveChanges();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public Essai_Forage GetEssaiForageByRef(GaiaPress_Db_Context context, string refEssai)
        {
            return context.ListeEssaiForageDb.FirstOrDefault(e => e.RefEssai == refEssai);
        }

        public int GetEssaiCount()
        {
            return ListeEssaiForageSession.Count;
        }

        // Suppression d'un essai par référence
        public void DeleteEssaiForage(GaiaPress_Db_Context context, string refEssai)
        {
            var essaiADelete = GetEssaiForageByRef(context, refEssai);
            if (essaiADelete != null)
            {
                ListeEssaiForageSession.Remove(essaiADelete);
            }
        }

        // Méthode pour modifier un essai
        public bool ModifyEssaiForage(GaiaPress_Db_Context context, Essai_Forage essai)
        {
            try
            {
                context.ListeEssaiForageDb.Update(essai);
                context.SaveChanges();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public void CloseListeEssaiForage()
        {
            // Fermeture de la liste des essais (fermeture de sa fenêtre)
            // MyListeSonde.CloseChantier();

            // Extinction des menus liés au chantier
            // ActivationMenus(false);

            // Effacement de la référence vers le chantier
            ListeEssaiForageSession = null;

            // Nettoyage de l'arborescence
            // TreeViewArbo.Nodes.Clear();
        }

        public bool IsRefEssaiUnique(string refEssai)
        {
            return !ListeEssaiForageSession.Any(essai => essai.RefEssai == refEssai);
        }

        public bool IsNomEssaiUnique(string NomEssai)
        {
            bool unique = true;
            int i = 0;

            while (i < ListeEssaiForageSession.Count && unique)
            {
                unique = (ListeEssaiForageSession[i].NomEssai != NomEssai);
                i++;
            }

            return unique;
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