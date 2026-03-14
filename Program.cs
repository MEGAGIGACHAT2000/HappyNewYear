// See https://aka.ms/new-console-template for more information
using System;
using System.Threading;

class Program
{
    static void Main()
    {
        Console.ForegroundColor = ConsoleColor.Green;
        Console.CursorVisible = false;

        string[] tree =
        {
            "         *",
            "        ***",
            "       *****",
            "      *******",
            "     *********",
            "    ***********",
            "   *************",
            "  ***************",
            " *****************",
            "*******************",
            "        |||",
            "        |||"
        };

        // Анимация елки
        for (int i = 0; i < tree.Length; i++)
        {
            Console.WriteLine(tree[i]);
            Thread.Sleep(200);
        }

        Console.ForegroundColor = ConsoleColor.Red;

        Console.WriteLine("\n╔══════════════════════════════╗");
        Console.WriteLine("║                              ║");
        Console.WriteLine("║   С НОВЫМ 2026 ГОДОМ!        ║");
        Console.WriteLine("║                              ║");
        Console.WriteLine("╚══════════════════════════════╝");

        Console.ResetColor();
        Console.WriteLine("\nПусть новый год принесет:\n");

        string[] wishes =
        {
            "Здоровья и счастья!",
            "Удачи во всех начинаниях!",
            "Любви и тепла в доме!",
            "Финансового благополучия!",
            "Исполнения всех желаний!"
        };

        foreach (var wish in wishes)
        {
            Console.WriteLine(wish);
            Thread.Sleep(300);
        }

        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("\nНажмите любую клавишу для входа...");
        Console.ReadKey();
    }
}