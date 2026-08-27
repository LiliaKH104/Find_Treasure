using System;

class Program
{
    static void Main()
    {
        const int mapSize = 10;

        Random random = new Random();

        // Create player
        Player player = new Player(0, 0);

        // Generate treasure position
        int treasureX;
        int treasureY;

        do
        {
            treasureX = random.Next(0, mapSize);
            treasureY = random.Next(0, mapSize);
        }
        while (treasureX == 0 && treasureY == 0);

        // Calculate starting distance
        int previousDistance =
            Math.Abs(player.X - treasureX) +
            Math.Abs(player.Y - treasureY);

        int moves = 0;

        Console.WriteLine("=== TREASURE HUNT ===");
        Console.WriteLine("Find the hidden treasure!");
        Console.WriteLine("W = Up");
        Console.WriteLine("A = Left");
        Console.WriteLine("S = Down");
        Console.WriteLine("D = Right");
        Console.WriteLine("Q = Quit");

        while (true)
        {
            Console.WriteLine();
            Console.WriteLine($"Player: ({player.X}, {player.Y})");

            Console.Write("Move: ");
            char command = char.ToLower(Console.ReadKey().KeyChar);
            Console.WriteLine();

            if (command == 'q')
            {
                Console.WriteLine("You quit the game.");
                break;
            }

            int newX = player.X;
            int newY = player.Y;

            switch (command)
            {
                case 'w':
                    newY--;
                    break;

                case 's':
                    newY++;
                    break;

                case 'a':
                    newX--;
                    break;

                case 'd':
                    newX++;
                    break;

                default:
                    Console.WriteLine("Invalid command!");
                    continue;
            }

            // Check boundaries
            if (newX < 0 || newX >= mapSize ||
                newY < 0 || newY >= mapSize)
            {
                Console.WriteLine("You can't move outside the map!");
                continue;
            }

            // Move player
            player.Move(newX, newY);
            moves++;

            // Check treasure
            if (player.X == treasureX &&
                player.Y == treasureY)
            {
                Console.WriteLine();
                Console.WriteLine("💰 TREASURE FOUND! 💰");
                Console.WriteLine($"You found it in {moves} moves!");
                break;
            }

            // Calculate new distance
            int currentDistance =
                Math.Abs(player.X - treasureX) +
                Math.Abs(player.Y - treasureY);

            // Give hint
            if (currentDistance < previousDistance)
            {
                Console.WriteLine("🔥 You're getting warmer!");
            }
            else if (currentDistance > previousDistance)
            {
                Console.WriteLine("❄️ You're getting colder!");
            }
            else
            {
                Console.WriteLine("😐 You're the same distance away.");
            }

            previousDistance = currentDistance;
        }
    }
}

