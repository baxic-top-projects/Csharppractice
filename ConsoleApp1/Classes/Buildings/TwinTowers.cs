
namespace Program
{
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

    public class Tower
    {
        public string Name { get; set; }
        public List<Floor> Floors { get; set; }
        public int TotalFloors => Floors.Count;
        public int OccupiedFloors => Floors.Count(f => f.IsOccupied);

        public Tower(string name, int numberOfFloors)
        {
            Name = name;
            Floors = new List<Floor>();
            for (int i = 1; i <= numberOfFloors; i++)
            {
                Floors.Add(new Floor(i));
            }

            Console.WriteLine($"Построена башня '{Name}' с {numberOfFloors} этажами");
        }

        public Floor GetFloor(int number)
        {
            return Floors.FirstOrDefault(f => f.Number == number);
        }

        public void ShowStatus()
        {
            Console.WriteLine($"\n=== Башня '{Name}' ===");
            Console.WriteLine($"Всего этажей: {TotalFloors}, занято: {OccupiedFloors}");
            foreach (var floor in Floors)
            {
                floor.ShowInfo();
            }
        }
    }
}