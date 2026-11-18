internal class Program
{
    private static void Main(string[] args)
    {
        switch (Intro())
        {
            case 0: // New Game
                break;

            case 1: // Continue
                break;

            case 2: // Settings
                break;

            case 3: // Credits
                break;

            case 4: // Quit
                Environment.Exit(0);
                break;

            default:
                PrintColoredLine("Something has gone terribly wrong, please contact the developer at once about this bug!", ConsoleColor.Red);
                Console.ReadKey(true);
                Environment.Exit(0);
                break;

        }
    }

    private static int Intro()
    {
        WriteMessageColoredLine("+==================================+", 10, ConsoleColor.Red);
        WriteMessageColored("|          ", 4, ConsoleColor.Red); WriteMessageColored("POKÉGLADIATORS", 50, ConsoleColor.Red); WriteMessageColoredLine("          |", 4, ConsoleColor.Red);
        WriteMessageColoredLine("+==================================+", 10, ConsoleColor.Red);
        Console.WriteLine();
        WriteMessageColored("1. ", 5, ConsoleColor.Yellow); WriteMessageColoredLine("NEW GAME", 20, ConsoleColor.White);
        Console.WriteLine();
        WriteMessageColored("2. ", 5, ConsoleColor.Yellow); WriteMessageColoredLine("CONTINUE", 20, ConsoleColor.DarkGray);
        Console.WriteLine();
        WriteMessageColored("3. ", 5, ConsoleColor.Yellow); WriteMessageColoredLine("SETTINGS", 20, ConsoleColor.White);
        Console.WriteLine();
        WriteMessageColored("4. ", 5, ConsoleColor.Yellow); WriteMessageColoredLine("CREDITS", 20, ConsoleColor.White);
        Console.WriteLine();
        WriteMessageColored("5. ", 5, ConsoleColor.Yellow); WriteMessageColoredLine("QUIT", 20, ConsoleColor.White);
        Console.WriteLine();

        int[] cursorPosition = SaveCursor();
        int returnValue;

        do
        {
            PrintColored(">: ", ConsoleColor.Blue);
            string choice = ReadColored(ConsoleColor.Yellow);

            returnValue = choice switch
            {
                "1" => 0,
                "2" => 1,
                "3" => 2,
                "4" => 3,
                "5" => 4,
                _ => -1
            };

            RemoveLineAtSavedCursor(cursorPosition, 1);

        } while (returnValue == -1);

        Console.Clear();
        return returnValue;

    }

    #region QOL

    private static void PrintColored(string message, ConsoleColor color)
    {
        Console.ForegroundColor = color;
        Console.Write(message);
        Console.ResetColor();
    }

    private static void PrintColoredLine(string message, ConsoleColor color)
    {
        Console.ForegroundColor = color;
        Console.WriteLine(message);
        Console.ResetColor();
    }

    private static void WriteMessage(string message, int waitingTime)
    {
        foreach (char letter in message)
        {
            Console.Write(letter);
            Thread.Sleep(waitingTime);
        }
    }

    private static void WriteMessageLine(string message, int waitingTime)
    {
        foreach (char letter in message)
        {
            Console.Write(letter);
            Thread.Sleep(waitingTime);
        }
        Console.Write('\n');
    }

    private static void WriteMessageColored(string message, int waitingTime, ConsoleColor color)
    {
        Console.ForegroundColor = color;
        WriteMessage(message, waitingTime);
        Console.ResetColor();
    }

    private static void WriteMessageColoredLine(string message, int waitingTime, ConsoleColor color)
    {
        Console.ForegroundColor = color;
        WriteMessageLine(message, waitingTime);
        Console.ResetColor();
    }

    private static string ReadColored(ConsoleColor color)
    {
        Console.ForegroundColor = color;
        string message = Console.ReadLine() ?? "";
        Console.ResetColor();
        return message.Trim().ToLower();
    }

    private static int[] SaveCursor()
    {
        return new int[] { Console.CursorLeft, Console.CursorTop};
    }

    private static void LoadCursor(int[] cursorPos)
    {
        Console.SetCursorPosition(cursorPos[0], cursorPos[1]);
    }

    private static void RemoveLineAtSavedCursor(int[] cursorPos, int moveUpAmount)
    {
        int[] currentCursorPos = SaveCursor();
        Console.SetCursorPosition(0, cursorPos[1]);
        Console.WriteLine("                                                             ");
        Console.SetCursorPosition(currentCursorPos[0], currentCursorPos[1] - moveUpAmount);
    }

    #endregion
}