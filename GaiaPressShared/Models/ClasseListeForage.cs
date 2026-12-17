using System.Collections.Generic;
using System.Linq;
using GaiaPressShared.Data;
using GaiaPressShared.Models;

namespace GaiaPressShared.Models
{
    /// <summary>
    /// Classe dédiée à la gestion d'une liste de forages en mémoire
    /// </summary>
    public class ForageListe
    {
        /// <summary>
        /// Liste des forages en session (en mémoire)
        /// </summary>
        public List<UnForage> LesForagesDbSession { get; set; } = new List<UnForage>();

        public ForageListe()
        {
        }

        /// <summary>
        /// Charge tous les forages depuis la base de données
        /// </summary>
        public void LoadForages(GaiaPress_Db_Context context)
        {
            LesForagesDbSession = context.ForagesDb.ToList();
        }

        /// <summary>
        /// Ajoute un nouveau forage à la liste et à la base de données
        /// </summary>
        public void AddForage(UnForage forage, GaiaPress_Db_Context context)
        {
            context.ForagesDb.Add(forage);
            context.SaveChanges();

            LesForagesDbSession.Add(forage);
        }

        public bool IsRefForageUnique(string refForage, GaiaPress_Db_Context context)
        {
            return !context.ForagesDb.Any(f => f.RefForage == refForage);
        }

        /// <summary>
        /// Met à jour un forage existant dans la liste et en base de données
        /// </summary>
        public void UpdateForage(UnForage forageToUpdate, GaiaPress_Db_Context context)
        {
            var existingForage = LesForagesDbSession.FirstOrDefault(
                f => f.RefForage == forageToUpdate.RefForage
            );

            if (existingForage != null)
            {
                context.Entry(existingForage).CurrentValues.SetValues(forageToUpdate);
                context.SaveChanges();
            }
            else
            {
                AddForage(forageToUpdate, context);
            }
        }

        /// <summary>
        /// Supprime un forage de la liste et de la base de données
        /// </summary>
        public void DeleteForage(string refForage, GaiaPress_Db_Context context)
        {
            var forageToDelete = LesForagesDbSession.FirstOrDefault(
                f => f.RefForage == refForage
            );

            if (forageToDelete != null)
            {
                LesForagesDbSession.Remove(forageToDelete);
                // ✅ Correction : Utilisation de ForagesDb
                context.ForagesDb.Remove(forageToDelete);
                context.SaveChanges();
            }
        }

        /// <summary>
        /// Recherche un forage par sa référence
        /// </summary>
        public UnForage GetForageByRef(string refForage)
        {
            return LesForagesDbSession.FirstOrDefault(
                f => f.RefForage == refForage
            );
        }
    }
}