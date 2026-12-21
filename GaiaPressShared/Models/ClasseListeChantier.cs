using System.Collections.Generic;
using GaiaPressShared.Services;

namespace GaiaPressShared.Models
{
    public class ChantierListe
    {
        public List<UnChantier> ListeChantierSession { get; set; } = new List<UnChantier>();

        // Constructeur
        public ChantierListe()
        {
            // Initialisation déjà faite par la déclaration de la propriété
        }

        // Méthode pour déclarer un Chantier
        public UnChantier MyChantier { get; set; }

        // Méthode pour vérifier l'unicité d'une référence de chantier
        public bool IsRefChantierUnique(string refChantier)
        {
            bool unique = true;
            int i = 0;

            // Vérification de l'unicité de la référence
            while (i < ListeChantierSession.Count && unique)
            {
                unique = (ListeChantierSession[i].RefChantier != refChantier);
                if (unique) break;
                i++;
            }

            if (MyChantier == null)
            {
                MyChantier = new UnChantier();
            }

            if (unique && i < ListeChantierSession.Count)
            {
                MyChantier = ListeChantierSession[i];
            }

            return unique;
        }
    }
}