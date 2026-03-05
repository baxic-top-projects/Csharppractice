namespace Program;

public class Mango : Object
{
    public Object obj2 { get; private set; }
    
    public int x { get; private set; }
    public int y { get; private set; }
    public override int Stand()
    {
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
    }
}