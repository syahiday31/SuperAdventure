using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Engine
{
    public class Weapon : Item
    {
        public string MinimumDamage { get; set; }
        public string MaximumDamage { get; set; }

        public Weapon (int id, string name, string namePlural, string minimumDamage, string maximumDamage) : base(id, name, namePlural)
        {
            MinimumDamage = minimumDamage;
            MaximumDamage = maximumDamage;
        }
    }
}
