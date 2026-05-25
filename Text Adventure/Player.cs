using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Text_Adventure
{
    public static class Player
    {
        static int curPlayerHp = 10;
        public static List<IWeapons> _playerWeapons = new List<IWeapons>();
        public static List<Items> _playerItems = new List<Items>();
        public static bool isSeaky = false;
        public static int PlayerHp()
        {
            return curPlayerHp;
        }
        public static void SetPlayerHealth(int amount)
        {
            curPlayerHp = amount;
        }
        public static void AddPlayerHp(int amount)
        {
            curPlayerHp += amount;
        }
        public static void RemovePlayerHp(int amount)
        {
            curPlayerHp -= amount;
        }
        public static void AddPlayerWeapon(IWeapons weapon)
        {
            _playerWeapons.Add(weapon);
        }
        public static bool HasKey()
        {
            for (int i = 0; i < _playerItems.Count; i++)
            {
                if (_playerItems[i] == Items.MasterKey)
                {
                    return true;
                }
            }
            return false;
        }
        public static void ResetPlayer()
        {
            curPlayerHp = 10;
            Game.curRoom = 0;
            Game.curSanity = 21;
            _playerWeapons.Clear();
            _playerItems.Clear();
            isSeaky = false;
        }
    }
}
