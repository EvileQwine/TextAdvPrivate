using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Text_Adventure
{
    public interface IWeapons
    {
        //whiff chance
        //crit chance
        //max damage
        int WhiffChance{ get; set; }
        int CritChance {  get; set; }
        int MaxDamage { get; set; }
    }
}
