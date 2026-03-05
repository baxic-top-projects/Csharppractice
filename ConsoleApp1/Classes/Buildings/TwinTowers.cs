
namespace Program
{
    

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
        }

        public Floor GetFloor(int number)
        {
            return Floors.FirstOrDefault(f => f.Number == number);
        }

        public void ShowStatus()
        {
            foreach (var floor in Floors)
            {
                floor.ShowInfo();
            }
        }
    }
}