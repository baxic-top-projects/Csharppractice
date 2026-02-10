namespace Program;

public class SeloMolochnoe
{
    // Свойства
    public string Nazvanie { get; set; }
    public int Naselenie { get; set; }
    public double Ploshad { get; set; }

    // Конструкторы
    public SeloMolochnoe()
    {
    }

    public SeloMolochnoe(string nazvanie, int naselenie, double ploshad)
    {
        Nazvanie = nazvanie;
        Naselenie = naselenie;
        Ploshad = ploshad;
    }

    // Методы
    public void VuvodInfo()
    {
        Console.WriteLine($"Название: {Nazvanie}");
        Console.WriteLine($"Население: {Naselenie} человек");
        Console.WriteLine($"Площадь: {Ploshad} кв. км");
    }

    public void IzmNaselenie(int delta)
    {
        Naselenie += delta;
        if (Naselenie < 0)
        {
            Naselenie = 0;
        }
    }

    public void IzmPloshad(double delta)
    {
        Ploshad += delta;
        if (Ploshad < 0)
        {
            Ploshad = 0;
        }
    }
}

class Program
{
    static void Main(string[] args)
    {
        SeloMolochnoe selo = new SeloMolochnoe("Молочное", 1000, 5.5);
        selo.VuvodInfo();

        selo.IzmNaselenie(500);
        selo.IzmPloshad(1.2);

        Console.WriteLine("После изменений:");
        selo.VuvodInfo();
    }
}