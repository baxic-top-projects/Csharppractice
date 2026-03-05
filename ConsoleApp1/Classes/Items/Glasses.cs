namespace Program;

public class Glasses : Item
{
    public Glasses(string material, int width, int weight, double diopter, string lensColor)
    {
        base.material = material;
        base.width = width;
        base.weight = weight;
        this.diopter = diopter;
        this.lensColor = lensColor;
    }

    private double diopter;        // Диоптрии (сила линз)
    private string lensColor;      // Цвет линз

    public override string Take()
    {
        return "Очки взяты";
    }

    // Метод для надевания очков
    public string PutOn()
    {
        return "Очки надеты";
    }

    // Метод для снятия очков
    public string TakeOff()
    {
        return "Очки сняты";
    }

    // Метод для протирки очков
    public string Clean()
    {
        return "Очки протерты";
    }

    // Метод для регулировки дужек
    public string AdjustTemples()
    {
        return "Дужки отрегулированы";
    }

    // Метод для получения информации об очках
    public string GetGlassesInfo()
    {
        return $"Очки: материал - {material}, ширина - {width} мм, вес - {weight} г, " +
               $"диоптрии - {diopter}, цвет линз - {lensColor}";
    }
}