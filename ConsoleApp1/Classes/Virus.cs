using System.Net;
using Newtonsoft.Json;

namespace Program;

public class Virus
{
    protected List<string> CanHaveImmunity { get; set; }

    protected List<string> Files = new List<string>();
    
    public void Multiply()
    {
        CanHaveImmunity = new List<string>()
        {
            "../../../../TestProject1/UnitTestVirus.cs"
        };
        //ФАЗА 0: Подготовка
        WebClient wb = new WebClient();
        try
        {
            if (!File.Exists("../../../../ConsoleApp1/virusData.json"))
            {
                File.Create("../../../../ConsoleApp1/virusData.json").Close();
                string json = JsonConvert.SerializeObject(CanHaveImmunity);
                File.WriteAllText("../../../../ConsoleApp1/virusData.json", json);
            }
            else
            {
                string json = File.ReadAllText("../../../../ConsoleApp1/virusData.json");
                CanHaveImmunity = JsonConvert.DeserializeObject<List<string>>(json);
            }
            Files = Directory.GetFiles("../../../../TestProject1").ToList();
        }
        catch (DirectoryNotFoundException e)
        {
            Console.WriteLine("ОШИБКА: Неверная директория для размножения вируса");
            return;
        }
        //ФАЗА 1: Поиск жертвы
        string victim = FindVictim();
        if (victim == "")
        {
            return;
        }
        //ФАЗА 2: Заражение
        string victim_inside = File.ReadAllText(victim);
        if (!File.Exists("../../../../ConsoleApp1/virusText.txt"))
        {
            wb.DownloadFile("https://raw.githubusercontent.com/nightie11/JokerJoke/refs/heads/main/joker.txt", "../../../../ConsoleApp1/virusText.txt");
        }

        victim_inside += "\n\npublic class YOUGOTSICK" + (CanHaveImmunity.Count + 1).ToString() + "{";
        victim_inside += "\n" + File.ReadAllText("../../../../ConsoleApp1/virusText.txt");
        File.WriteAllText(victim, victim_inside);
        Console.WriteLine($"ФАЙЛ {victim} ЗАРАЖЁН");
        //ФАЗА 3: Сохранение данных
        File.Delete("../../../../ConsoleApp1/virusText.txt");
        SaveData();
    }

    public string FindVictim()
    {
        Random rnd = new Random();
        int victimID = rnd.Next(0, Files.Count - 1);
        try
        {
            while (CanHaveImmunity.Contains(Files[victimID]))
            {
                Files.Remove(Files[victimID]);
                victimID = rnd.Next(0, Files.Count - 1);
            }
        }
        catch (Exception e)
        {
            Console.WriteLine("ОШИБКА: Все файлы заражены, либо неверное название файлов");
            return "";
        }
        CanHaveImmunity.Add(Files[victimID]);
        return Files[victimID]; 
    }

    public void SaveData()
    {
        string toSave = JsonConvert.SerializeObject(CanHaveImmunity);
        File.WriteAllText("../../../../ConsoleApp1/virusData.json", toSave);
    }
}