using System;

public class Cityes
{
    // Свойства города
    public string Name { get; set; }
    public int Population { get; set; }
    public double Area { get; set; } // Площадь в квадратных километрах

    // Конструктор
    public Cityes(string name, int population, double area)
    {
        Name = name;
        Population = population;
        Area = area;
    }

    // Метод для отображения информации о городе
    public void DisplayInfo()
    {
        Console.WriteLine($"Город: {Name}");
        Console.WriteLine($"Население: {Population} человек");
        Console.WriteLine($"Площадь: {Area} км²");
    }
}

class Cyties
{
    static void Main(string[] args)
    {
        // Создаем объект города Мурино
        Cityes murino = new Cityes("Мурино", 50000, 5.5);

        // Отображаем информацию о городе
        murino.DisplayInfo();
    }
}
