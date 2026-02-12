namespace Program;

public class Kstovo
{
    public string Nazwa { get; set; }
    public int Naselenie { get; set; }
    public int Ploshad {get; set;}

    public Kstovo(string nazvanie, int naselenie, int ploshad)
    {
        Nazwa = nazvanie;
        Naselenie = naselenie;
        Ploshad = ploshad;
    }
    public Kstovo()
    {
    }
    public void IzmNaselenie(int delta)
    {
        Nazwa += delta;
        if (Naselenie < 0)
        {
            Naselenie = 0;
        }
    }
    public void IzmPloshad(int delta)
    {
        Ploshad += delta;
        if (Ploshad < 0)
        {
            Ploshad = 0;
        }
    }
}
    
 