using System.Diagnostics;
namespace Program;

public class Yurta_Kazakha : Room
{
    public override void Exist()
    {
        Process.Start(new ProcessStartInfo("https://i.pinimg.com/736x/83/7c/65/837c656dba6e9b79bb17776dc9f0c306.jpg") { UseShellExecute = true });
        Thread.Sleep(150);
    }
}