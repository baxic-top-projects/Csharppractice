using System.Diagnostics;
namespace Program;

public class Surgut
{
    public List<Citizen> Citizens { get; set; }
    
    public int Population
    {
        get { return Citizens.Count; }
        set { }
    }
    
    public string Foundation {
        get { return "???"; }
    }
    
    public Surgut(int Population)
    {
        for (int i = 0; i < Population; i++){ Citizens.Add(new Spider()); }
        for (int i = 0; i < 5; i++)
        {
            Console.WriteLine("Сургута не существует");
            Thread.Sleep(2000);
        }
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