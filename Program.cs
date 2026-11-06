using System.Text.Json;
using static System.Net.WebRequestMethods;

class PocketMonster
{
    public string identity;
    public int level;
    public string Move1;
    public string Move2;
    public string Move3;
    public string Move4;
    
    public PocketMonster(string identity)
    {
        this.identity = identity;
    }

    public int Move1()
    {

    }


}


internal class Program
{
    private static async Task Main(string[] args)
    {
        Console.WriteLine("Hello, World!");

        HttpClient client = new HttpClient();
        
        string bulbasaur = "https://pokeapi.co/api/v2/pokemon/1";

        JsonDocument doc = JsonDocument.Parse(await client.GetStringAsync(bulbasaur));

        List<string> allMoves = new List<string>();

        Dictionary<string, int> learnedMoves = new Dictionary<string, int>();



        for (int i = 0; i < doc.RootElement.GetProperty("moves").GetArrayLength(); i++)
        {
            string info = doc.RootElement.GetProperty("moves")[i].GetProperty("move").GetProperty("name").GetString() ?? "";

            for (int j = 0; j < doc.RootElement.GetProperty("moves")[i].GetProperty("version_group_details").GetArrayLength(); j++)
            {
                int levelLearned = doc.RootElement.GetProperty("moves")[i].GetProperty("version_group_details")[j].GetProperty("level_learned_at").GetInt32();

                if (levelLearned > 0) 
                {
                    learnedMoves.Add(info, levelLearned);
                    break;
                }
            }

            allMoves.Add(info);
        }

        for (int i = 0; i < learnedMoves.Count(); i++)
        {
            Console.WriteLine($"{learnedMoves.ElementAt(i).Key} - {learnedMoves.ElementAt(i).Value}");
        }

        
    }
}