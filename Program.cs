using System.Collections;
using System.ComponentModel;
using System.Diagnostics;
using System.Net.NetworkInformation;
using System.Runtime.CompilerServices;
using System.Text.Json;
using static System.Runtime.InteropServices.JavaScript.JSType;
using System.Net.Http;
using System.Threading.Tasks;
using System.Media;

class Data
{
    public List<Pokemon> gameSaves = new List<Pokemon>();
    public bool firstKill;
    public bool firstDeath;
}

class Attack
{
    public string moveName;
    public string attackType;
    public double effectNum;
    public Attack(string moveName, string attackType, double effectNum)
    {
        this.moveName = moveName;
        this.attackType = attackType;
        this.effectNum = effectNum;
    }
}

class Pokemon
{
    public string name;
    public string nickName;
    public string type;
    public int level;
    public Attack[] moves = new Attack[] 
    {
        new Attack("Empty", "Empty", 0),
        new Attack("Empty", "Empty", 0),
        new Attack("Empty", "Empty", 0),
        new Attack("Empty", "Empty", 0)
    };
    public (string weaponName, double[] values) weapon;
    public (string armorName, double[] values) armor;
    public int stamina;
    private int baseHealth;
    private int baseAttack;
    private int baseSpAttack;
    private int baseSpeed;
    public int health;
    public int attack;
    public int spAttack;
    public int speed;
    public int rep = 0;

    public Pokemon(string name, string nickName, string type, int level)
    {
        this.name = name;
        this.nickName = nickName;
        this.type = type;
        this.level = level;
        this.weapon.weaponName = "Empty";
        this.weapon.values = new double[] { 1, 1, 1, 1 };
        this.armor.armorName = "Empty";
        this.armor.values = new double[] { 1, 1, 1, 1 };
    }

    public void LevelUp()
    {
        level++;
        if (level == 16)
        {
            name = name switch
            {
                "Bulbasaur" => "Ivysaur",
                "Charmander" => "Charmeleon",
                "Squirtle" => "Wartortle",
                "Pichu" => "Pikachu",
                _ => "ERROR, CONTACT DEV"
            };
        }
        else if (level == 36)
        {
            name = name switch
            {
                "Ivysaur" => "Venusaur",
                "Charmeleon" => "Charizard",
                "Wartortle" => "Blastoise",
                "Pikachu" => "Raichu",
                _ => "ERROR, CONTACT DEV"
            };
        }

        SetBaseStats();
        SetStats();
    }

    private void SetBaseStats()
    {
        switch (name)
        {
            case "Bulbasaur":
                baseHealth = 45;
                baseAttack = 49;
                baseSpAttack = 65;
                baseSpeed = 45;
                break;

            case "Ivysaur":
                baseHealth = 60;
                baseAttack = 62;
                baseSpAttack = 80;
                baseSpeed = 60;
                break;

            case "Venusaur":
                baseHealth = 80;
                baseAttack = 82;
                baseSpAttack = 100;
                baseSpeed = 80;
                break;

            case "Charmander":
                baseHealth = 39;
                baseAttack = 52;
                baseSpAttack = 60;
                baseSpeed = 65;
                break;

            case "Charmeleon":
                baseHealth = 58;
                baseAttack = 64;
                baseSpAttack = 80;
                baseSpeed = 80;
                break;

            case "Charizard":
                baseHealth = 78;
                baseAttack = 84;
                baseSpAttack = 109;
                baseSpeed = 100;
                break;

            case "Squirtle":
                baseHealth = 44;
                baseAttack = 48;
                baseSpAttack = 50;
                baseSpeed = 43;
                break;

            case "Wartortle":
                baseHealth = 59;
                baseAttack = 63;
                baseSpAttack = 65;
                baseSpeed = 58;
                break;

            case "Blastoise":
                baseHealth = 79;
                baseAttack = 83;
                baseSpAttack = 85;
                baseSpeed = 78;
                break;

            case "Pichu":
                baseHealth = 20;
                baseAttack = 40;
                baseSpAttack = 35;
                baseSpeed = 60;
                break;

            case "Pikachu":
                baseHealth = 35;
                baseAttack = 55;
                baseSpAttack = 50;
                baseSpeed = 90;
                break;

            case "Raichu":
                baseHealth = 60;
                baseAttack = 90;
                baseSpAttack = 90;
                baseSpeed = 110; 
                break;
        }
    }

    private void SetStats()
    {
        int oldHealth = health;

        health = ((2 * baseHealth * level) / 100) + level + 10;
        attack = ((2 * baseAttack * level) / 100) + 5;
        spAttack = ((2 * baseSpAttack * level) / 100) + 5;
        speed = ((2 * baseSpeed * level) / 100) + 5;

        stamina += (health - oldHealth);
    }
}

class Gladiator
{
    public int health;
    public int attack;
    public int speed;
    public string personality;
    public int stamina;
    public (string weaponName, double[] values) weapon;
    public (string armorName, double[] values) armor;
    public Gladiator(int health, int attack, int speed, string personality)
    {
        this.health = health;
        this.attack = attack;
        this.speed = speed;
        this.personality = personality;
        this.stamina = health;
        this.weapon.weaponName = "Empty";
        this.weapon.values = new double[] { 1, 1, 1, 1 };
        this.armor.armorName = "Empty";
        this.armor.values = new double[] { 1, 1, 1, 1 };

    }
}

internal class Program
{
    #region Global Variables
    static Data gameData = new Data();
    static double damageReduction = 0.4;
    static int earnedRep = 20;
    static Dictionary<string, double[]> weapons = new Dictionary<string, double[]> // {attack_mult, sp_attack_mult, speed_mult, rep_mult}
    {
        {"Spear", new double[]{1.25, 1.25, 1.25, 1.25}},
        {"Spellbook", new double[]{0.5, 1.75, 1.5, 1.25} },
        {"Gloves", new double[]{1.5, 0.9, 1.1, 1.5} },
        {"Sword", new double[]{2, 0.5, 0.8, 1.1} },
        {"Club", new double[]{3, 0, 0.25, 1.25} },
        {"Wand", new double[]{0.25, 2.25, 1.75, 1} },
        {"Feather", new double[]{0.25, 0.25, 5, 0.25} },
        {"Instrument", new double[]{1.25, 1.4, 0.8, 1.25} },
        {"Cauldron", new double[]{0.5, 3, 0.5, 0.6} },
        {"Boomerang", new double[]{1.4, 1, 1.1, 0.8} },
    };

    static Dictionary<string, double[]> armor = new Dictionary<string, double[]> // {enemy_damage_mult, speed_mult, hit_chance%, rep_mult}
    {
        {"Boots of Pegasus", new double[]{1.5, 3, 0.9, 1.1} },
        {"Chainmail Armor", new double[]{0.75, 1, 1, 1} },
        {"Invisible Cloak", new double[]{10, 1, 0.1, 0.6} },
        {"Lenses of Truth", new double[]{1.25, 0.75, 0.6, 0.8} },
        {"Iron Armor", new double[]{0.6, 0.8, 1, 1} },
        {"Jack of All Armor", new double[]{0.75, 1.25, 0.9, 1.25} },
        {"Flowery Dress", new double[]{1.5, 0.8, 0.8, 2} },
        {"Jester Outfit", new double[]{2, 0.5, 0.9, 2.75}},
        {"Rags", new double[]{1, 1.5, 1, 0.75} },
        {"Clothes of An Emperor", new double[]{0.6, 1, 1, 0.25} },
    };

