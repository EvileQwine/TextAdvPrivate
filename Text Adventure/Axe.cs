using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Text_Adventure
{
    internal class Axe : IWeapons
    {
        int whiffChance = 30;
        int critChance = 40;
        int maxDamage = 7;
        public int WhiffChance
        {
            get
            {
                return whiffChance;
            }
            set
            {
                whiffChance = value;
            }
        }
        public int CritChance
        {
            get
            {
                return critChance;
            }
            set
            {
                critChance = value;
            }
        }
        public int MaxDamage
        {
            get
            {
                return maxDamage;
            }
            set
            {
                maxDamage = value;
            }
        }
        public override string ToString()
        {
            return "Axe";
        }
    }
}
