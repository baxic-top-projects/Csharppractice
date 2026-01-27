using Program;


namespace TestProject1;

public class testCandle : Candle
{
    Candle obj2 = new();
    
    [Test]
    public void Candle()
    {
        testCandle gar = new testCandle();
        gar.Candle();
    }
}