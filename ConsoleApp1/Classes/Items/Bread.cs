namespace Program;

public class Bread : Item
{
    public string Type { get; set; }
    public int Calories { get; set; }
    public Bread(string type, int calories, string material, int width, int weight)
    {
        this.Type = type;
        this.Calories = calories;
        base.material = material;
        base.width = width;
        base.weight = weight;
    }
    public override string Take()
    {
        return "Bread taken";
    }
    public int SliceCount(int slices)
    {
        if (slices <= 0) return 0;
        return slices;
    }
}