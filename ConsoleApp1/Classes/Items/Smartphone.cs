namespace Program;

public class Smartphone : Item
{
    public Smartphone(string material, int width, int weight)
    {
        base.material = material;
        base.width = width;
        base.weight = weight;
    }

    public override string Take()
    {
        return "d";
    }
    
    public bool HasCamera(int megapixels)
    {
        return megapixels > 0;
    }
    
    public int CalculateBatteryLife(int hours)
    {
        int result = 0;

        while (hours > 0)
        {
            int hour = hours % 10;
            hours /= 10;

            try
            {
                result = checked(result * 10 + hour);
            }
            catch (OverflowException)
            {
                return 24; // стандартная автономность в часах
            }
        }

        return result;
    }
}