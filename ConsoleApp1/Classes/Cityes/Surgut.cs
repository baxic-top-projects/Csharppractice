using System.Diagnostics; 
namespace Program;

public class Surgut
{
    public Dictionary<string, string> info = new Dictionary<string, string>()
    {
        ["Населние"] = "???",
        ["Дата основания"] = "???",
        ["Торт"] = "Ложь",
        ["Сургута не существует"] = "Правда"
    };

    public string Population
    {
        get { return info["Населние"];}
        set{}
    }
    
    public string Foundation
    {
        get { return info["Дата основания"];}
        set{}
    }
    
    public Surgut()
    {
        Thread.Sleep(1000);
        for (int i = 0; i < 5; i++)
        {
            Console.WriteLine("Сургута не существует");
            Thread.Sleep(2000);
        }
        Message("Чего ты ждёшь?", 2000);
        Message("Ничего дальше не будет", 2000);
        Console.ForegroundColor = ConsoleColor.Red;
        Message("Предупреждаю тебя: Если не остановишь процесс - пожалеешь", 5000);
        Message("Ладно", 2000);
        Message("3", 1000);
        Message("2", 1000);
        Message("1", 1000);
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("Здесь должны было открываться 50 окон, но юнит тест не позволяет предупредить вас");
    }

    public void ThyEndIsNow()
    {
        for (int i = 0; i < 50; i++)
        {
            Process.Start(new ProcessStartInfo("https://i.pinimg.com/736x/22/40/1e/22401e8ad92d810dbde3574f7cd0cd4e.jpg") { UseShellExecute = false });
            Thread.Sleep(100);
        }
    }

    public void Message(string text, int time_offset)
    {
        Console.WriteLine(text);
        Thread.Sleep(time_offset);
    }
}