using System.Collections.Generic;
using System.Diagnostics;
using System.Net;
using Program;
using System.Diagnostics;
using System.Net;
using Program;
namespace TestProject1;

public class Room
{
    [Test]
    public void Test_Room()
    {
        Program.Room room = new ClassRoom();
        room.Exist();
    }
    
    [Test]
    public void Kazakhstan()
    {
        Yurta_Kazakha urzuldim =  new Yurta_Kazakha();
        urzuldim.Exist();
    }

    [Test]
    public void Corridor()
    {
        Corridor corridor = new Corridor();
        corridor.Exist();
    }
}


