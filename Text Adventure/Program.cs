using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Text_Adventure
{
    public enum RoomContents
    {
        None,
        Weapon,
        Item,
        Enemy
    }
    public enum WeaponTypes
    {
        Mace,
        Axe,
        Sword,
        Dagger
    }
    public enum Items
    {
        HealthPotion,
        StealthPotion,
        SanityPotion,
        MasterKey,
    }
    public enum EnemyTypes
    {
        Skeleton,
        Goblin,
        Ghost,
        Cultist
    }
    enum ItemChoices
    {
        Item,
        Weapon,
        UseItem,
        DropItem,
        Nevermind,
    }
    enum CombatChoices
    {
        UseItem,
        UseMace,
        UseAxe,
        UseSword,
        UseDagger,
        HitFist,
    }
    public enum Choices
    {
        ProceedTo,
        CheckTraps,
        AddWeapon,
        AddItem,
        UseItem,
        LockedProceedTo,
        Win,
    }
    public enum Sanitys
    {
        Cheerful,
        Pleased,
        Neutral,
        Hesitant,
        Suffering,
        Insane,
        /*
         * >40
         * 31-40
         * 21-30
         * 11-20
         * 1-10
         * >=0
         */
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("Would you like a tutorial? (y/n)");
            bool okay = false;
            while (!okay)
            {
                ConsoleKeyInfo key = Console.ReadKey(true);
                char pressed = (key.KeyChar);
                if (pressed == 'y')
                {
                    okay = true;
                    Tutorial.StartTutorial();
                }
                else if (pressed == 'n')
                {
                    okay = true;
                }
            }
            Game.GameLoop();
            Console.ReadKey(true);
        }
    }
    /* TO DO LIST
     * make definitive edition
     */
}
