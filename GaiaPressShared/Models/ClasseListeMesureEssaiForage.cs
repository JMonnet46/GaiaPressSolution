using System.Collections.Generic;
using GaiaPressShared.Models;

namespace GaiaPressShared.Models
{
    public class MesureEssaiForageListe
    {
        public List<MesureEssaiForage> ListeMesureEssaiForageSession { get; set; } = new List<MesureEssaiForage>();
        public string RefEssai { get; set; }
        public virtual Essai_Forage Essai { get; set; }

        private List<MesureEssaiForage> _items;

        // =========================================================
        // Constructeur
        //==========================================================
        public MesureEssaiForageListe()
        {
            _items = new List<MesureEssaiForage>();
        }
    }
}