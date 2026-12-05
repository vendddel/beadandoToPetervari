using System;
using System.Collections.Generic;
using System.Text;

namespace konzolosCoreX
{
    public class Header
    {
        public static void Show()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.Clear();

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine(@"
╔══════════════════════════════════════════════════════════╗
║                                                          ║
║   ██████╗ ██████╗ ██████╗ ███████╗██╗  ██╗               ║
║  ██╔════╝██╔═══██╗██╔══██╗██╔════╝╚██╗██╔╝               ║
║  ██║     ██║   ██║██████╔╝█████╗   ╚███╔╝                ║
║  ██║     ██║   ██║██╔══██╗██╔══╝   ██╔██╗                ║
║  ╚██████╗╚██████╔╝██║  ██║███████╗██╔╝ ██╗               ║
║   ╚═════╝ ╚═════╝ ╚═╝  ╚═╝╚══════╝╚═╝  ╚═╝               ║
║                                                          ║");

            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine(@"║        ◆  D R O N E   C O N T R O L   S Y S T E M  ◆     ║");

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine(@"║                                                          ║
╚══════════════════════════════════════════════════════════╝");

            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("\n              Press any key to continue...");
            Console.ResetColor();
            Console.ReadKey(true);
        }
    }
}
