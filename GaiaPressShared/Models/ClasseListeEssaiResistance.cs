using System;
using System.Collections;
using System.Collections.Generic;
using GaiaPressShared.Services;

namespace GaiaPressShared.Models
{
    public class EssaiResistanceListe : ICollection<Essai_Resistance>
    {
        // Propriétés de la liste
        private List<Essai_Resistance> _items = new List<Essai_Resistance>();
        public event EventHandler HasBeenModified;

        // Implémentation de ICollection<Essai_Resistance>
        public int Count => _items.Count;
        public bool IsReadOnly => false;

        // Indexeur
        public Essai_Resistance this[int index]
        {
            get => _items[index];
            set => _items[index] = value;
        }

        // ====================================================================================
        // Méthodes de ICollection<Essai_Resistance>
        // ====================================================================================

        public void Add(Essai_Resistance item)
        {
            _items.Add(item);
            HasBeenModified?.Invoke(this, EventArgs.Empty);
        }

        public void Clear()
        {
            _items.Clear();
            HasBeenModified?.Invoke(this, EventArgs.Empty);
        }

        public bool Contains(Essai_Resistance item)
        {
            return _items.Contains(item);
        }

        public void CopyTo(Essai_Resistance[] array, int arrayIndex)
        {
            _items.CopyTo(array, arrayIndex);
        }

        public bool Remove(Essai_Resistance item)
        {
            bool result = _items.Remove(item);
            if (result)
            {
                HasBeenModified?.Invoke(this, EventArgs.Empty);
            }
            return result;
        }

        public IEnumerator<Essai_Resistance> GetEnumerator()
        {
            return _items.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return _items.GetEnumerator();
        }

        // ====================================================================================
        // Méthodes spécifiques à la gestion des essais de résistance
        // ====================================================================================

        public void AddResistance(Essai_Resistance essaiResistance)
        {
            _items.Add(essaiResistance);
        }

        public Essai_Resistance GetEssaiResistance(string refEssai)
        {
            foreach (var essai in _items)
            {
                if (essai.GetRefEssai() == refEssai)
                {
                    return essai;
                }
            }
            return null;
        }

        public Essai_Resistance GetEssaiResistanceParRefEssai(string refEssai)
        {
            foreach (var essai in _items)
            {
                if (essai.GetRefEssai() == refEssai)
                {
                    return essai;
                }
            }
            return null;
        }

        public Essai_Resistance GetEssaiResistanceParRefSonde(string refSonde, int rang)
        {
            int i = 0;
            foreach (var essai in _items)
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
        public void DeleteEssaiResistance(string refEssai)
        {
            var essaiADelete = GetEssaiResistance(refEssai);
            if (essaiADelete != null)
            {
                Remove(essaiADelete);
            }
        }

        // Mise à jour d'un essai
        public void MettreAJourEssaiResistance(string refEssai, Essai_Resistance nouvelEssai)
        {
            var essaiResistance = GetEssaiResistance(refEssai);
            if (essaiResistance != null)
            {
                // Mise à jour des propriétés de l'essai existant
                // Exemple : essaiResistance.RefForage = nouvelEssai.RefForage;
                // À adapter selon les propriétés réelles de EssaiResistance
            }
        }

        // Fermeture et nettoyage
        public void CloseListResistance()
        {
            _items.Clear();
        }

        public string GetFichierName()
        {
            // À implémenter selon vos besoins
            return string.Empty;
        }

        public void IHaveBeenModified()
        {
            HasBeenModified?.Invoke(this, EventArgs.Empty);
        }
    }
}