using System;
using System.IO;
using System.Threading;
using System.Runtime.InteropServices;

class Game
{

    static int width = 15;
    static int height = 12;
    static int itemSpeed = 5;
    static int gameTick = 40;


    static int playerX = 7;
    static int playerY;
    static int itemX, itemY, score = 0, targetScore = 15;
    static char itemSymbol;
    static Random rnd = new Random();
    static int frameCounter = 0;

    static void Log(string message)
    {
        try { File.AppendAllText("log.txt", message + "\n"); } catch { }
    }

    static void SpawnItem()
    {
        itemX = rnd.Next(0, width);
        itemY = 0;
        itemSymbol = rnd.Next(2) == 0 ? '*' : 'O';
        Log($"UPDATE → itemSpawned x={itemX} y={itemY}");
    }

    static void Main()
    {

        try
        {
            if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
            {
                Console.WindowWidth = width + 10;
                Console.WindowHeight = height + 5;
            }
        }
        catch {}

        Console.CursorVisible = false;
        playerY = height - 1;
        File.WriteAllText("log.txt", "--- OYUN BAŞLADI ---\n");

        SpawnItem();

        while (score < targetScore)
        {

            if (Console.KeyAvailable)
            {
                ConsoleKeyInfo key = Console.ReadKey(true);
                if (key.Key == ConsoleKey.LeftArrow && playerX > 0) playerX--;
                if (key.Key == ConsoleKey.RightArrow && playerX < width - 1) playerX++;
                if (key.Key == ConsoleKey.Escape) return;
                Log($"INPUT → key={key.Key} playerX={playerX}");
            }


            frameCounter++;
            if (frameCounter >= itemSpeed)
            {
                itemY++;
                frameCounter = 0;
                if (itemY >= height) SpawnItem();
                Log($"UPDATE → itemMove y={itemY}");
            }


            if (playerX == itemX && playerY == itemY)
            {
                score++;
                Log($"COLLISION → score={score}");
                SpawnItem();
            }


            Console.SetCursorPosition(0, 0);
            for (int y = 0; y < height; y++)
            {
                string line = "|";
                for (int x = 0; x < width; x++)
                {
                    if (x == playerX && y == playerY) line += "@";
                    else if (x == itemX && y == itemY) line += itemSymbol;
                    else line += " ";
                }
                Console.WriteLine(line + "|");
            }
            Console.WriteLine(new string('-', width + 2));
            Console.WriteLine($"Skor: {score}/{targetScore}");

            Thread.Sleep(gameTick);
        }

        Console.Clear();
        Console.WriteLine("TEBRİKLER, KAZANDINIZ!");
        Console.ReadKey();
    }
}