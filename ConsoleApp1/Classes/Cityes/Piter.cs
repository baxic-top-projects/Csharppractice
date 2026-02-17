
namespace Program;

public class Piter
{
    public string Nazvanie { get; set; }
    public int Naselenie { get; set; }
    public double Ploshad { get; set; }
    public int KolichestvoDomov { get; set; } 

    public Piter()
    {
        Nazvanie = "Зелёное";
    }
    public Piter(string nazvanie, int naselenie, double ploshad, int kolichestvoDomov)
    {
        Nazvanie = nazvanie;
        Naselenie = naselenie;
        Ploshad = ploshad;
        KolichestvoDomov = kolichestvoDomov;
    }
    public void VuvodInfo()
    {
        Console.WriteLine($"Название: {Nazvanie}");
        Console.WriteLine($"Население: {Naselenie} человек");
        Console.WriteLine($"Площадь: {Ploshad} кв. км");
        Console.WriteLine($"Количество домов: {KolichestvoDomov}");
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
    public void IzmKolichestvoDomov(int delta)
    {
        KolichestvoDomov += delta;
        if (KolichestvoDomov < 0)
        {
            KolichestvoDomov = 0;
        }
    }
    public double PlotnostNaseleniya() 
    {
        if (Ploshad > 0)
            return Naselenie / Ploshad;
        else
            return 0;
    }
}