    static List<Attack> attacksForGrass = new List<Attack>
    {
        new Attack("Growl", "Status", 0.75),
        new Attack("Tackle", "Physical", 40),
        new Attack("Vine Whip", "Physical", 45),
        new Attack("Growth", "Status", 1.25),
        new Attack("Leech Seed", "Status", 15),
        new Attack("Razor Leaf", "Physical", 55),
        new Attack("Special Powder", "Status", 1.25),
        new Attack("Take Down", "Physical", 90),
        new Attack("Magical Leaf", "Special", 60),
        new Attack("Sludge Wave", "Special", 95),
        new Attack("Double-Edge", "Physical", 120),
        new Attack("Solar Beam", "Special", 120)
    };

    static List<Attack> attacksForFire = new List<Attack>
    {
        new Attack("Growl", "Status", 0.75),
        new Attack("Tackle", "Physical", 40),
        new Attack("Ember", "Special", 40),
        new Attack("Smokescreen", "Status", 1.25),
        new Attack("Dragon Breath", "Special", 60),
        new Attack("Fire Fang", "Physical", 65),
        new Attack("Slash", "Physical", 70),
        new Attack("Flamethrower", "Special", 90),
        new Attack("Dragon Rush", "Physical", 100),
        new Attack("Flare Blitz", "Physical", 120)
    };

    static List<Attack> attacksForWater = new List<Attack>
    {
        new Attack("Tackle", "Physical", 40),
        new Attack("Tail Whip", "Status", 1.25),
        new Attack("Water Gun", "Special", 40),
        new Attack("Bite", "Physical", 60),
        new Attack("Bubble Beam", "Special", 65),
        new Attack("Icy Wind", "Special", 55),
        new Attack("Aqua Ring", "Physical", 1.25),
        new Attack("Iron Defense", "Status", 1.25),
        new Attack("Liquidation", "Special", 85)
    };

    static List<Attack> attacksForElectric = new List<Attack>
    {
        new Attack("Growl", "Status", 0.75),
        new Attack("Tail Whip", "Status", 1.25),
        new Attack("Quick Attack", "Physical", 1.25),
        new Attack("Thunder Shock", "Special", 40),
        new Attack("Nuzzle", "Physical", 20),
        new Attack("Spark", "Physical", 65),
        new Attack("Charm", "Status", 1.25),
        new Attack("Thunderbolt", "Special", 90),
        new Attack("Charge", "Status", 1.25),
        new Attack("Thunder", "Special", 110),
        new Attack("Volt Tackle", "Physical", 120)
    };

    static string[] personalityTypes = new string[]
    {
        "Generous",
        "Quick",
        "Wise",
        "Beheader"
    };

    static JsonSerializerOptions jsonOptions = new JsonSerializerOptions
    {
        IncludeFields = true,
        WriteIndented = true
    };

    static double[] weatherBoosts = new double[] { 1, 1, 1, 1 }; // grass, fire, water, electric

    static SoundPlayer musicPlayer = new SoundPlayer();
    static string location = Environment.CurrentDirectory;

    #endregion

    private static async Task Main(string[] args)
    {
        string remainderLocation = "\\bin\\Debug\\net10.0";
        if (location.Contains(remainderLocation))
        {
            location = location.Replace(remainderLocation, "");
        }
        else
        {
            PrintColoredLine($"Error: Contact Dev.", ConsoleColor.DarkRed);
            Console.ReadKey(true); Console.Clear();
            Environment.Exit(0);
        }

        if (File.Exists("savedata.json"))
        {
            string json = File.ReadAllText("savedata.json");
            gameData = JsonSerializer.Deserialize<Data>(json, jsonOptions) ?? new Data();
        }

        try
        {
            HttpClient client = new HttpClient();
            string url = "https://api.open-meteo.com/v1/forecast?latitude=58.2835&longitude=12.2846&current=temperature_2m,wind_speed_10m,rain,is_day&timezone=auto";
            string jsonText = await client.GetStringAsync(url);
            JsonDocument doc = JsonDocument.Parse(jsonText);
            double temperature = doc.RootElement.GetProperty("current").GetProperty("temperature_2m").GetDouble();
            double wind = doc.RootElement.GetProperty("current").GetProperty("wind_speed_10m").GetDouble();
            double rain = doc.RootElement.GetProperty("current").GetProperty("rain").GetDouble();
            int isDay = doc.RootElement.GetProperty("current").GetProperty("is_day").GetInt32();

            if (wind > 25) { weatherBoosts[0] = 1.5;}
            if (temperature > 25) { weatherBoosts[1] = 1.5; }
            if (rain > 0.1) { weatherBoosts[2] = 1.5; }
            if (isDay == 1) { weatherBoosts[3] = 2.25; }

            musicPlayer.SoundLocation = location + "\\anythingelse.wav";
            musicPlayer.PlayLooping();
            MainControl(true);
        }
        catch (Exception ex)
        {
            PrintColoredLine($"Error: {ex.Message}", ConsoleColor.DarkRed);
            Console.ReadKey(true); Console.Clear();
            Environment.Exit(0);
        }
    }

