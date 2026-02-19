namespace Program;

public class Example : Citizen
{
    public Example()
    {
        Random rnd = new Random();
        this.Name = Names[rnd.Next(0, Names.Count)].ToString();
    }
    
    public override void Sleep()
    {
        Console.WriteLine("Житель спит");
    }
    
    public static List<string> Names = new List<string>()
    {
        "Андрей",
        "Сергей",
        "Платон"
    };
}