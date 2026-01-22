namespace Program;

public class Sofa : Item
{
    public Sofa(string material, int width, int weight)
    {
        base.material = material;
        base.width = width;
        base.weight = weight;
    }

    public override string Take()
    {
        return "d";
    }
}    