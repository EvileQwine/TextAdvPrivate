using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Text_Adventure
{
    internal class EnterCode
    {
        public static void Input()
        {
            string input;
            bool okay = false;
            bool valid;
            int i = 0;
            while (!okay)
            {
                valid = true;
                input = Console.ReadLine();
                string[] arguments = input.Split(' ');
                try 
                {
                    i = Convert.ToInt32(arguments[1]);
                }
                catch
                {
                    if (arguments.Length == 1)
                    {
                        i = 1;
                    }
                    else arguments[0] = "-";
                }
                switch (arguments[0])
                {
                    case "AddHealth":
                        Player.AddPlayerHp(i);
                        break;
                    case "RemoveHealth":
                        Player.RemovePlayerHp(i);
                        break;
                    case "AddSanity":
                        Rendering.IncreaseSanity(i);
                        break;
                    case "RemoveSanity":
                        Rendering.LowerSanity(i);
                        break;
                    case "mace":
                        if (Player._playerWeapons.Count != 2)
                        {
                            Player.AddPlayerWeapon(new Mace());
                        }
                        else
                        {
                            valid = false;
                            Rendering.CantAddWeapon();
                        }
                        break;
                    case "axe":
                        if (Player._playerWeapons.Count != 2)
                        {
                            Player.AddPlayerWeapon(new Axe());
                        }
                        else
                        {
                            valid = false;
                            Rendering.CantAddWeapon();
                        }
                        break;
                    case "room":
                        Game.curRoom = i;
                        break;
                    case "GiveItem":
                        if (Player._playerItems.Count < 3)
                        {
                            if (i >= 0 && i <= 3)
                            {
                                Player._playerItems.Add((Items)i);
                            }
                            else { valid = false; }
                        }
                        else { Rendering.ItemCarryLimit(); }
                        break;
                    case "exit":
                        break;
                    default:
                        valid = false;
                        Rendering.InvalidCode();
                        break;
                }
                if (valid)
                { okay = true; }
            }
            Game.inputingCode = false;
        }//closes Input
    }
}