namespace Program;

public class Kstovo
{
    protected Citizen up = new Kstoves(10);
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
        Naselenie += delta;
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
    
    public List<Citizen> Citizens { get; set; }
    
    public int Population
    {
        get { return Citizens.Count; }
        set { }
    }
    
    public Kstovo(int Population)
    {
        for (int i = 0; i < Population; i++){ Citizens.Add(new Spider()); }
        for (int i = 0; i < 5; i++)
        {
            
        }
    }
    public void UseKstoves()
    {
        Console.WriteLine($"Житель Кстово: {up.Name}");
        up.Sleep();
    }

    public int CompareVersionsViaKstoves(string version1, string version2)
    {
        if (up is Kstoves kstoves)
            return kstoves.CompareVersion(version1, version2);
        return 0;
    }
}
