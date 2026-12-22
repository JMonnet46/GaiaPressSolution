using System;
using System.Collections;
using System.Collections.Generic;
using GaiaPressShared.Services;

namespace GaiaPressShared.Models
{
    public class EssaiResistanceListe : ICollection<EssaiResistance>
    {
        // Propriétés de la liste
        private List<EssaiResistance> _items = new List<EssaiResistance>();
        public event EventHandler HasBeenModified;

        // Implémentation de ICollection<EssaiResistance>
        public int Count => _items.Count;
        public bool IsReadOnly => false;

        // Indexeur
        public EssaiResistance this[int index]
        {
            get => _items[index];
            set => _items[index] = value;
        }

        // ====================================================================================
        // Méthodes de ICollection<EssaiResistance>
        // ====================================================================================

        public void Add(EssaiResistance item)
        {
            _items.Add(item);
            HasBeenModified?.Invoke(this, EventArgs.Empty);
        }

        public void Clear()
        {
            _items.Clear();
            HasBeenModified?.Invoke(this, EventArgs.Empty);
        }

        public bool Contains(EssaiResistance item)
        {
            return _items.Contains(item);
        }

        public void CopyTo(EssaiResistance[] array, int arrayIndex)
        {
            _items.CopyTo(array, arrayIndex);
        }

        public bool Remove(EssaiResistance item)
        {
            bool result = _items.Remove(item);
            if (result)
            {
                HasBeenModified?.Invoke(this, EventArgs.Empty);
            }
            return result;
        }

        public IEnumerator<EssaiResistance> GetEnumerator()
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

        public void AddResistance(EssaiResistance essaiResistance)
        {
            _items.Add(essaiResistance);
        }

        public EssaiResistance GetEssaiResistance(string refEssai)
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

        public EssaiResistance GetEssaiResistanceParRefEssai(string refEssai)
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

        public EssaiResistance GetEssaiResistanceParRefSonde(string refSonde, int rang)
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
        public void MettreAJourEssaiResistance(string refEssai, EssaiResistance nouvelEssai)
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