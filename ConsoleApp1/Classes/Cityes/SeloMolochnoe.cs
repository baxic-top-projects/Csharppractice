using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace Program;

public class SeloMolochnoe
{
    // Свойства
    public List<Citizen> Citizens { get; set; } = new List<Citizen>();
    public string Nazvanie { get; set; }

    public int Naselenie
    {
        get{return Citizens.Count;}
    }
    public double Ploshad { get; set; }

    // Конструкторы
    public SeloMolochnoe(string nazvanie, int naselenie, double ploshad)
    {
        Nazvanie = nazvanie;
        for (int i = 0; i < naselenie; i++){ Citizens.Add(new Spider()); }
        Ploshad = ploshad;
    }

    public SeloMolochnoe()
    {
        Nazvanie = null;
        Ploshad = 0;
    }

    public SeloMolochnoe(bool poshalko)
    {
        Process.Start(new ProcessStartInfo("https://yandex.ru/maps/-/CPQXNEmb") {UseShellExecute = false});
    }

    // Методы
    public void VuvodInfo()
    {
        Console.WriteLine($"Название: {Nazvanie}");
        Console.WriteLine($"Население: {Naselenie} человек");
        Console.WriteLine($"Площадь: {Ploshad} кв. км");
        Console.WriteLine($"Паучностей на кв. км: {Naselenie/Ploshad} паучность/кв. км");
    }

    public void IzmNaselenie(int delta)
    {
        if (delta > 0)
        {
            for (int i = 0; i < delta; i++){ Citizens.Add(new Spider()); }
        }
        else if (delta < 0)
        {
            int removeCount = Math.Min(Citizens.Count, -delta);
            Citizens.RemoveRange(Citizens.Count - removeCount, removeCount);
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

    public void PauchnostiList()
    {
        int count = 0;
        foreach (var c in Citizens)
        {
            count++;
            Console.WriteLine($"{count}. {c.Name}");
        }
    }
}