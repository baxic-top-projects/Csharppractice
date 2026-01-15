namespace Program;

public class sofa : Item
{
    public sofa(string material, int width, int weight)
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