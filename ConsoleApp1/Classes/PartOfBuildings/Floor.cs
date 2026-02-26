namespace Program;

public class Floor
{
    public int Number { get; set; }
    public List<string> Tenants { get; set; }
    public bool IsOccupied => Tenants.Any();

    public Floor(int number)
    {
        Number = number;
        Tenants = new List<string>();
    }

    public void AddTenant(string tenant)
    {
        Tenants.Add(tenant);
        Console.WriteLine($"Этаж {Number}: добавлен арендатор '{tenant}'");
    }

    public void RemoveTenant(string tenant)
    {
        if (Tenants.Remove(tenant))
            Console.WriteLine($"Этаж {Number}: удален арендатор '{tenant}'");
    }

    public void ShowInfo()
    {
        Console.WriteLine($"Этаж {Number}: {(IsOccupied ? string.Join(", ", Tenants) : "пусто")}");
    }
}