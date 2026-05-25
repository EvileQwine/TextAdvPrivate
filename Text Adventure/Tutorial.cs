using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Text_Adventure.Game;

namespace Text_Adventure
{
    internal class Tutorial
    {
        public static void StartTutorial()
        {
            Console.Clear();
            Rendering.RenderHealth(7);
            Console.BackgroundColor = ConsoleColor.Black;
            Console.WriteLine("At the top of your screen you will always be able to see your health.");
            Console.WriteLine();
            Console.WriteLine("When that reaches zero, you will die.");
            Rendering.ReadKey();
            Console.Clear();
            int i = 0;
            bool okay = false;
            while (!okay)
            {
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine("Different rooms will give you lists of options:");
                Rendering.RoomOptions(i, new string[] {"The currently selected option will be green","You can scroll through options using arrow keys or 'w' and 's'","And you can select options using Spacebar or Enter"});
                switch(Game.TakeInput(i, 3))
                {
                    case InputResults.Add:
                        i++;
                        break;
                    case InputResults.Subtract:
                        i--;
                        break;
                    case InputResults.Fulfill:
                        okay = true;
                        break;
                }
                Console.Clear();
            }
            Console.ForegroundColor = ConsoleColor.White;
            Console.Clear();
            Console.WriteLine("Lastly, you can open your inventory at any point using 'i', try now");
            okay = false;
            while (!okay)
            {
                if (Console.ReadKey(true).Key == ConsoleKey.I)
                {
                    okay = true;
                }
            }
            Console.Clear();
            Console.WriteLine("I worked really hard on the inventory, so you better use it");
            Console.WriteLine("Exit the inventory with 'i' again");
            Console.ReadKey(true);
            Console.WriteLine("Make sure to read your options carefully...");
            Rendering.ReadKey();
        }
    }
}
