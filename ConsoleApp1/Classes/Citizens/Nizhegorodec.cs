namespace Program;

public class Nizhegorodec : Citizen
{
    public Nizhegorodec()
    {
        Random rnd = new Random();
        this.Name = Names[rnd.Next(0, Names.Count)].ToString();
    }
    
    public override void Sleep()
    {
        Console.WriteLine("Житель спит");
    }

    public void WaitForABus()
    {
        this.Alive = false;
    }
    
    public static List<string> Names = new List<string>()
    {
        "Степан",
        "Максим",
        "Привет, меня зовут Паша и я диктор канала Мастерская Настроения"
    };
}