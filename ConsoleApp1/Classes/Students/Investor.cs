namespace Program;

public class Investor
{
    private string _name;
    public Investor(string name) { _name = name; }

    // Метод, который будет реагировать на событие.
    // Его сигнатура должна соответствовать делегату PriceChangedHandler.
    public void OnStockPriceChanged(decimal oldPrice, decimal newPrice)
    {
        Console.WriteLine($"{_name}: Цена акции изменилась с {oldPrice:C} на {newPrice:C}");
    }
}