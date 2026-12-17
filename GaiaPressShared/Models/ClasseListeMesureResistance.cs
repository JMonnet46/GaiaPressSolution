using System.Collections.Generic;
using GaiaPressShared.Models;

namespace GaiaPressShared.Models
{
    public class MesureResistanceListe
    {
        private List<MesureResistance> _items;

        public List<MesureResistance> ListeMesureResistance
        {
            get => _items;
            set => _items = value;
        }

        // =========================================================
        // Constructeur
        // =========================================================
        public MesureResistanceListe()
        {
            _items = new List<MesureResistance>();
        }
    }
}