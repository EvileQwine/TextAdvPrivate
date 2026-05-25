using Microsoft.SqlServer.Server;
using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Dynamic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Text_Adventure
{
    internal class Game
    {
        public static bool inputingCode = false;
        enum GameState
        {
            Cleared,
            Inventory,
            Quitting
        }
        static GameState gameState = GameState.Cleared;
        public enum InputResults
        {
            Add, Subtract, Fulfill,
        }
        static List<Tuple<Choices, int>> rawOptions = new List<Tuple<Choices, int>>();
        public static int curRoom = 0;
        static int selectedItem;
        public static int curSanity = 21;
        public static Sanitys GetSanity()
        {
            if (curSanity <= 0)
            {
                return Sanitys.Insane;
            }
            else if (curSanity >= 1 && curSanity <= 10)
            {
                return Sanitys.Suffering;
            }
            else if (curSanity >= 11 && curSanity <= 20)
            {
                return Sanitys.Hesitant;
            }
            else if (curSanity >= 21 && curSanity <= 30)
            {
                return Sanitys.Neutral;
            }
            else if(curSanity >= 31 && curSanity <= 40)
            {
                return Sanitys.Pleased;
            }
            else
            {
                return Sanitys.Cheerful;
            }
        }
        public static void End(bool good)
        {
            gameState = GameState.Quitting;
            Console.Clear();
            if (!good)
            {
                Rendering.RenderLoss();
            }
            else
            {
                Rendering.RenderWin();
            }
            bool okay = false;
            while (!okay)
            {
                ConsoleKeyInfo key = Console.ReadKey(true);
                char pressed = (key.KeyChar);
                if (pressed == 'y')
                {
                    okay = true;
                    gameState = GameState.Cleared;
                    Player.ResetPlayer();
                    Console.Clear();
                    GameLoop();
                }
                else if (pressed == 'n')
                {
                    okay = true;
                    Rendering.ExitingGame();
                    Console.ReadKey(true);
                }
            }
        }
        public static void GameLoop()
        {
            Console.WriteLine("Building rooms! Be patient...");
            List<Room> rooms = RoomBuilder();
            Console.Clear();

            bool okay = false;
            int selectedOption = 0;

            while (gameState != GameState.Quitting)
            {
                if (Player.PlayerHp() <= 0)
                {
                    rooms.Clear();
                    End(false);
                    return;
                }
                if (gameState == GameState.Cleared)
                {
                    if (!rooms[curRoom].HasEnemy())
                    {
                        Rendering.RenderHealth(Player.PlayerHp());
                        Rendering.RoomInformation(rooms[curRoom].GetInformation());
                        rawOptions.Clear();
                        for (int i = 0; i < rooms[curRoom].GetOptions().Count; i++)
                        {
                            rawOptions.Add(rooms[curRoom].GetOneOption(i));
                        }
                        string[] prettyOptions = OptionBuilder(rooms[curRoom], selectedOption);
                        Rendering.RoomOptions(selectedOption, prettyOptions);
                        switch (TakeInput(selectedOption, prettyOptions.Length))
                        {
                            case InputResults.Add:
                                selectedOption++;
                                break;
                            case InputResults.Subtract:
                                selectedOption--;
                                break;
                            case InputResults.Fulfill:
                                OptionGranter(rawOptions[selectedOption].Item1, rawOptions[selectedOption].Item2, rooms[curRoom]);
                                selectedOption = 0;
                                break;
                        }
                        Console.Clear();
                    }
                    else
                    {
                        StartCombat(rooms[curRoom]);
                    }
                }
                if (gameState == GameState.Inventory && !inputingCode)
                {
                    Rendering.InputPreset();
                    Rendering.RenderInventory(Player.PlayerHp(), rooms[curRoom].GetName(), GetSanity());
                    okay = false;
                    while (!okay)
                    {
                        ConsoleKey pressed = Console.ReadKey(true).Key;
                        if (pressed == ConsoleKey.I)
                        {
                            okay = true;
                            selectedOption = 0;
                            gameState = GameState.Cleared;
                        }
                        else if (pressed == ConsoleKey.C)
                        {
                            inputingCode = true;
                            Rendering.RenderCodeInput();
                            EnterCode.Input();
                            okay = true;
                        }
                    }
                    Console.Clear();
                }
            }//closes while playing
        }//closes game loop
        public static InputResults TakeInput(int current, int amount)
        {
            bool okay = false;
            while (!okay)
            {
                ConsoleKey pressed = Console.ReadKey(true).Key;
                if (pressed == ConsoleKey.I)
                {
                    okay = true;
                    Rendering.InputPreset();
                    gameState = GameState.Inventory;
                    break;
                }
                else if (pressed == ConsoleKey.S || pressed == ConsoleKey.DownArrow)
                {
                    if (current < (amount - 1))
                    {
                        okay = true;
                        return InputResults.Add;
                    }
                }
                else if (pressed == ConsoleKey.W || pressed == ConsoleKey.UpArrow)
                {
                    if (current != 0)
                    {
                        okay = true;
                        return InputResults.Subtract;
                    }
                }
                else if (pressed == ConsoleKey.Spacebar || pressed == ConsoleKey.Enter)
                {
                    okay = true;
                    return InputResults.Fulfill;
                }
            }
            return 0;
        }
        public static List<Room> RoomBuilder()
        {
            List<Room> rooms = new List<Room>();
            rooms.Add(new Room("Start", "You wake up in a mysterious place/Your memory has gone, aswell as anything in your pockets/A terribly ominous feeling befalls you", "Move forward/Open the cabinet", 0));
            rooms.Add(new Room("Hallway", "You have found yourself within a long corridor/At the end of this corridor you see a door/The other, the room you woke up in/By your feet there is an axe", "Head down the corridor/Head back to start", 0));
            rooms.Add(new Room("Staircase", "Before you stands a dark, creaky staircase/These stairs connect to three different doors;/A first level, a second level, and a third level/The hallway you entered from connects to the middle level", "Exit at the bottom level/Exit at the middle level/Exit at the top level", 1));
            rooms.Add(new Room("Basement", "At the bottom of the stairs there is a basement/The gray walls are splattered with mold and dust/You see a puddle of green water on the floor/Across the room you see a bared-off prison cell", "Go deeper into the dungeon/Head back to the staircase", 0));
            rooms.Add(new Room("Attic", "The top of the staircase led to an attic/Dust fills your airways making it harder to breathe/The light of the torches downstairs can't reach you anymore, so you can barely see", "Go through the trapdoor you noticed/Head back down the stairs", 4));
            rooms.Add(new Room("Closet", "You pull open the doors to reveal a storage cabinet/The dusty shelves have spaces for a couple potions", "Close the cabinet doors", 0));
            rooms.Add(new Room("Dungeon", "After your fight you get a chance to really look at the room/It's damp and gloomy, a horrible place/But it might help you get where you need to go", "Proceed back through the basement", 4));
            rooms.Add(new Room("Tunnel", "A tight, damp tunnel closes in on all sides/You barely have enough space to crawl or turn around/But there is a light at the far end", "Head towards the light/Double back", 0));
            rooms.Add(new Room("Balcony", "You have made it to a balcony, overlooking a large garden/The night air is crisp and calming/The garden seems like the last thing hindering your freedom","Head back into the tunnel/Jump down", 3));
            rooms.Add(new Room("Garden", "You did it!/The final enemy is dead/And the gates ahead of you are unlocked","Open the gates and win!", 0));
            

            rooms[5].AddItem(Tuple.Create(RoomContents.Item, 0));
            rooms[5].AddItem(Tuple.Create(RoomContents.Item, 2));
            rooms[1].AddItem(Tuple.Create(RoomContents.Weapon, 1));
            rooms[6].AddItem(Tuple.Create(RoomContents.Enemy, 1));
            rooms[6].AddItem(Tuple.Create(RoomContents.Item, 3));
            rooms[7].AddItem(Tuple.Create(RoomContents.Item, 0));
            rooms[9].AddItem(Tuple.Create(RoomContents.Enemy, 0));

            rooms[0].AddOption(Tuple.Create(Choices.ProceedTo, 1));
            rooms[0].AddOption(Tuple.Create(Choices.ProceedTo, 5));

            rooms[1].AddOption(Tuple.Create(Choices.ProceedTo, 2));
            rooms[1].AddOption(Tuple.Create(Choices.ProceedTo, 0));

            rooms[2].AddOption(Tuple.Create(Choices.ProceedTo, 3));
            rooms[2].AddOption(Tuple.Create(Choices.ProceedTo, 1));
            rooms[2].AddOption(Tuple.Create(Choices.ProceedTo, 4));

            rooms[3].AddOption(Tuple.Create(Choices.ProceedTo, 6));
            rooms[3].AddOption(Tuple.Create(Choices.ProceedTo, 2));

            rooms[4].AddOption(Tuple.Create(Choices.LockedProceedTo, 7));
            rooms[4].AddOption(Tuple.Create(Choices.ProceedTo, 2));

            rooms[5].AddOption(Tuple.Create(Choices.ProceedTo, 0));

            rooms[6].AddOption(Tuple.Create(Choices.ProceedTo, 3));

            rooms[7].AddOption(Tuple.Create(Choices.ProceedTo, 8));
            rooms[7].AddOption(Tuple.Create(Choices.ProceedTo, 4));

            rooms[8].AddOption(Tuple.Create(Choices.ProceedTo, 7));
            rooms[8].AddOption(Tuple.Create(Choices.ProceedTo, 9));

            rooms[9].AddOption(Tuple.Create(Choices.Win, 0));

            return rooms;
        }
        static string[] OptionBuilder(Room curRoom, int selectedOption)
        {
            int length;
            string uncut = curRoom.GetPrettyOptions();
            if (!curRoom.Explored)
            {
                uncut += "/Check for traps";
                rawOptions.Add(Tuple.Create(Choices.CheckTraps, 0));
            }
            if (Player._playerWeapons.Count != 0 || Player._playerItems.Count != 0)
            {
                uncut += "/Use an item";
                rawOptions.Add(Tuple.Create(Choices.UseItem, 0));
            }
            length = rawOptions.Count;
            for (int i = 0; i < curRoom.GetItem().Count; i++)
            {
                switch (curRoom.GetItem()[i].Item1)
                {
                    case RoomContents.None:
                        break;
                    case RoomContents.Item:
                        uncut += $"/Pick up {Rendering.GetPrettyItem((Items)curRoom.GetItem()[i].Item2)}";
                        rawOptions.Add(Tuple.Create(Choices.AddItem, curRoom.GetItem()[i].Item2));
                        break;
                    case RoomContents.Weapon:
                        uncut += $"/Pick up the {(WeaponTypes)curRoom.GetItem()[i].Item2}";
                        rawOptions.Add(Tuple.Create(Choices.AddWeapon, curRoom.GetItem()[i].Item2));
                        break;
                }
            }
            if (rawOptions[selectedOption].Item1 == Choices.AddWeapon || rawOptions[selectedOption].Item1 == Choices.AddItem)
            {
                selectedItem = selectedOption - length;
            }
            string[] prettyOptions = uncut.Split('/');
            return prettyOptions;
        }
        static void OptionGranter(Choices choice, int parameter, Room curRoom)
        {
            switch (choice)
            {
                case Choices.ProceedTo:
                    if (!curRoom.Explored && curRoom.Traps > 0)
                    {
                        if (Player.isSeaky)
                        {
                            Rendering.CheckTrap(curRoom.Traps);
                        }
                        else
                        {
                            Rendering.TriggerTrap(curRoom.Traps);
                        }  
                    }
                    curRoom.Explored = true;
                    Game.curRoom = parameter;
                    bool b = false;
                    switch (GetSanity())
                    {
                        case Sanitys.Hesitant:
                            b = RandomChance(10);
                            break;
                        case Sanitys.Suffering:
                            b = RandomChance(40); 
                            break;
                        case Sanitys.Insane:
                            b = RandomChance(70);
                            break;
                    }
                    if (b)
                    {
                        curRoom.AddItem(Tuple.Create(RoomContents.Enemy, 2));
                    }
                    break;
                case Choices.LockedProceedTo:
                    if (Player.HasKey())
                    {
                        if (!curRoom.Explored && curRoom.Traps > 0)
                        {
                            if (Player.isSeaky)
                            {
                                Rendering.CheckTrap(curRoom.Traps);
                            }
                            else
                            {
                                Rendering.TriggerTrap(curRoom.Traps);
                            }
                        }
                        curRoom.Explored = true;
                        Game.curRoom = parameter;
                        bool n = false;
                        switch (GetSanity())
                        {
                            case Sanitys.Hesitant:
                                n = RandomChance(10);
                                break;
                            case Sanitys.Suffering:
                                n = RandomChance(40);
                                break;
                            case Sanitys.Insane:
                                n = RandomChance(70);
                                break;
                        }
                        if (n)
                        {
                            curRoom.AddItem(Tuple.Create(RoomContents.Enemy, 2));
                        }
                    }
                    else
                    {
                        Rendering.Locked();
                    }
                    break;
                case Choices.AddWeapon:
                    if (Player._playerWeapons.Count == 2)
                    {
                        Rendering.WeaponCarryLimit();
                        return;
                    }
                    curRoom.RemoveItem(selectedItem);
                    switch ((WeaponTypes)parameter)
                    {
                        case WeaponTypes.Mace:
                            Player.AddPlayerWeapon(new Mace());
                            break;
                        case WeaponTypes.Axe:
                            Player.AddPlayerWeapon(new Axe());
                            break;
                    }
                    break;
                case Choices.CheckTraps:
                    Rendering.CheckTrap(curRoom.Traps);
                    curRoom.Traps = 0;
                    curRoom.Explored = true;
                    break;
                case Choices.AddItem:
                    if (Player._playerItems.Count == 3)
                    {
                        Rendering.ItemCarryLimit();
                        return;
                    }
                    Player._playerItems.Add((Items)curRoom.GetItem()[selectedItem].Item2);
                    curRoom.RemoveItem(selectedItem);
                    break;
                case Choices.UseItem:
                    UseItem(curRoom);
                    return;
                case Choices.Win:
                    End(true);
                    break;
            }
        }//closes option granter
        static void UseItem(Room current)
        {
            int stages = 0;
            int selectedOption = 0;
            int fixedSelectedItem = 0;
            List<Tuple<string, ItemChoices>> items = new List<Tuple<string, ItemChoices>>();
            for (int i = 0; i < Player._playerItems.Count; i++)
            {
                items.Add(Tuple.Create(Rendering.GetPrettyItem(Player._playerItems[i]), ItemChoices.Item));
            }
            for (int i = Player._playerItems.Count; i < Player._playerWeapons.Count + Player._playerItems.Count; i++)
            {
                items.Add(Tuple.Create(Player._playerWeapons[i - Player._playerItems.Count].ToString(), ItemChoices.Weapon));
            }
            items.Add(Tuple.Create("Cancel", ItemChoices.Nevermind));
            Console.Clear();
            while (stages == 0)
            {
                Rendering.UseItem(items, selectedOption);
                switch (TakeInput(selectedOption, items.Count))
                {
                    case InputResults.Add:
                        selectedOption++;
                        break;
                    case InputResults.Subtract:
                        selectedOption--;
                        break;
                    case InputResults.Fulfill:
                        stages = 1;
                        break;
                }
                Console.Clear();
            }
            if (items[selectedOption].Item2 == ItemChoices.Nevermind)
            {
                return;
            }
            else if (items[selectedOption].Item2 == ItemChoices.Item)
            {
                fixedSelectedItem = selectedOption;
                selectedOption = 0;
                items.Clear();
                switch (Player._playerItems[fixedSelectedItem])
                {
                    case Items.HealthPotion:
                        items.Add(Tuple.Create("Drink", ItemChoices.UseItem));
                        break;
                    case Items.StealthPotion:
                        items.Add(Tuple.Create("Drink", ItemChoices.UseItem));
                        break;
                    case Items.SanityPotion:
                        items.Add(Tuple.Create("Drink", ItemChoices.UseItem));
                        break;
                }
                items.Add(Tuple.Create("Drop the item", ItemChoices.DropItem));
                items.Add(Tuple.Create("Cancel", ItemChoices.Nevermind));
                while (stages == 1)
                {
                    Rendering.UseItemHow(items, selectedOption, Rendering.GetPrettyItem(Player._playerItems[fixedSelectedItem]));
                    switch (TakeInput(selectedOption, items.Count))
                    {
                        case InputResults.Add:
                            selectedOption++;
                            break;
                        case InputResults.Subtract:
                            selectedOption--;
                            break;
                        case InputResults.Fulfill:
                            switch (Player._playerItems[fixedSelectedItem])
                            {
                                case Items.HealthPotion:
                                    if (items[selectedOption].Item2 == ItemChoices.UseItem)
                                    {
                                        Rendering.HealthPotion();
                                        Player.AddPlayerHp(15);
                                        Player._playerItems.RemoveAt(fixedSelectedItem);
                                    }
                                    else if (items[selectedOption].Item2 == ItemChoices.DropItem)
                                    {
                                        current.AddItem(Tuple.Create(RoomContents.Item, 0));
                                        Player._playerItems.RemoveAt(fixedSelectedItem);
                                    }
                                    break;
                                case Items.StealthPotion:
                                    if (items[selectedOption].Item2 == ItemChoices.UseItem)
                                    {
                                        Rendering.StealthPotion();
                                        Player.isSeaky = true;
                                        Player._playerItems.RemoveAt(fixedSelectedItem);
                                    }
                                    else if (items[selectedOption].Item2 == ItemChoices.DropItem)
                                    {
                                        current.AddItem(Tuple.Create(RoomContents.Item, 1));
                                        Player._playerItems.RemoveAt(fixedSelectedItem);
                                    }
                                    break;
                                case Items.SanityPotion:
                                    if (items[selectedOption].Item2 == ItemChoices.UseItem)
                                    {
                                        curSanity += 18;
                                        Rendering.SanityPotion();
                                        Player._playerItems.RemoveAt(fixedSelectedItem);
                                    }
                                    else if (items[selectedOption].Item2 == ItemChoices.DropItem)
                                    {
                                        current.AddItem(Tuple.Create(RoomContents.Item, 2));
                                        Player._playerItems.RemoveAt(fixedSelectedItem);
                                    }
                                    break;
                                case Items.MasterKey:
                                    if (items[selectedOption].Item2 == ItemChoices.DropItem)
                                    {
                                        current.AddItem(Tuple.Create(RoomContents.Item, 3));
                                        Player._playerItems.RemoveAt(fixedSelectedItem);
                                    }
                                break;
                            }
                            stages = 2;
                            return;
                    }
                    Console.Clear();
                }
            }
            else if (items[selectedOption].Item2 == ItemChoices.Weapon)
            {
                fixedSelectedItem = selectedOption - Player._playerItems.Count;
                selectedOption = 0;
                items.Clear();
                items.Add(Tuple.Create("Drop the item", ItemChoices.DropItem));
                items.Add(Tuple.Create("Cancel", ItemChoices.Nevermind));
                while (stages == 1)
                {
                    Rendering.UseItemHow(items, selectedOption, Player._playerWeapons[fixedSelectedItem].ToString());
                    switch (TakeInput(selectedOption, items.Count))
                    {
                        case InputResults.Add:
                            selectedOption++;
                            break;
                        case InputResults.Subtract:
                            selectedOption--;
                            break;
                        case InputResults.Fulfill:
                            if (items[selectedOption].Item2 == ItemChoices.DropItem)
                            {
                                switch (Player._playerWeapons[fixedSelectedItem].ToString())
                                {
                                    case "Mace":
                                        current.AddItem(Tuple.Create(RoomContents.Weapon, 0));
                                        break;
                                    case "Axe":
                                        current.AddItem(Tuple.Create(RoomContents.Weapon, 1));
                                        break;
                                }
                                Player._playerWeapons.RemoveAt(fixedSelectedItem);
                            }
                            stages = 2;
                            return;
                    }
                    Console.Clear();
                }
            }
        }//closes use item
        static void StartCombat(Room curRoom)
        {
            int curTurn = 0;
            List<int> enemyID = new List<int>();
            List <int[]> enemies = new List<int[]>();
            for (int i = 0; i < curRoom.GetItem().Count; i++)
            {
                if (curRoom.GetItem()[i].Item1 == RoomContents.Enemy)
                {
                    enemyID.Add(i);
                    switch (curRoom.GetItem()[i].Item2)
                    {
                        case 0:
                            enemies.Add(new int[2] { 0, 12 });
                            break;
                        case 1:
                            enemies.Add(new int[2] { 1, 7 });
                            break;
                        case 2:
                            enemies.Add(new int[2] { 2, 1 });
                            curTurn++;
                            break;
                        case 3:
                            enemies.Add(new int[2] { 3, 16 });
                            break;
                    }
                }
            }
            while (enemies.Count > 0)
            {
                if (curTurn == 0)
                {
                    int selectedOption = 0;
                    bool okay = false;
                    while (!okay)
                    {
                        List<CombatChoices> choices = new List<CombatChoices>();
                        for (int i = 0; i < Player._playerWeapons.Count; i++)
                        {
                            switch (Player._playerWeapons[i].ToString())
                            {
                                case "Mace":
                                    choices.Add(CombatChoices.UseMace);
                                    break;
                                case "Axe":
                                    choices.Add(CombatChoices.UseAxe);
                                    break;
                                case "Sword":
                                    choices.Add(CombatChoices.UseSword);
                                    break;
                                case "Dagger":
                                    choices.Add(CombatChoices.UseDagger);
                                    break;
                            }
                        }
                        choices.Add(CombatChoices.HitFist);
                        choices.Add(CombatChoices.UseItem);
                        CombatChoices selected;
                        Rendering.RenderHealth(Player.PlayerHp());
                        Rendering.Combat(enemies, curTurn);
                        Rendering.PlayerTurn(choices, selectedOption);
                        switch (TakeInput(selectedOption, choices.Count))
                        {
                            case InputResults.Add:
                                selectedOption++;
                                break;
                            case InputResults.Subtract:
                                selectedOption--;
                                break;
                            case InputResults.Fulfill:
                                selected = choices[selectedOption];
                                if (selected == CombatChoices.UseItem)
                                {
                                    UseItem(curRoom);
                                    selectedOption = 0;
                                }
                                else
                                {
                                    int selectedTarget = 0;
                                    while (!okay)
                                    {
                                        Console.Clear();
                                        Rendering.RenderHealth(Player.PlayerHp());
                                        Rendering.Combat(enemies, curTurn);
                                        Rendering.PlayerTurn(choices, selectedOption);
                                        Rendering.Target(enemies, selectedTarget, selected);
                                        switch (TakeInput(selectedTarget, enemies.Count))
                                        {
                                            case InputResults.Add:
                                                selectedTarget++;
                                                break;
                                            case InputResults.Subtract:
                                                selectedTarget--;
                                                break;
                                            case InputResults.Fulfill:
                                                int damage = GetDamage(selected);
                                                enemies[selectedTarget][1] -= damage;
                                                Rendering.DealDamage(damage);
                                                if (enemies[selectedTarget][1] <= 0)
                                                {
                                                    Rendering.IncreaseSanity(5);
                                                    Rendering.ReadKey();
                                                    enemies.RemoveAt(selectedTarget);
                                                    curRoom.RemoveItem(enemyID[selectedTarget]);
                                                }
                                                okay = true;
                                                break;
                                        }
                                    }
                                }
                                break;
                        }
                        Console.Clear();
                    }
                }
                else
                {
                    switch (enemies[curTurn - 1][0])
                    {
                        case 0:
                            Rendering.PlayerHurt("The skelton smacked you!", 5);
                            break;
                        case 1:
                            Rendering.PlayerHurt("The goblin bit you!", 3);
                            break;
                        case 2:
                            Rendering.PlayerHurt("The ghost reminded you of your pain!", 2);
                            break;
                        case 3:
                            Rendering.PlayerHurt("The cultist slashed you!", 6);
                            break;
                    }
                }
                curTurn++;
                if (Player.PlayerHp() <= 0)
                {
                    return;
                }
                if (enemies.Count > 0)
                {
                    if (curTurn > enemies.Count)
                    {
                        curTurn = 0;
                    }
                }
                else
                {
                    return;
                }
            }
        }//closes combat
        public static int GetDamage(CombatChoices weapon)
        {
            switch (weapon)
            {
                case CombatChoices.HitFist:
                    if (RandomChance(new Fist().WhiffChance))
                    {
                        return 0;
                    }
                    else if (RandomChance(new Fist().CritChance))
                    {
                        return (new Fist().MaxDamage * 3);
                    }
                    else
                    {
                        return new Fist().MaxDamage;
                    }
                case CombatChoices.UseMace:
                    if (RandomChance(new Mace().WhiffChance))
                    {
                        return 0;
                    }
                    else if (RandomChance(new Mace().CritChance))
                    {
                        return (new Mace().MaxDamage * 3);
                    }
                    else
                    {
                        return new Mace().MaxDamage;
                    }
                case CombatChoices.UseAxe:
                    if (RandomChance(new Axe().WhiffChance))
                    {
                        return 0;
                    }
                    else if (RandomChance(new Axe().CritChance))
                    {
                        return (new Axe().MaxDamage * 3);
                    }
                    else
                    {
                        return new Axe().MaxDamage;
                    }
            }
            return 0;
        }
        public static bool RandomChance(int percentage)
        {
            Random ran = new Random();
            if (ran.Next(0, 101) <= percentage)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
    }//internal class
}
