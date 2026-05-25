using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Text_Adventure
{
    internal static class Rendering
    {
        public static void HealthPreset()
        {
            Console.ForegroundColor = ConsoleColor.White;
            Console.BackgroundColor = ConsoleColor.Red;
        }
        public static void InputPreset()
        {
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.BackgroundColor = ConsoleColor.Black;
        }
        public static void InfoPreset()
        {
            Console.ForegroundColor = ConsoleColor.DarkYellow;
            Console.BackgroundColor = ConsoleColor.Black;
        }
        public static void OptionPreset()
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.BackgroundColor = ConsoleColor.White;
        }
        public static void Foreground(ConsoleColor color)
        {
            Console.ForegroundColor = color;
        }
        public static void Background(ConsoleColor color)
        {
            Console.BackgroundColor = color;
        }
        public static void RenderHealth(int heartCount)
        {
            HealthPreset();
            //,-.-.
            //`. ,'
            //  `  
            //,-.,
            //`. |
            //  '| 
            if (heartCount > 30)
            {
                for (int i = 0; i < (15); i++)
                {
                    Console.Write(",-.-.   ");
                }
                Console.WriteLine();
                for (int i = 0; i < (15); i++)
                {
                    Console.Write("`. ,'   ");
                }
                Console.WriteLine();
                for (int i = 0; i < (15); i++)
                {
                    Console.Write("  `     ");
                }
                Console.WriteLine();
                RenderHealth(heartCount - 30);
                return;
            }
            bool halfHeart = false;
            if (heartCount % 2 != 0)
            { halfHeart = true; }
            for (int i = 0; i < (heartCount / 2); i++)
            {
                Console.Write(",-.-.   ");
            }
            if (halfHeart) { Console.WriteLine(",-.,  "); }
            else Console.WriteLine();
            for (int i = 0; i < (heartCount / 2); i++)
            {
                Console.Write("`. ,'   ");
            }
            if (halfHeart) { Console.WriteLine("`. |  "); }
            else Console.WriteLine();
            for (int i = 0; i < (heartCount / 2); i++)
            {
                Console.Write("  `     ");
            }
            if (halfHeart) { Console.WriteLine("  '|  "); }
            else Console.WriteLine();
        }
        public static void HealthPotion()
        {
            Console.Clear();
            Foreground(ConsoleColor.Green);
            Console.WriteLine("You feel healthier.");
            ReadKey();
        }
        public static void SanityPotion()
        {
            Console.Clear();
            Foreground(ConsoleColor.Green);
            Console.WriteLine("Your thoughts fade.");
            ReadKey();
        }
        public static void StealthPotion()
        {
            Console.Clear();
            Foreground(ConsoleColor.Green);
            Console.WriteLine("You feel significantly lighter.");
            ReadKey();
        }
        public static void WeaponCarryLimit()
        {
            Console.Clear();
            Foreground(ConsoleColor.Red);
            Console.WriteLine("Cannot pick up more weapons when both hands are full!");
            Console.WriteLine();
            ReadKey();
            Console.Clear();
        }
        public static void ItemCarryLimit()
        {
            Console.Clear();
            Foreground(ConsoleColor.Red);
            Console.WriteLine("Cannot stash more than three items!");
            Console.WriteLine();
            ReadKey();
            Console.Clear();
        }
        public static void ReadKey()
        {
            Foreground(ConsoleColor.Magenta);
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey(true);
        }
        public static void UseItem(List<Tuple<string, ItemChoices>> items, int selected)
        {
            Foreground(ConsoleColor.White);
            Console.WriteLine("Which item whould you like to use?");
            for (int i = 0; i < items.Count; i++)
            {
                if (i == selected)
                {
                    Foreground(ConsoleColor.Green);
                    Background(ConsoleColor.Black);
                    Console.WriteLine(items[i].Item1);
                }
                else
                {
                    Foreground(ConsoleColor.Magenta);
                    Background(ConsoleColor.Black);
                    Console.WriteLine(items[i].Item1);
                }
            }
        }
        public static void UseItemHow(List<Tuple<string, ItemChoices>> items, int selected, string name)
        {
            Foreground(ConsoleColor.White);
            Console.WriteLine($"What would you like to do with {name}?");
            for (int i = 0; i < items.Count; i++)
            {
                if (i == selected)
                {
                    Foreground(ConsoleColor.Green);
                    Background(ConsoleColor.Black);
                    Console.WriteLine(items[i].Item1);
                }
                else
                {
                    Foreground(ConsoleColor.Magenta);
                    Background(ConsoleColor.Black);
                    Console.WriteLine(items[i].Item1);
                }
            }
        }
        public static void LowerSanity(int i)
        {
            Console.WriteLine();
            Foreground(ConsoleColor.DarkRed);
            Console.WriteLine("But the voices get louder...");
            Game.curSanity -= i;
        }
        public static void IncreaseSanity(int i)
        {
            Console.WriteLine();
            Foreground(ConsoleColor.DarkGreen);
            Console.WriteLine("Your breathing slows...");
            Game.curSanity += i;
        }
        public static void CheckTrap(int amount)
        {
            Foreground(ConsoleColor.White);
            Console.Clear();
            if (amount == 0)
            {
                Console.WriteLine("You didn't see any traps...");
                LowerSanity(4);
            }
            else if (amount > 0 && amount < 4)
            {
                Console.WriteLine("You see some iron spikes protruding through the floor...");
                IncreaseSanity(2);
            }
            else if (amount > 3 && amount < 6)
            {
                Console.WriteLine("You arrowheads poking out through slits in the walls, and a tripwire across the floor...");
                IncreaseSanity(2);
            }
            else if (amount > 5 && amount < 9)
            {
                Console.WriteLine("A giant axehead looms precariously above you, threatening to fall as soon as you take a step on the uneven floor...");
                IncreaseSanity(2);
            }
            else if (amount >= 9)
            {
                Console.WriteLine("You notice that the room is full of dynamite and tripwires.");
                IncreaseSanity(2);
            }
            Console.WriteLine();
            RenderHealth(Player.PlayerHp());
            Background(ConsoleColor.Black);
            ReadKey();
        }
        public static void TriggerTrap(int amount)
        {
            if (amount > 0 && amount < 4)
            {
                PlayerHurt("Your foot burns as an iron spike goes through it!", amount);
            }
            else if (amount > 3 && amount < 6)
            {
                PlayerHurt("Arrows fly out from the walls and impale you!", amount);
                LowerSanity(4);
            }
            else  if (amount > 5 && amount < 9)
            {
                PlayerHurt("A massive axe swings down and slices you!", amount);
                LowerSanity(5);
            }
            else if (amount >= 9)
            {
                PlayerHurt("The room bursts into flames from an explosion!", amount);
                LowerSanity(6);
            }
        }
        public static void PlayerHurt(string text, int amount)
        {
            if (amount > Player.PlayerHp())
            {
                amount = Player.PlayerHp();
            }
            Console.Clear();
            Foreground(ConsoleColor.White);
            Console.WriteLine(text);
            Console.WriteLine();
            RenderHealth(Player.PlayerHp());
            Background(ConsoleColor.Black);
            System.Threading.Thread.Sleep(1500);
            Console.Clear();
            for (int i = 0; i < amount; i++)
            {
                Foreground(ConsoleColor.White);
                Console.WriteLine(text);
                Console.WriteLine();
                Player.RemovePlayerHp(1);
                RenderHealth(Player.PlayerHp());
                Background(ConsoleColor.Black);
                if (i == amount - 1)
                {
                    ReadKey();
                    Console.Clear();
                }
                else
                {
                    System.Threading.Thread.Sleep(250);
                    Console.Clear();
                }        
            }
        }
        public static void RenderInventory(int heartcount, string roomName, Sanitys sanity)
        {
            //,-.-.
            //`. ,'
            //  `  
            Background(ConsoleColor.Black);
            Foreground(ConsoleColor.Red);
            Console.WriteLine($",-.-.");
            Console.Write($"`. ,' ");
            Foreground(ConsoleColor.Magenta);
            Console.WriteLine($"X{heartcount}");
            Foreground(ConsoleColor.Red);
            Console.WriteLine($"  `  ");
            InfoPreset();
            Console.Write("Current room = ");
            Foreground(ConsoleColor.Magenta);
            Console.WriteLine(roomName);
            if (Player._playerWeapons.Count == 1)
            {
                Foreground(ConsoleColor.DarkYellow);
                Console.WriteLine("Main hand:");
                WeaponStats(Player._playerWeapons[0]);
                Console.WriteLine();
            }
            else if (Player._playerWeapons.Count == 2)
            {
                BothHandsWeapons(Player._playerWeapons[0], Player._playerWeapons[1]);
                Console.WriteLine();
            }
            if (Player._playerItems.Count != 0)
            {
                Foreground(ConsoleColor.DarkYellow);
                Console.WriteLine("Items:");
                Foreground(ConsoleColor.White);
                foreach (Items item in Player._playerItems)
                {
                    Console.WriteLine(GetPrettyItem(item));
                }
            }
            Foreground(ConsoleColor.White);
            Sanity(sanity);
            Foreground(ConsoleColor.Green);
            if (!Game.inputingCode) { Console.WriteLine("Press 'c' to input a code"); }
        }
        public static string GetPrettyItem(Items item)
        {
            switch (item)
            {
                case Items.HealthPotion:
                    return "Red potion";
                case Items.StealthPotion:
                    return "Purple potion";
                case Items.SanityPotion:
                    return "Pink potion";
                case Items.MasterKey:
                    return "Iron key";
                default:
                    return "haha bleh";
            }
        }
        public static string GetPrettyCombatChoice(CombatChoices choice)
        {
            switch (choice)
            {
                case CombatChoices.HitFist:
                    return "Hit with your bare hand";
                case CombatChoices.UseDagger:
                    return "Slash with your dagger";
                case CombatChoices.UseMace:
                    return "Crush with your mace";
                case CombatChoices.UseAxe:
                    return "Split with your axe";
                case CombatChoices.UseSword:
                    return "Stab with your sword";
                case CombatChoices.UseItem:
                    return "Use an item";
                default:
                    return "haha bleh";
            }
        }
        public static void RenderCodeInput()
        {
            InputPreset();
            Console.Write("Input your code (Use code 'exit' to cancel): ");
        }
        public static void InvalidCode()
        {
            Foreground(ConsoleColor.Red);
            Console.WriteLine("Invalid code. Try again.");
            RenderCodeInput();
        }
        public static void CantAddWeapon()
        {
            Foreground(ConsoleColor.Red);
            Console.WriteLine("Player already has 2 weapons.");
            RenderCodeInput();
        }
        public static void ExitingGame()
        {
            Foreground(ConsoleColor.Red);
            Console.WriteLine("Press any key to exit.");
        }
        public static void Locked()
        {
            Foreground(ConsoleColor.Red);
            Console.WriteLine("This door is locked!");
            ReadKey();
        }
        public static void RenderLoss()
        {
            Foreground(ConsoleColor.Red);
            Console.WriteLine("You have lost!");
            InputPreset();
            Console.WriteLine("Would you like to play again? (y/n)");
        }
        public static void RenderWin()
        {
            Foreground(ConsoleColor.Green);
            Console.WriteLine("You have won!");
            InputPreset();
            Console.WriteLine("Would you like to play again? (y/n)");
        }
        public static void WeaponStats(IWeapons weapon)
        {
            Foreground(ConsoleColor.DarkCyan);
            Console.WriteLine($"-~~{weapon}~~-");
            Foreground(ConsoleColor.Yellow);
            Console.Write($"Max damage  -");
            Foreground(ConsoleColor.Cyan);
            Console.WriteLine($"  {weapon.MaxDamage}");
            Foreground(ConsoleColor.Yellow);
            Console.Write($"Miss chance -");
            Foreground(ConsoleColor.Cyan);
            Console.WriteLine($"  {weapon.WhiffChance}%");
            Foreground(ConsoleColor.Yellow);
            Console.Write($"Crit chance -");
            Foreground(ConsoleColor.Cyan);
            Console.WriteLine($"  {weapon.CritChance}%");
        }
        public static void BothHandsWeapons(IWeapons mainHand, IWeapons offHand)
        {
            Foreground(ConsoleColor.DarkYellow);
            Console.WriteLine($"Main Hand:            Off Hand:");
            Foreground(ConsoleColor.DarkCyan);
            Console.Write($"-~~{mainHand}~~-");
            for (int i = 0; i < 16 - mainHand.ToString().Length; i++)
            {
                Console.Write(' ');
            }
            Console.WriteLine($"-~~{offHand}~~-");
            Foreground(ConsoleColor.Yellow);
            Console.Write($"Max damage  -");
            Foreground(ConsoleColor.Cyan);
            Console.Write($"  {mainHand.MaxDamage}");
            for (int i = 0; i < 6; i++)
            {
                Console.Write(' ');
            }
            Foreground(ConsoleColor.Yellow);
            Console.Write($"Max damage  -");
            Foreground(ConsoleColor.Cyan);
            Console.WriteLine($"  {offHand.MaxDamage}");
            Foreground(ConsoleColor.Yellow);
            Console.Write($"Miss Chance -");
            Foreground(ConsoleColor.Cyan);
            Console.Write($"  {mainHand.WhiffChance}");
            for (int i = 0; i < 5; i++)
            {
                Console.Write(' ');
            }
            Foreground(ConsoleColor.Yellow);
            Console.Write($"Miss Chance -");
            Foreground(ConsoleColor.Cyan);
            Console.WriteLine($"  {offHand.WhiffChance}");
            Foreground(ConsoleColor.Yellow);
            Console.Write($"Crit Chance -");
            Foreground(ConsoleColor.Cyan);
            Console.Write($"  {mainHand.CritChance}");
            for (int i = 0; i < 5; i++)
            {
                Console.Write(' ');
            }
            Foreground(ConsoleColor.Yellow);
            Console.Write($"Crit Chance -");
            Foreground(ConsoleColor.Cyan);
            Console.WriteLine($"  {offHand.CritChance}");
        }
        public static void Combat(List<int[]> enemies, int curTurn)
        {
            Background(ConsoleColor.Black);
            Foreground(ConsoleColor.DarkYellow);
            Console.WriteLine("You are under attack from:");
            Foreground(ConsoleColor.White);
            for (int i = 0; i < enemies.Count; i++)
            {
                Console.WriteLine($"A {(EnemyTypes)enemies[i][0]} with {enemies[i][1]} health");
            }
            Console.WriteLine();
        }
        public static void PlayerTurn(List<CombatChoices> choices, int selectedOption)
        {
            Foreground(ConsoleColor.DarkYellow);
            Console.WriteLine("It is your turn to act, what would you like to do?");
            OptionPreset();
            for (int i = 0; i < choices.Count; i++)
            {
                if (i == selectedOption)
                {
                    Foreground(ConsoleColor.Green);
                    Background(ConsoleColor.Black);
                    Console.WriteLine(GetPrettyCombatChoice(choices[i]));
                }
                else
                {
                    Foreground(ConsoleColor.Magenta);
                    Background(ConsoleColor.Black);
                    Console.WriteLine(GetPrettyCombatChoice(choices[i]));
                }
            }
        }
        public static void Target(List<int[]> enemies, int selected, CombatChoices choice)
        {
            Console.WriteLine();
            Foreground(ConsoleColor.DarkYellow);
            Console.WriteLine($"Which enemy would you like to {GetPrettyCombatChoice(choice)}?");
            for (int i = 0; i < enemies.Count; i++)
            {
                if (i == selected)
                {
                    Foreground(ConsoleColor.Green);
                    Background(ConsoleColor.Black);
                    Console.WriteLine($"The {(EnemyTypes)enemies[i][0]} with {enemies[i][1]} health");
                }
                else
                {
                    Foreground(ConsoleColor.Magenta);
                    Background(ConsoleColor.Black);
                    Console.WriteLine($"The {(EnemyTypes)enemies[i][0]} with {enemies[i][1]} health");
                }
            }
        }
        public static void DealDamage(int damage)
        {
            Console.Clear();
            if (damage > 0)
            {
                Foreground(ConsoleColor.DarkYellow);
                Console.WriteLine($"You hit for {damage} damage.");
                ReadKey();
            }
            else
            {
                Foreground(ConsoleColor.DarkRed);
                Console.WriteLine("You missed :/");
                ReadKey();
            }
        }
        public static void RoomInformation(string text)
        {
            InfoPreset();
            string[] lines = text.Split('/');
            for (int i = 0; i < lines.Length; i++)
            {
                Console.WriteLine(lines[i]);
            }
            Console.WriteLine();
        }
        public static void RoomOptions(int selected, string[] options)
        {
            Foreground(ConsoleColor.White);
            Console.WriteLine("What would you like to do?");
            OptionPreset();
            for (int i = 0; i < options.Length; i++)
            {
                if (i == selected)
                {
                    Foreground(ConsoleColor.Green);
                    Background(ConsoleColor.Black);
                    Console.WriteLine(options[i]);
                }
                else
                {
                    Foreground(ConsoleColor.Magenta);
                    Background(ConsoleColor.Black);
                    Console.WriteLine(options[i]);
                }
            }
        }
        public static void Sanity(Sanitys sanity)
        {
            Foreground(ConsoleColor.DarkYellow);
            Console.Write("Current sanity: ");
            Foreground(ConsoleColor.Magenta);
            switch (sanity)
            {
                case Sanitys.Cheerful:
                    Console.WriteLine(sanity);
                    Foreground(ConsoleColor.White);
                    Console.WriteLine("      ████████████      ");
                    Console.WriteLine("    ██            ██    ");
                    Console.WriteLine("  ██   ██      ██   ██  ");
                    Console.WriteLine("██       ██  ██       ██");
                    Console.WriteLine("██     ██      ██     ██");
                    Console.WriteLine("██                    ██");
                    Console.WriteLine("██   ██████████████   ██");
                    Console.WriteLine("██     ██████████     ██");
                    Console.WriteLine("  ██     ██████     ██  ");
                    Console.WriteLine("    ██            ██    ");
                    Console.WriteLine("      ████████████      ");
                    break;
                case Sanitys.Pleased:
                    Console.WriteLine(sanity);
                    Foreground(ConsoleColor.White);
                    Console.WriteLine("      ████████████      ");
                    Console.WriteLine("    ██            ██    ");
                    Console.WriteLine("  ██                ██  ");
                    Console.WriteLine("██    ██        ██    ██");
                    Console.WriteLine("██                    ██");
                    Console.WriteLine("██                    ██");
                    Console.WriteLine("██   ██          ██   ██");
                    Console.WriteLine("██     ██████████     ██");
                    Console.WriteLine("  ██                ██  ");
                    Console.WriteLine("    ██            ██    ");
                    Console.WriteLine("      ████████████      ");
                    break;
                case Sanitys.Neutral:
                    Console.WriteLine(sanity);
                    Foreground(ConsoleColor.White);
                    Console.WriteLine("      ████████████      ");
                    Console.WriteLine("    ██            ██    ");
                    Console.WriteLine("  ██                ██  ");
                    Console.WriteLine("██    ██        ██    ██");
                    Console.WriteLine("██                    ██");
                    Console.WriteLine("██                    ██");
                    Console.WriteLine("██                    ██");
                    Console.WriteLine("██    ████████████    ██");
                    Console.WriteLine("  ██                ██  ");
                    Console.WriteLine("    ██            ██    ");
                    Console.WriteLine("      ████████████      ");
                    break;
                case Sanitys.Hesitant: 
                    Console.WriteLine(sanity);
                    Foreground(ConsoleColor.White);
                    Console.WriteLine("      ████████████      ");
                    Console.WriteLine("    ██            ██    ");
                    Console.WriteLine("  ██                ██  ");
                    Console.WriteLine("██    ██        ██    ██");
                    Console.WriteLine("██                    ██");
                    Console.WriteLine("██                    ██");
                    Console.WriteLine("██              ███   ██");
                    Console.WriteLine("██        ███████     ██");
                    Console.WriteLine("  ██    ███         ██  ");
                    Console.WriteLine("    ██            ██    ");
                    Console.WriteLine("      ████████████      ");
                    break;
                case Sanitys.Suffering:
                    Console.WriteLine(sanity);
                    Foreground(ConsoleColor.White);
                    Console.WriteLine("      ████████████      ");
                    Console.WriteLine("    ██            ██    ");
                    Console.WriteLine("  ██                ██  ");
                    Console.WriteLine("██    ██        ██    ██");
                    Console.WriteLine("██                    ██");
                    Console.WriteLine("██                    ██");
                    Console.WriteLine("██     ██████████     ██");
                    Console.WriteLine("██    ███      ███    ██");
                    Console.WriteLine("  ██                ██  ");
                    Console.WriteLine("    ██            ██    ");
                    Console.WriteLine("      ████████████      ");
                    break;
                case Sanitys.Insane:
                    Random rnd = new Random();
                    string text = "asFG4#vhJ*^&96ajOLK;AAAAAAAAAAAAAAAAAAAAAAAAAAAAAAA---";
                    for (int i = 0; i < text.Length; i++)
                    {
                        Foreground((ConsoleColor)rnd.Next(1, 16));
                        Console.Write(text.ElementAt(i));
                    }
                    Console.WriteLine();
                    Foreground(ConsoleColor.White);
                    Console.WriteLine("      ████████████      ");
                    Console.WriteLine("    ██            ██    ");
                    Console.WriteLine("  ██                ██  ");
                    Console.Write("██    ██       ");
                    Foreground(ConsoleColor.DarkRed);
                    Console.Write("█");
                    Foreground(ConsoleColor.White);
                    Console.WriteLine("██    ██");
                    Console.Write("██   ");
                    Foreground(ConsoleColor.DarkRed);
                    Console.Write("███       ██     ");
                    Foreground(ConsoleColor.White);
                    Console.WriteLine("██");
                    Console.Write("██    ");
                    Foreground(ConsoleColor.DarkRed);
                    Console.Write(" ██       ███   ");
                    Foreground(ConsoleColor.White);
                    Console.WriteLine("██");
                    Console.Write("██");
                    Foreground(ConsoleColor.DarkRed);
                    Console.Write("    ███");
                    Foreground(ConsoleColor.White);
                    Console.Write("███████");
                    Foreground(ConsoleColor.DarkRed);
                    Console.Write("███   ");
                    Foreground(ConsoleColor.White);
                    Console.WriteLine("██");
                    Console.Write("██    ██");
                    Foreground(ConsoleColor.DarkRed);
                    Console.Write("███");
                    Foreground(ConsoleColor.White);
                    Console.Write("████");
                    Foreground(ConsoleColor.DarkRed);
                    Console.Write("███");
                    Foreground(ConsoleColor.White);
                    Console.WriteLine("█   ██");
                    Console.Write("  ██    ");
                    Foreground(ConsoleColor.DarkRed);
                    Console.Write("██     ██   ");
                    Foreground(ConsoleColor.White);
                    Console.WriteLine("██  ");
                    Console.Write("    ██   ");
                    Foreground(ConsoleColor.DarkRed);
                    Console.Write("██   █   ");
                    Foreground(ConsoleColor.White);
                    Console.WriteLine("██    ");
                    Console.WriteLine("      ████████████      ");
                    break;
            }
        }
    }
}