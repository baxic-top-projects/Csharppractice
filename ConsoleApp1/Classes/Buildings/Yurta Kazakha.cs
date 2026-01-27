using System.Diagnostics;
using System.Threading;

namespace Program;

public class Yurta_Kazakha : Room
{
    public override string Exist()
    {
        Process.Start(new ProcessStartInfo("https://www.myinstants.com/media/sounds/eee-kutak-bash.mp3") { UseShellExecute = true });
        Thread.Sleep(100);
        for (int i = 0; i < 50; i++)
        {
            Process.Start(new ProcessStartInfo("https://i.pinimg.com/736x/83/7c/65/837c656dba6e9b79bb17776dc9f0c306.jpg") { UseShellExecute = true });
            Thread.Sleep(200);
        }

        return "exist";
    }
}