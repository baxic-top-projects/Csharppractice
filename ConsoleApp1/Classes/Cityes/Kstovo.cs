namespace Program;

public class Kstovo
{
<<<<<<< Updated upstream
    private Citizen up = new Kstoves();
=======
    protected Citizen up = new Kstoves(10);
>>>>>>> Stashed changes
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
<<<<<<< Updated upstream
    public int CompareVersionsViaKstoves(string version1, string version2)
    {
        if (up is Kstoves kstoves)
            return kstoves.CompareVersion(version1, version2);
=======
    
    public int CompareVersionsViaKstoves(1, 2)
    {
        if (up is Kstoves kstoves)
            return kstoves.();
>>>>>>> Stashed changes
        return 0;
    }
}
    
 