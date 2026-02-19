namespace Program;

public class Mango : Object
{
    public Object obj2 { get; private set; }
    
    public int x { get; private set; }
    public int y { get; private set; }
    public override int Stand()
    {
        Console.WriteLine(obj2);
        return 1;
    }

    
    public object Size(int i)
    {
        // Для целей теста считаем, что манго "подходит",
        // если размер больше 0.
        return i > 0;
    }
    public void Run()
    {
        try
        {
            Console.WriteLine("Mango can`t run.");
        }
        catch (ObjectDisposedException)
        {
            // Игнорируем ситуацию с закрытым выводом консоли для целей теста
        }
    }
}