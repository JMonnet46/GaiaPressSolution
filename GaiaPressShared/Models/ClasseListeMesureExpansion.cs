using System.Collections.Generic;
using GaiaPressShared.Models;

namespace GaiaPressShared.Models
{
    public class MesureExpansionListe
    {
        public List<MesureExpansion> ListeMesureExpansion { get; set; } = new List<MesureExpansion>();

        private List<MesureExpansion> _items;

        // =========================================================
        // Constructeur
        //==========================================================
        public MesureExpansionListe()
        {
            _items = new List<MesureExpansion>();
        }
    }
}