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
    }

    public void RemoveTenant(string tenant)
    {
        Tenants.Remove(tenant);
    }

    public void ShowInfo()
    {
    }
}