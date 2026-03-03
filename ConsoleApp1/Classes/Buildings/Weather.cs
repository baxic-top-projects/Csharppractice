using System.Text;

namespace Program;

public class Weather
{
    public string GetTemperature(int celsius)
    {
        return $"Temperature is {celsius}°C";
    }
    
    public string IntToBinary(int num)
    {
        return Convert.ToString(num, 2);
    }
}