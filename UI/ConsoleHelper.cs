using System;
using System.Collections.Generic;
using System.Text;

namespace SmartEdu_System.UI
{
    public class ConsoleHelper
    {
        public static void PrintHeader(string text)
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine(text);
            Console.ResetColor();
        }
        public static void PrintHeader(string format, params object[] args)
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine(format, args);
            Console.ResetColor();
        }

        public static void PrintBodyMenu(string text)
        {
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine(text);
            Console.ResetColor();
        }
        public static void PrintBodyMenu(string format, params object[] args)
        {
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine(format, args);
            Console.ResetColor();
        }

        public static void PrintSuccess(string message)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine(message);
            Console.ResetColor();
        }
        public static void PrintSuccess(string format, params object[] args)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine(format, args);
            Console.ResetColor();
        }

        public static void PrintError(string message)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine(message);
            Console.ResetColor();
        }

        public static void PrintWarning(string message)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine(message);
            Console.ResetColor();
        }

        public static void PrintInfo(string message)
        {
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine(message);
            Console.ResetColor();
        }

        public static void PauseConsole()
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.Write("Press any key to continue...");
            Console.ReadKey();
            Console.ResetColor();
            Console.Clear();
        }

        public static void PrintWarning(string format, params object[] args)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine(format, args);
            Console.ResetColor();
        }

        public static void PrintInfo(string format, params object[] args)
        {
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine(format, args);
            Console.ResetColor();
        }


    }
}
