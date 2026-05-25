using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Text_Adventure
{
    internal class Fist : IWeapons
    {
        int whiffChance = 50;
        int critChance = 10;
        int maxDamage = 3;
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
            return "Fist";
        }
    }
}