    #region Main Game Methods
    private static void MainControl(bool firstTime)
    {

        int choice = Intro(firstTime);

        while (true)
        {
            switch (choice)
            {
                case 0: // New Game
                    CreateNewPokemon();
                    ArenaChoice(gameData.gameSaves.Count - 1);
                    break;

                case 1: // Continue
                    int pokemonChosen = ChooseFile();
                    ArenaChoice(pokemonChosen);
                    break;

                case 2: // Settings
                    Console.Clear();
                    PrintColored("Would you like to ", ConsoleColor.Red); PrintColored("delete", ConsoleColor.Yellow); PrintColored(" your data, or ", ConsoleColor.Red); PrintColored("return", ConsoleColor.Yellow); PrintColoredLine(" back to the main menu?", ConsoleColor.Red);
                    Console.WriteLine();

                    int[] cursorPosition = SaveCursor();
                    string choiceSettings;
                    bool acceptable = false;

                    do
                    {
                        PrintColored(">: ", ConsoleColor.Blue);
                        choiceSettings = ReadColored(ConsoleColor.Yellow);

                        RemoveLineAtSavedCursor(cursorPosition, 1);

                        if (choiceSettings == "delete")
                        {
                            Console.Clear();
                            gameData = new Data();
                            SaveData();
                            PrintColoredLine("Deleted Data!", ConsoleColor.Green);
                            Console.ReadKey(true); Console.Clear();
                            acceptable = true;
                        }
                        else if (choiceSettings == "return")
                        {
                            Console.Clear();
                            acceptable = true;
                        }

                    } while (!acceptable);

                    break;

                case 3: // Info
                    Console.Clear();
                    PrintColoredLine("If you find yourself dying lots, that's alright!", ConsoleColor.White);
                    PrintColoredLine("This game is meant to invoke that 'retro difficulty' from early games.", ConsoleColor.White);
                    PrintColored("So if you're feeling like you want to give up, give up. This game wasn't made for you. ", ConsoleColor.White); PrintColoredLine("No offense...", ConsoleColor.DarkGray);
                    Console.WriteLine();

                    PrintColoredLine($"Today the weather looks:", ConsoleColor.White);
                    if (weatherBoosts[0] > 1.25) { PrintColoredLine("Windy!", ConsoleColor.Green); }
                    if (weatherBoosts[1] > 1.25) { PrintColoredLine("Hot!", ConsoleColor.DarkRed); }
                    if (weatherBoosts[2] > 1.25) { PrintColoredLine("Rainy!", ConsoleColor.DarkBlue); }
                    if (weatherBoosts[0] < 1.25 && weatherBoosts[1] < 1.25 && weatherBoosts[2] < 1.25) { PrintColoredLine("Bland.", ConsoleColor.DarkGray); }
                    Console.WriteLine();

                    PrintColoredLine("Achievements got:", ConsoleColor.DarkYellow);
                    if (gameData.firstKill) { PrintColoredLine("FIRST KILL", ConsoleColor.Red); }
                    if (gameData.firstDeath) { PrintColoredLine("FIRST DEATH", ConsoleColor.Red); }
                    Console.WriteLine();

                    PrintColoredLine("This game was made by Emil Flink of SU25 without the use of any generative AI!", ConsoleColor.Green);
                    PrintColoredLine("This has no affiliation with Nintendo. Please Nintendo, don't sue!", ConsoleColor.DarkGray);
                    Console.ReadKey(true); Console.Clear();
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

            choice = Intro(false);
        }
    }
    private static int Intro(bool writeOut)
    {
        if (writeOut)
        {
            WriteMessageColoredLine("+==================================+", 10, ConsoleColor.Red);
            WriteMessageColored("|          ", 4, ConsoleColor.Red); WriteMessageColored("POKÉGLADIATORS", 50, ConsoleColor.Red); WriteMessageColoredLine("          |", 4, ConsoleColor.Red);
            WriteMessageColoredLine("+==================================+", 10, ConsoleColor.Red);
            Console.WriteLine();
            WriteMessageColored("1", 5, ConsoleColor.Yellow); WriteMessageColoredLine(". NEW GAME", 20, ConsoleColor.White);
            Console.WriteLine();
            WriteMessageColored("2", 5, ConsoleColor.Yellow); WriteMessageColoredLine(". CONTINUE", 20, ConsoleColor.White);
            Console.WriteLine();
            WriteMessageColored("3", 5, ConsoleColor.Yellow); WriteMessageColoredLine(". SETTINGS", 20, ConsoleColor.White);
            Console.WriteLine();
            WriteMessageColored("4", 5, ConsoleColor.Yellow); WriteMessageColoredLine(". INFO", 20, ConsoleColor.White);
            Console.WriteLine();
            WriteMessageColored("5", 5, ConsoleColor.Yellow); WriteMessageColoredLine(". QUIT", 20, ConsoleColor.White);
            Console.WriteLine();
        }
        else
        {
            PrintColoredLine("+==================================+", ConsoleColor.Red);
            PrintColored("|          ", ConsoleColor.Red); PrintColored("POKÉGLADIATORS", ConsoleColor.Red); PrintColoredLine("          |", ConsoleColor.Red);
            PrintColoredLine("+==================================+", ConsoleColor.Red);
            Console.WriteLine();
            PrintColored("1", ConsoleColor.Yellow); PrintColoredLine(". NEW GAME", ConsoleColor.White);
            Console.WriteLine();
            PrintColored("2", ConsoleColor.Yellow); PrintColoredLine(". CONTINUE", ConsoleColor.White);
            Console.WriteLine();
            PrintColored("3", ConsoleColor.Yellow); PrintColoredLine(". SETTINGS", ConsoleColor.White);
            Console.WriteLine();
            PrintColored("4", ConsoleColor.Yellow); PrintColoredLine(". INFO", ConsoleColor.White);
            Console.WriteLine();
            PrintColored("5", ConsoleColor.Yellow); PrintColoredLine(". QUIT", ConsoleColor.White);
            Console.WriteLine();
        }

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
    private static void CreateNewPokemon()
    {
        int pokemonCaught = Random.Shared.Next(1, 11);
        int catchSpeed = 100;
        Pokemon pokemon = new Pokemon("Pichu", "Pichu", "Electric", 4);
        pokemon.moves[0] = attacksForElectric[0];
        pokemon.moves[1] = attacksForElectric[1];
        pokemon.moves[2] = attacksForElectric[2];

        WriteMessageColoredLine("=== CATCHING NEW POKEMON ===", 25, ConsoleColor.White);
        Console.WriteLine();
        WriteMessageColored(".....", catchSpeed, ConsoleColor.Green);
        if (pokemonCaught <= 3)
        {
            Console.Clear();
            PrintColoredLine("You caught a Bulbasaur!", ConsoleColor.Green);
            pokemon = new Pokemon("Bulbasaur", "Bulbasaur", "Grass", 4);
            pokemon.moves[0] = attacksForGrass[0];
            pokemon.moves[1] = attacksForGrass[1];
        }
        else if (pokemonCaught <= 6)
        {
            WriteMessageColored(".....", catchSpeed, ConsoleColor.Red);
            Console.Clear();
            PrintColoredLine("You caught a Charmander!", ConsoleColor.Red);
            pokemon = new Pokemon("Charmander", "Charmander", "Fire", 4);
            pokemon.moves[0] = attacksForFire[0];
            pokemon.moves[1] = attacksForFire[1];
        }
        else if (pokemonCaught <= 9)
        {
            WriteMessageColored(".....", catchSpeed, ConsoleColor.Red);
            WriteMessageColored(".....", catchSpeed, ConsoleColor.DarkBlue);
            Console.Clear();
            PrintColoredLine("You caught a Squirtle!", ConsoleColor.DarkBlue);
            pokemon = new Pokemon("Squirtle", "Squirtle", "Water", 4);
            pokemon.moves[0] = attacksForWater[0];
            pokemon.moves[1] = attacksForWater[1];
        }
        else
        {
            WriteMessageColored(".....", catchSpeed, ConsoleColor.Red);
            WriteMessageColored(".....", catchSpeed, ConsoleColor.DarkBlue);
            WriteMessageColored(".....", catchSpeed, ConsoleColor.DarkYellow);
            Console.Clear();
            PrintColoredLine("You caught a Pichu!", ConsoleColor.DarkYellow);
        }

        pokemon.LevelUp();
        gameData.gameSaves.Add(pokemon);

        Console.WriteLine();
        PrintColored("Would you like to ", ConsoleColor.White); PrintColored("name", ConsoleColor.Yellow); PrintColored(" your new Pokémon, or ", ConsoleColor.White); PrintColored("battle", ConsoleColor.Yellow); PrintColoredLine("?", ConsoleColor.White);
        Console.WriteLine();

        int[] cursorPosition = SaveCursor();

        bool validResponse = false;
        while (!validResponse)
        {
            PrintColored(">: ", ConsoleColor.Blue);
            string choice = ReadColored(ConsoleColor.Yellow);

            if (choice == "name")
            {
                Console.Clear();
                PrintColored("Write the name of your Pokémon below. ", ConsoleColor.White); PrintColoredLine("(>10 characters. Cannot be the same as another Pokémon)", ConsoleColor.DarkGray);
                Console.WriteLine();

                cursorPosition = SaveCursor();
                string[] saveNicks = new string[gameData.gameSaves.Count - 1];
                for (int i = 0; i < saveNicks.Length; i++) { saveNicks[i] = gameData.gameSaves[i].nickName.Trim().ToLower(); }

                string name = "";
                do
                {
                    PrintColored(">: ", ConsoleColor.Blue);
                    name = ReadColoredUnmodified(ConsoleColor.Yellow);
                    RemoveLineAtSavedCursor(cursorPosition, 1);

                } while (name.Length > 10 || saveNicks.Contains(name.Trim().ToLower()) || name.Length < 1);
                Console.Clear();

                gameData.gameSaves[gameData.gameSaves.Count - 1].nickName = name;
                PrintColoredLine($"Great! Prepare to win many battles with {name}.", ConsoleColor.Red);

                validResponse = true;
                SaveData();
                Console.ReadKey(true); Console.Clear();

            }
            else if (choice == "battle")
            {
                Console.Clear();
                string potentalLetters = "qwertyuiopasdfghjklzxcvbnm";
                string name = "";
                for (int i = 0; i < 10; i++)
                {
                    name += potentalLetters[Random.Shared.Next(0, potentalLetters.Length)];
                }

                pokemon.nickName = name;
                SaveData();

                PrintColoredLine($"Alright. Your Pokémon is autonamed {name}.", ConsoleColor.DarkGray);
                PrintColoredLine($"Prepare to win many battles with {name}!", ConsoleColor.Red);
                validResponse = true;
                Console.ReadKey(true); Console.Clear();
            }
            else 
            {
                RemoveLineAtSavedCursor(cursorPosition, 1);
                continue; 
            }

        }
    }
    private static int ChooseFile()
    {
        if (gameData.gameSaves.Count == 0) 
        {
            PrintColoredLine("You don't have any Pokémon. Let's catch one!", ConsoleColor.DarkGray);
            Console.ReadKey(true); Console.Clear();
            CreateNewPokemon();
            return gameData.gameSaves.Count - 1;
        }

        WriteMessageColored("Enter name of save file, or ", 5, ConsoleColor.White); WriteMessageColored("check", 5, ConsoleColor.Yellow); WriteMessageColoredLine(" which ones you have.", 5, ConsoleColor.White);
        Console.WriteLine();
        PrintColored(">: ", ConsoleColor.Blue);
        string nameOrCheck = ReadColored(ConsoleColor.Yellow).Trim().ToLower();

        string[] saveNicks = new string[gameData.gameSaves.Count];

        for (int i = 0; i < saveNicks.Length; i++) { saveNicks[i] = gameData.gameSaves[i].nickName.Trim().ToLower(); }

        do
        {
            if (nameOrCheck == "check")
            {
                Console.Clear();
                foreach (var savefile in gameData.gameSaves)
                {
                    ConsoleColor typeColor = ConsoleColor.White;
                    if (savefile.type == "Grass") { typeColor = ConsoleColor.Green; }
                    else if (savefile.type == "Fire") { typeColor = ConsoleColor.Red; }
                    else if (savefile.type == "Water") { typeColor = ConsoleColor.DarkBlue; }
                    else if (savefile.type == "Electric") { typeColor = ConsoleColor.DarkYellow; }
                    string displayLvl = (savefile.level > 9) ? $"{savefile.level}" : $"0{savefile.level}";
                    PrintColoredLine("+======================+", typeColor);
                    PrintColored($"| {savefile.nickName.ToUpper()} ", typeColor); Console.SetCursorPosition(15, Console.CursorTop); PrintColoredLine($"| LV:{displayLvl} |", typeColor);
                    PrintColoredLine("+======================+", typeColor);
                }
                Console.WriteLine();
                PrintColoredLine("Write in name of file.", ConsoleColor.DarkGray);
                PrintColored(">: ", ConsoleColor.Blue);
                nameOrCheck = ReadColored(ConsoleColor.Yellow);
            }
            else if (saveNicks.Contains(nameOrCheck))
            {
                return saveNicks.IndexOf(nameOrCheck);
            }
            else
            {
                Console.Clear();
                PrintColoredLine("No such Pokémon available", ConsoleColor.Red);
                Console.ReadKey(true); Console.Clear();

                PrintColored("Enter name of save file, or ", ConsoleColor.White); PrintColored("check", ConsoleColor.Yellow); PrintColoredLine(" which ones you have.", ConsoleColor.White);
                Console.WriteLine();
                PrintColored(">: ", ConsoleColor.Blue);
                nameOrCheck = ReadColored(ConsoleColor.Yellow).Trim().ToLower();
            }
        } while (!saveNicks.Contains(nameOrCheck));

        return saveNicks.IndexOf(nameOrCheck);
    }
    private static void ArenaChoice(int pokemonIndex)
    {
        musicPlayer.Stop();

        Console.Clear();

        WriteMessageColoredLine("+==================================+", 10, ConsoleColor.Magenta);
        WriteMessageColored("|       ", 4, ConsoleColor.Magenta); WriteMessageColored("ARENA - INTERMISSION", 50, ConsoleColor.Magenta); WriteMessageColoredLine("       |", 4, ConsoleColor.Magenta);
        WriteMessageColoredLine("+==================================+", 10, ConsoleColor.Magenta);
        Console.WriteLine();

        WriteMessageColoredLine("Your Pokémon looks at you.", 30, ConsoleColor.White);
        WriteMessageColoredLine("Really looks at you...", 50, ConsoleColor.White);
        WriteMessageColoredLine("Ready?", 100, ConsoleColor.Red);

        Console.ReadKey(true); Console.Clear();

        SetupGladiator(pokemonIndex);
    }
    private static void DrawArena(int pokemonIndex, Gladiator opposition, bool drawFast)
    {
        Console.Clear();

        // DRAWING ARENA
        if (drawFast)
        {
            PrintColoredLine("+==================================+", ConsoleColor.Magenta);
            PrintColored("|          ", ConsoleColor.Magenta); PrintColored("ARENA - BATTLE", ConsoleColor.Magenta); PrintColoredLine("          |", ConsoleColor.Magenta);
            PrintColoredLine("+==================================+", ConsoleColor.Magenta);
        }
        else
        {
            WriteMessageColoredLine("+==================================+", 10, ConsoleColor.Magenta);
            WriteMessageColored("|          ", 4, ConsoleColor.Magenta); WriteMessageColored("ARENA - BATTLE", 50, ConsoleColor.Magenta); WriteMessageColoredLine("          |", 4, ConsoleColor.Magenta);
            WriteMessageColoredLine("+==================================+", 10, ConsoleColor.Magenta);
        }
        
        Console.WriteLine();
        PrintColoredLine("ENEMY", ConsoleColor.Red);
        PrintColoredLine($"HP: {opposition.stamina}/{opposition.health}", ConsoleColor.Red);
        PrintColoredLine($"WEAPON: {opposition.weapon.weaponName.ToUpper()}", ConsoleColor.Red);
        PrintColoredLine($"ARMOR: {opposition.armor.armorName.ToUpper()}", ConsoleColor.Red);
        Console.WriteLine();
        PrintColoredLine("------------------------------", ConsoleColor.White);
        Console.WriteLine();
        PrintColoredLine($"{gameData.gameSaves[pokemonIndex].nickName.ToUpper()} - LV:{gameData.gameSaves[pokemonIndex].level}", ConsoleColor.DarkGreen);
        PrintColoredLine($"HP: {gameData.gameSaves[pokemonIndex].stamina}/{gameData.gameSaves[pokemonIndex].health}", ConsoleColor.DarkGreen);
        PrintColoredLine($"WEAPON: {gameData.gameSaves[pokemonIndex].weapon.weaponName.ToUpper()}", ConsoleColor.DarkGreen);
        PrintColoredLine($"ARMOR: {gameData.gameSaves[pokemonIndex].armor.armorName.ToUpper()}", ConsoleColor.DarkGreen);
        Console.WriteLine();
        Console.WriteLine();
        PrintColoredLine("-- ATTACKS --", ConsoleColor.White);
        PrintColored("1", ConsoleColor.Yellow); PrintColoredLine($". {gameData.gameSaves[pokemonIndex].moves[0].moveName.ToUpper()}", ConsoleColor.White);
        PrintColored("2", ConsoleColor.Yellow); PrintColoredLine($". {gameData.gameSaves[pokemonIndex].moves[1].moveName.ToUpper()}", ConsoleColor.White);
        PrintColored("3", ConsoleColor.Yellow); PrintColoredLine($". {gameData.gameSaves[pokemonIndex].moves[2].moveName.ToUpper()}", ConsoleColor.White);
        PrintColored("4", ConsoleColor.Yellow); PrintColoredLine($". {gameData.gameSaves[pokemonIndex].moves[3].moveName.ToUpper()}", ConsoleColor.White);
        Console.WriteLine();

        // CHOOSE ATTACK
        bool validChoice = false;
        int[] cursorPosition = SaveCursor();

        do
        {
            PrintColored(">: ", ConsoleColor.Blue);
            string choice = ReadColored(ConsoleColor.Yellow);
            switch (choice)
            {
                case "1":
                    if (gameData.gameSaves[pokemonIndex].moves[0].moveName == "Empty")
                    {
                        RemoveLineAtSavedCursor(cursorPosition, 1);
                    }
                    else
                    {
                        AttackScreen(pokemonIndex, 0, opposition);
                    }
                    break;

                case "2":
                    if (gameData.gameSaves[pokemonIndex].moves[1].moveName == "Empty")
                    {
                        RemoveLineAtSavedCursor(cursorPosition, 1);
                    }
                    else
                    {
                        AttackScreen(pokemonIndex, 1, opposition);
                    }
                    break;

                case "3":
                    if (gameData.gameSaves[pokemonIndex].moves[2].moveName == "Empty")
                    {
                        RemoveLineAtSavedCursor(cursorPosition, 1);
                    }
                    else
                    {
                        AttackScreen(pokemonIndex, 2, opposition);
                    }
                    break;

                case "4":
                    if (gameData.gameSaves[pokemonIndex].moves[3].moveName == "Empty")
                    {
                        RemoveLineAtSavedCursor(cursorPosition, 1);
                    }
                    else
                    {
                        AttackScreen(pokemonIndex, 3, opposition);
                    }
                    break;

                default:
                    RemoveLineAtSavedCursor(cursorPosition, 1);
                    break;

            }
        } while (!validChoice);
    }
    private static void AttackScreen(int pokemonIndex, int moveNumber, Gladiator opponent)
    {
        Console.Clear();
        bool opponentChoice = OpponentAttack(pokemonIndex, opponent);
        string opponentChoiceStr = opponentChoice ? "Attack" : "Defend";

        if ((Convert.ToDouble(gameData.gameSaves[pokemonIndex].speed) * gameData.gameSaves[pokemonIndex].weapon.values[2] * gameData.gameSaves[pokemonIndex].armor.values[1]) < (Convert.ToDouble(opponent.speed) * opponent.weapon.values[2] * opponent.armor.values[1]))
        { // if opponent is faster than player
            WriteMessageColored($"Opponent used {opponentChoiceStr}.", 20, ConsoleColor.Red);
            PrintColored(" ... ", ConsoleColor.DarkGray); Console.ReadKey(true);
            if (opponentChoice)
            {
                if (ChanceOfPercentage(gameData.gameSaves[pokemonIndex].armor.values[2]))
                {
                    gameData.gameSaves[pokemonIndex].stamina -= Convert.ToInt32(opponent.attack * damageReduction * opponent.weapon.values[0] * gameData.gameSaves[pokemonIndex].armor.values[0]);
                    PrintColoredLine("", ConsoleColor.DarkGray);
                }
                else
                {
                    PrintColoredLine("(Missed!)", ConsoleColor.DarkGray); Console.ReadKey(true);
                }
                
                if (gameData.gameSaves[pokemonIndex].stamina <= 0)
                {
                    Console.Clear();
                    WipePokemon(pokemonIndex);
                    MainControl(false);
                }
                else
                {
                    WriteMessageColored($"{gameData.gameSaves[pokemonIndex].nickName} used {gameData.gameSaves[pokemonIndex].moves[moveNumber].moveName}!", 10, ConsoleColor.DarkGreen);
                    bool hitOrMiss = PokemonAttack(pokemonIndex, moveNumber, opponent, 1);
                    PrintColored(" ... ", ConsoleColor.DarkGray); Console.ReadKey(true);
                    if (!hitOrMiss) { PrintColoredLine("(Missed!)", ConsoleColor.DarkGray); Console.ReadKey(true); }
                    else { PrintColoredLine("", ConsoleColor.DarkGray); }
                    if (opponent.stamina <= 0)
                    {
                        WinRound(pokemonIndex, opponent);
                    }
                }
            }
            else
            {
                PrintColoredLine("", ConsoleColor.DarkGray);
                WriteMessageColored($"{gameData.gameSaves[pokemonIndex].nickName} used {gameData.gameSaves[pokemonIndex].moves[moveNumber].moveName}!", 10, ConsoleColor.DarkGreen);
                bool hitOrMiss = PokemonAttack(pokemonIndex, moveNumber, opponent, 0.5);
                PrintColored(" ... ", ConsoleColor.DarkGray); Console.ReadKey(true);
                if (!hitOrMiss) { PrintColoredLine("(Missed!)", ConsoleColor.DarkGray); Console.ReadKey(true); }
                else { PrintColoredLine("", ConsoleColor.DarkGray); }
                if (opponent.stamina <= 0)
                {
                    WinRound(pokemonIndex, opponent);
                }
            }

            
        }
        else
        {
            WriteMessageColored($"{gameData.gameSaves[pokemonIndex].nickName} used {gameData.gameSaves[pokemonIndex].moves[moveNumber].moveName}!", 10, ConsoleColor.DarkGreen);
            bool hitOrMiss = PokemonAttack(pokemonIndex, moveNumber, opponent, 1);
            PrintColored(" ... ", ConsoleColor.DarkGray); Console.ReadKey(true);
            if (!hitOrMiss) { PrintColoredLine("(Missed!)", ConsoleColor.DarkGray); Console.ReadKey(true); }
            else { PrintColoredLine("", ConsoleColor.DarkGray); }
            if (opponent.stamina <= 0)
            {
                WinRound(pokemonIndex, opponent);
            }
            else
            {
                WriteMessageColored($"Opponent used {opponentChoiceStr}.", 20, ConsoleColor.Red);
                PrintColored(" ... ", ConsoleColor.DarkGray); Console.ReadKey(true);

                if (opponentChoice)
                {
                    if (ChanceOfPercentage(gameData.gameSaves[pokemonIndex].armor.values[2]))
                    {
                        gameData.gameSaves[pokemonIndex].stamina -= Convert.ToInt32(opponent.attack * damageReduction * opponent.weapon.values[0] * gameData.gameSaves[pokemonIndex].armor.values[0]);
                        PrintColoredLine("", ConsoleColor.DarkGray);
                    }
                    else
                    {
                        PrintColoredLine("(Missed!)", ConsoleColor.DarkGray); Console.ReadKey(true);
                    }
                }


                if (gameData.gameSaves[pokemonIndex].stamina <= 0)
                {
                    Console.Clear();
                    WipePokemon(pokemonIndex);
                    MainControl(false);
                }
            }
        }

        DrawArena(pokemonIndex, opponent, true);
    }

    #endregion

    #region Game Features
    private static void SetupGladiator(int pokemonIndex)
    {
        int range = 20 + gameData.gameSaves[pokemonIndex].level;
        Random rng = new Random();
        Gladiator opposition = new Gladiator(rng.Next(range, range + 20), rng.Next(range - 15, range + 5), rng.Next(range - 15, range + 5), personalityTypes[rng.Next(0, personalityTypes.Length)]);

        if (rng.Next(1, 101) < (45 + gameData.gameSaves[pokemonIndex].level))
        {
            List<string> keyList = new List<string>(weapons.Keys);
            string weaponName = keyList[rng.Next(0, weapons.Count)];

            opposition.weapon.weaponName = weaponName;
            opposition.weapon.values = weapons[weaponName];
        }

        if (rng.Next(1, 101) < (45 + gameData.gameSaves[pokemonIndex].level))
        {
            List<string> keyList = new List<string>(armor.Keys);
            string armorName = keyList[rng.Next(0, weapons.Count)];

            opposition.armor.armorName = armorName;
            opposition.armor.values = armor[armorName];
        }

        musicPlayer.SoundLocation = location + "\\fight.wav";
        musicPlayer.PlayLooping();

        DrawArena(pokemonIndex, opposition, false);
    }
    private static bool PokemonAttack(int pokemonIndex, int moveNumber, Gladiator opponent, double defendFactor)
    {
        int weatherIndex = 0;
        switch (gameData.gameSaves[pokemonIndex].type)
        {
            case "Grass":
                weatherIndex = 0;
                break;

            case "Fire":
                weatherIndex = 1;
                break;

            case "Water":
                weatherIndex = 2;
                break;

            case "Electric":
                weatherIndex = 3;
                break;

        }

        if (gameData.gameSaves[pokemonIndex].moves[moveNumber].attackType == "Physical")
        {
            if (ChanceOfPercentage(opponent.armor.values[2]))
            {
                opponent.stamina -= Convert.ToInt32((gameData.gameSaves[pokemonIndex].moves[moveNumber].effectNum + gameData.gameSaves[pokemonIndex].attack) * defendFactor * damageReduction * opponent.armor.values[0] * weatherBoosts[weatherIndex]);
                return true;
            }
            else
            {
                return false;
            }
        }
        else if (gameData.gameSaves[pokemonIndex].moves[moveNumber].attackType == "Special")
        {
            if (ChanceOfPercentage(opponent.armor.values[2]))
            {
                opponent.stamina -= Convert.ToInt32((gameData.gameSaves[pokemonIndex].moves[moveNumber].effectNum + gameData.gameSaves[pokemonIndex].spAttack) * defendFactor * damageReduction * opponent.armor.values[0] * weatherBoosts[weatherIndex]);
                return true;
            }
            else
            {
                return false;
            }
            
        }
        else if (gameData.gameSaves[pokemonIndex].moves[moveNumber].attackType == "Status")
        {
            switch (gameData.gameSaves[pokemonIndex].moves[moveNumber].moveName)
            {
                case "Growl":
                    opponent.attack = Convert.ToInt32(opponent.attack * gameData.gameSaves[pokemonIndex].moves[moveNumber].effectNum);
                    break;

                case "Growth":
                    gameData.gameSaves[pokemonIndex].attack = Convert.ToInt32(gameData.gameSaves[pokemonIndex].moves[moveNumber].effectNum * gameData.gameSaves[pokemonIndex].attack);
                    break;

                case "Leech Seed":
                    if (gameData.gameSaves[pokemonIndex].stamina + gameData.gameSaves[pokemonIndex].moves[moveNumber].effectNum <= gameData.gameSaves[pokemonIndex].health)
                    {
                        gameData.gameSaves[pokemonIndex].stamina += Convert.ToInt32(gameData.gameSaves[pokemonIndex].moves[moveNumber].effectNum);
                    }
                    else
                    {
                        gameData.gameSaves[pokemonIndex].stamina = gameData.gameSaves[pokemonIndex].health;
                    }
                    break;

                case "Special Powder":
                    gameData.gameSaves[pokemonIndex].spAttack = Convert.ToInt32(gameData.gameSaves[pokemonIndex].moves[moveNumber].effectNum * gameData.gameSaves[pokemonIndex].spAttack);
                    break;

                case "Smokescreen":
                    opponent.speed = Convert.ToInt32(opponent.speed * gameData.gameSaves[pokemonIndex].moves[moveNumber].effectNum);
                    break;

                case "Tail Whip":
                    gameData.gameSaves[pokemonIndex].speed = Convert.ToInt32(gameData.gameSaves[pokemonIndex].speed * gameData.gameSaves[pokemonIndex].moves[moveNumber].effectNum);
                    break;

                case "Iron Defense":
                    opponent.attack = Convert.ToInt32(opponent.attack * gameData.gameSaves[pokemonIndex].moves[moveNumber].effectNum);
                    break;

                case "Charm":
                    if (gameData.gameSaves[pokemonIndex].stamina + gameData.gameSaves[pokemonIndex].moves[moveNumber].effectNum <= gameData.gameSaves[pokemonIndex].health)
                    {
                        gameData.gameSaves[pokemonIndex].stamina += Convert.ToInt32(gameData.gameSaves[pokemonIndex].moves[moveNumber].effectNum);
                    }
                    else
                    {
                        gameData.gameSaves[pokemonIndex].stamina = gameData.gameSaves[pokemonIndex].health;
                    }
                    break;

                case "Charge":
                    gameData.gameSaves[pokemonIndex].attack = Convert.ToInt32(gameData.gameSaves[pokemonIndex].moves[moveNumber].effectNum * gameData.gameSaves[pokemonIndex].attack);
                    gameData.gameSaves[pokemonIndex].spAttack = Convert.ToInt32(gameData.gameSaves[pokemonIndex].moves[moveNumber].effectNum * gameData.gameSaves[pokemonIndex].spAttack);
                    break;
            }
            return true;
        }
        else
        {
            return false;
        }
    }
    private static bool OpponentAttack(int pokemonIndex, Gladiator opponent)
    {
        int attackDefendRatio = 0;

        switch (opponent.personality)
        {
            case "Generous":
                attackDefendRatio = 10;
                break;

            case "Quick":
                attackDefendRatio = 70;
                break;

            case "Wise":
                attackDefendRatio = 30;
                break;

            case "Beheader":
                attackDefendRatio = 100;
                break;
        }

        int attackOrDefend = Random.Shared.Next(1, 101);

        return (attackOrDefend < attackDefendRatio);

    }
    private static void WipePokemon(int pokemonIndex)
    {
        musicPlayer.SoundLocation = location + "\\pokemondied.wav";
        musicPlayer.Play();

        if (!gameData.firstDeath)
        {
            gameData.firstDeath = true;
            WriteMessageColoredLine("ACHIEVEMENT GOT: FIRST DEATH", 10, ConsoleColor.DarkYellow);
            Console.WriteLine();
        }

        WriteMessageColoredLine("Your Pokémon bleeds out...", 10, ConsoleColor.Magenta);
        WriteMessageColoredLine("In its last breath, it says:", 50, ConsoleColor.Magenta);
        WriteMessageColoredLine($"\"{gameData.gameSaves[pokemonIndex].name}...\"", 100, ConsoleColor.Red);
        WriteMessageColoredLine($"\"{gameData.gameSaves[pokemonIndex].name[0]}{gameData.gameSaves[pokemonIndex].name[1]}{gameData.gameSaves[pokemonIndex].name[2]}{gameData.gameSaves[pokemonIndex].name[3]}...\"", 125, ConsoleColor.Red);
        WriteMessageColoredLine($"\"{gameData.gameSaves[pokemonIndex].name.ToUpper()[0]}... {gameData.gameSaves[pokemonIndex].name.ToUpper()[1]}...\"", 100, ConsoleColor.Red);
        WriteMessageColoredLine("...", 250, ConsoleColor.DarkGray);
        Console.ReadKey(true); Console.Clear();

        gameData.gameSaves.RemoveAt(pokemonIndex);
        SaveData();
    }
    private static void WinRound(int pokemonIndex, Gladiator opponent)
    {
        musicPlayer.SoundLocation = location + "\\anythingelse.wav";
        musicPlayer.PlayLooping();

        Console.Clear();
        gameData.gameSaves[pokemonIndex].LevelUp();
        bool learningNewMove = false;

        if (gameData.gameSaves[pokemonIndex].level % 7 == 0)
        {
            learningNewMove = true;
        }

        if (learningNewMove)
        {
            PrintColoredLine("+==================================+", ConsoleColor.DarkYellow);
            PrintColored("|             ", ConsoleColor.DarkYellow); PrintColored("YOU WIN!", ConsoleColor.DarkYellow); PrintColoredLine("             |", ConsoleColor.DarkYellow);
            PrintColoredLine("+==================================+", ConsoleColor.DarkYellow);
            Console.WriteLine();

            LearnNewMove(pokemonIndex);

            PrintColoredLine("+==================================+", ConsoleColor.DarkYellow);
            PrintColored("|             ", ConsoleColor.DarkYellow); PrintColored("YOU WIN!", ConsoleColor.DarkYellow); PrintColoredLine("             |", ConsoleColor.DarkYellow);
            PrintColoredLine("+==================================+", ConsoleColor.DarkYellow);
        }
        else
        {
            WriteMessageColoredLine("+==================================+", 10, ConsoleColor.DarkYellow);
            WriteMessageColored("|             ", 4, ConsoleColor.DarkYellow); WriteMessageColored("YOU WIN!", 50, ConsoleColor.DarkYellow); WriteMessageColoredLine("             |", 4, ConsoleColor.DarkYellow);
            WriteMessageColoredLine("+==================================+", 10, ConsoleColor.DarkYellow);
        }

        if (!gameData.firstKill)
        {
            gameData.firstKill = true;
            Console.WriteLine();
            WriteMessageColoredLine("ACHIEVEMENT GOT: FIRST KILL", 10, ConsoleColor.DarkYellow);
            SaveData();
        }

        Console.WriteLine(); int repWon = Convert.ToInt32(earnedRep * gameData.gameSaves[pokemonIndex].weapon.values[3] * gameData.gameSaves[pokemonIndex].armor.values[3]);
        WriteMessageColoredLine($"+{repWon} REPUTATION", 20, ConsoleColor.Red); gameData.gameSaves[pokemonIndex].rep += repWon;
        WriteMessageColoredLine($"YOU NOW HAVE {gameData.gameSaves[pokemonIndex].rep} REPUTATION", 20, ConsoleColor.Red);
        Console.WriteLine();
        WriteMessageColored("Would you like to ", 10, ConsoleColor.White); WriteMessageColored("scavenge", 20, ConsoleColor.Yellow); WriteMessageColored(" the body? ", 10, ConsoleColor.White); WriteMessageColoredLine("(-50 reputation)", 5, ConsoleColor.DarkGray);
        WriteMessageColored("Or perhaps you would like to ", 10, ConsoleColor.White); WriteMessageColored("prepare", 20, ConsoleColor.Yellow); WriteMessageColoredLine(" for the next fight?", 10, ConsoleColor.White);
        WriteMessageColored("Or... you could always ", 10, ConsoleColor.White); WriteMessageColored("leave", 20, ConsoleColor.Yellow); WriteMessageColored(" the arena.", 10, ConsoleColor.White); WriteMessageColoredLine(" (saves your progress)", 5, ConsoleColor.DarkGray);
        Console.WriteLine();

        bool validChoice = false;
        int[] cursorPosition = SaveCursor();

        do
        {
            PrintColored(">: ", ConsoleColor.Blue);
            string choice = ReadColored(ConsoleColor.Yellow);
            switch (choice)
            {
                case "scavenge":
                    if (gameData.gameSaves[pokemonIndex].rep >= 50)
                    {
                        gameData.gameSaves[pokemonIndex].rep -= 50;
                        LootBody(pokemonIndex, opponent);
                        validChoice = true;
                    }
                    else { RemoveLineAtSavedCursor(cursorPosition, 1); }
                    break;

                case "prepare":
                    Shop(pokemonIndex);
                    validChoice = true;
                    break;

                case "leave":
                    SaveData();
                    Console.Clear();
                    MainControl(false);
                    validChoice = true;
                    break;

                default:
                    RemoveLineAtSavedCursor(cursorPosition, 1);
                    break;

            }
        } while (!validChoice);
    }
    private static void LearnNewMove(int pokemonIndex)
    {
        List<Attack> attackList = new List<Attack>();

        switch (gameData.gameSaves[pokemonIndex].type)
        {
            case "Grass":
                attackList = attacksForGrass;
                break;

            case "Fire":
                attackList = attacksForFire;
                break;

            case "Water":
                attackList = attacksForWater;
                break;

            case "Electric":
                attackList = attacksForElectric;
                break;

        }

        bool slotsAvailable = false;
        int slotAvailable = 0;

        Attack emptyAttack = new Attack("Empty", "Empty", 0);

        for (int i = 0; i < 4; i++)
        {
            if (gameData.gameSaves[pokemonIndex].moves[i].moveName == "Empty")
            {
                slotsAvailable = true;
                slotAvailable = i;
                break;
            }
            else
            {
                for (int j = 0; j < attackList.Count; j++)
                {
                    if (attackList[j].moveName == gameData.gameSaves[pokemonIndex].moves[i].moveName)
                    {
                        attackList.RemoveAt(j);
                        break;
                    }
                }
            }
        }

        Attack randomAttack = attackList[Random.Shared.Next(0, attackList.Count)];

        if (slotsAvailable)
        {
            gameData.gameSaves[pokemonIndex].moves[slotAvailable] = randomAttack;
            WriteMessageColored($"{gameData.gameSaves[pokemonIndex].nickName} learned {randomAttack.moveName}!", 10, ConsoleColor.DarkGreen); WriteMessageColored(" ... ", 5, ConsoleColor.DarkGray);
            Console.ReadKey(true); Console.Clear();
        }
        else
        {
            WriteMessageColoredLine($"{gameData.gameSaves[pokemonIndex].nickName} can learn {randomAttack.moveName}, but you'll have to replace one of your attacks.", 5, ConsoleColor.White); 
            WriteMessageColored("Type the attack number to replace it, or ", 5, ConsoleColor.White); WriteMessageColored("keep", 10, ConsoleColor.Yellow); WriteMessageColoredLine(" your current attacks.", 5, ConsoleColor.White);
            Console.WriteLine();
            PrintColoredLine("-- ATTACKS --", ConsoleColor.White);
            PrintColored("1", ConsoleColor.Yellow); PrintColoredLine($". {gameData.gameSaves[pokemonIndex].moves[0].moveName.ToUpper()}", ConsoleColor.White);
            PrintColored("2", ConsoleColor.Yellow); PrintColoredLine($". {gameData.gameSaves[pokemonIndex].moves[1].moveName.ToUpper()}", ConsoleColor.White);
            PrintColored("3", ConsoleColor.Yellow); PrintColoredLine($". {gameData.gameSaves[pokemonIndex].moves[2].moveName.ToUpper()}", ConsoleColor.White);
            PrintColored("4", ConsoleColor.Yellow); PrintColoredLine($". {gameData.gameSaves[pokemonIndex].moves[3].moveName.ToUpper()}", ConsoleColor.White);
            Console.WriteLine();

            bool validChoice = false;
            int[] cursorPosition = SaveCursor();

            do
            {
                PrintColored(">: ", ConsoleColor.Blue);
                string choice = ReadColored(ConsoleColor.Yellow);
                switch (choice)
                {
                    case "1":
                        Console.Clear();
                        WriteMessageColoredLine($"Done! {gameData.gameSaves[pokemonIndex].nickName} forgot {gameData.gameSaves[pokemonIndex].moves[0].moveName} and learned {randomAttack.moveName}!", 5, ConsoleColor.DarkGreen);
                        gameData.gameSaves[pokemonIndex].moves[0] = randomAttack;
                        Console.ReadKey(true); Console.Clear();
                        validChoice = true;
                        break;

                    case "2":
                        Console.Clear();
                        WriteMessageColoredLine($"Done! {gameData.gameSaves[pokemonIndex].nickName} forgot {gameData.gameSaves[pokemonIndex].moves[1].moveName} and learned {randomAttack.moveName}!", 5, ConsoleColor.DarkGreen);
                        gameData.gameSaves[pokemonIndex].moves[1] = randomAttack;
                        Console.ReadKey(true); Console.Clear();
                        validChoice = true;
                        break;

                    case "3":
                        Console.Clear();
                        WriteMessageColoredLine($"Done! {gameData.gameSaves[pokemonIndex].nickName} forgot {gameData.gameSaves[pokemonIndex].moves[2].moveName} and learned {randomAttack.moveName}!", 5, ConsoleColor.DarkGreen);
                        gameData.gameSaves[pokemonIndex].moves[2] = randomAttack;
                        Console.ReadKey(true); Console.Clear();
                        validChoice = true;
                        break;

                    case "4":
                        Console.Clear();
                        WriteMessageColoredLine($"Done! {gameData.gameSaves[pokemonIndex].nickName} forgot {gameData.gameSaves[pokemonIndex].moves[3].moveName} and learned {randomAttack.moveName}!", 5, ConsoleColor.DarkGreen);
                        gameData.gameSaves[pokemonIndex].moves[3] = randomAttack;
                        Console.ReadKey(true); Console.Clear();
                        validChoice = true;
                        break;

                    case "keep":
                        Console.Clear();
                        WriteMessageColoredLine($"Alright! {gameData.gameSaves[pokemonIndex].nickName} forgot {randomAttack.moveName}.", 5, ConsoleColor.DarkGreen);
                        Console.ReadKey(true); Console.Clear();
                        validChoice = true;
                        break;

                    default:
                        RemoveLineAtSavedCursor(cursorPosition, 1);
                        break;

                }
            } while (!validChoice);
        }


    }
    private static void LootBody(int pokemonIndex, Gladiator opponent)
    {
        Console.Clear();
        WriteMessageColoredLine("The ENEMY was holding:", 5, ConsoleColor.White);
        PrintColored("WEAPON", ConsoleColor.Yellow); WriteMessageColoredLine($": {opponent.weapon.weaponName}", 5, ConsoleColor.White);
        PrintColored("ARMOR", ConsoleColor.Yellow); WriteMessageColoredLine($": {opponent.armor.armorName}", 5, ConsoleColor.White);
        Console.WriteLine();

        PrintColored("Do you want to equip the ", ConsoleColor.White); PrintColored("weapon", ConsoleColor.Yellow); PrintColored(", the ", ConsoleColor.White); PrintColored("armor", ConsoleColor.Yellow); PrintColored(", ", ConsoleColor.White); PrintColored("both", ConsoleColor.Yellow); PrintColored(" or ", ConsoleColor.White); PrintColored("nothing", ConsoleColor.Yellow); PrintColoredLine("?", ConsoleColor.White);

        bool validChoice = false;
        int[] cursorPosition = SaveCursor();

        do
        {
            PrintColored(">: ", ConsoleColor.Blue);
            string choice = ReadColored(ConsoleColor.Yellow);
            switch (choice)
            {
                case "weapon":
                    Console.Clear();
                    gameData.gameSaves[pokemonIndex].weapon.weaponName = opponent.weapon.weaponName;
                    gameData.gameSaves[pokemonIndex].weapon.values = opponent.weapon.values;
                    WriteMessageColoredLine($"Eqiupped {opponent.weapon.weaponName}.", 10, ConsoleColor.White);
                    validChoice = true;
                    break;

                case "armor":
                    Console.Clear();
                    gameData.gameSaves[pokemonIndex].armor.armorName = opponent.armor.armorName;
                    gameData.gameSaves[pokemonIndex].armor.values = opponent.armor.values;
                    WriteMessageColoredLine($"Eqiupped {opponent.armor.armorName}.", 10, ConsoleColor.White);
                    validChoice = true;
                    break;

                case "both":
                    Console.Clear();
                    gameData.gameSaves[pokemonIndex].weapon.weaponName = opponent.weapon.weaponName;
                    gameData.gameSaves[pokemonIndex].weapon.values = opponent.weapon.values;
                    gameData.gameSaves[pokemonIndex].armor.armorName = opponent.armor.armorName;
                    gameData.gameSaves[pokemonIndex].armor.values = opponent.armor.values;
                    WriteMessageColoredLine($"Eqiupped {opponent.weapon.weaponName} and {opponent.armor.armorName}.", 10, ConsoleColor.White);
                    validChoice = true;
                    break;

                case "nothing":
                    WriteMessageColoredLine($"Moving on then...", 10, ConsoleColor.White);
                    validChoice = true;
                    break;

                default:
                    RemoveLineAtSavedCursor(cursorPosition, 1);
                    break;

            }
        } while (!validChoice);

        WriteMessageColoredLine("To the next battle...", 10, ConsoleColor.Red);
        Console.ReadKey(true); Console.Clear();

        SetupGladiator(pokemonIndex);
    }
    private static void Shop(int pokemonIndex)
    {
        Console.Clear();
        WriteMessageColoredLine("+==================================+", 10, ConsoleColor.DarkGreen);
        WriteMessageColored("|               ", 4, ConsoleColor.DarkGreen); WriteMessageColored("SHOP", 50, ConsoleColor.DarkGreen); WriteMessageColoredLine("               |", 4, ConsoleColor.DarkGreen);
        WriteMessageColoredLine("+==================================+", 10, ConsoleColor.DarkGreen);
        Console.WriteLine();
        int cost = Random.Shared.Next(15, 40);
        WriteMessageColoredLine($"HP: {gameData.gameSaves[pokemonIndex].stamina}/{gameData.gameSaves[pokemonIndex].health}", 5, ConsoleColor.DarkGreen);
        WriteMessageColoredLine($"REPUTATION: {gameData.gameSaves[pokemonIndex].rep}", 5, ConsoleColor.Red);
        Console.WriteLine();
        WriteMessageColoredLine($"One 'Healing Elixir' will cost you {cost} reputation.", 5, ConsoleColor.White);
        WriteMessageColored("Will you ", 5, ConsoleColor.White); WriteMessageColored("buy", 10, ConsoleColor.Yellow); WriteMessageColored(" or ", 5, ConsoleColor.White); WriteMessageColored("leave", 10, ConsoleColor.Yellow); WriteMessageColoredLine("?", 5, ConsoleColor.White);
        Console.WriteLine();

        bool validChoice = false;
        int[] cursorPosition = SaveCursor();

        do
        {
            PrintColored(">: ", ConsoleColor.Blue);
            string choice = ReadColored(ConsoleColor.Yellow);
            
            switch (choice)
            {
                case "buy":
                    Console.Clear();
                    if (gameData.gameSaves[pokemonIndex].rep >= cost)
                    {
                        gameData.gameSaves[pokemonIndex].rep -= cost;
                        gameData.gameSaves[pokemonIndex].stamina = gameData.gameSaves[pokemonIndex].health;
                        WriteMessageColoredLine($"Your Pokémon is healed to the max!", 10, ConsoleColor.DarkGreen);
                    }
                    else
                    {
                        WriteMessageColoredLine("You don't have enough reputation, silly!", 20, ConsoleColor.Red);
                    }
                    validChoice = true;
                    break;

                case "leave":
                    Console.Clear();
                    WriteMessageColoredLine("Leaving shop.", 5, ConsoleColor.White);
                    validChoice = true;
                    break;

                default:
                    RemoveLineAtSavedCursor(cursorPosition, 1);
                    break;
            }

        } while (!validChoice);

        WriteMessageColoredLine("To the next battle...", 10, ConsoleColor.Red);
        Console.ReadKey(true); Console.Clear();

        SetupGladiator(pokemonIndex);
    }

    #endregion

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
    private static string ReadColoredUnmodified(ConsoleColor color)
    {
        Console.ForegroundColor = color;
        string message = Console.ReadLine() ?? "";
        Console.ResetColor();
        return message.Trim();
    }

    private static int[] SaveCursor()
    {
        return new int[] { Console.CursorLeft, Console.CursorTop};
    }

    private static void RemoveLineAtSavedCursor(int[] cursorPos, int moveUpAmount)
    {
        int[] currentCursorPos = SaveCursor();
        Console.SetCursorPosition(0, cursorPos[1]);
        Console.WriteLine("                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                            ");
        Console.SetCursorPosition(currentCursorPos[0], currentCursorPos[1] - moveUpAmount);
    }
    
    private static void SaveData()
    {
        string json = JsonSerializer.Serialize(gameData, jsonOptions);
        File.WriteAllText("savedata.json", json);
    }

    private static bool ChanceOfPercentage(double percent)
    {
        int realPercent = Convert.ToInt32(percent * 100);
        return (Random.Shared.Next(1, 101) < realPercent);
    }

    #endregion
}