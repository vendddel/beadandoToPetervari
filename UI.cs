using System;
using System.Collections.Generic;
using System.Text;
using static System.Net.Mime.MediaTypeNames;

namespace konzolosCoreX
{
    public class UI
    {
        public static void Write(string uzenet, ConsoleColor color)
        {
            Console.ForegroundColor = color;
            Console.WriteLine(uzenet);
            Console.ResetColor();
        }
        public static void Success(string uzenet)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("✔ " + uzenet);
            Console.ResetColor();
        }
        public static void Error(string uzenet)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("✖ " + uzenet);
            Console.ResetColor();

        }
        public static void Warning(string uzenet)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("⚠ " + uzenet);
            Console.ResetColor();

        }
        public static void Info(string uzenet)
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("ℹ " + uzenet);
            Console.ResetColor();

        }

        public static void Prompt(string uzenet)
        {
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.Write($"\n❯ {uzenet} ");
            Console.ResetColor();

        }
        public static void Elvalasztosor()
        {
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("\n-----------------------------------------------");
            Console.ResetColor();
        }
    }
}
