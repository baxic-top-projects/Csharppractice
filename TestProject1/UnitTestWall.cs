using Program;

namespace Buildings;

public class Wall : ClassRoom
{
    public override string Exist()
    {
        return "Стена существует и выполняет свою функцию";
    }
    
    public static int CalculateArea(int width, int height)
    {
        // Проверка на переполнение
        if (width == 0 || height == 0)
            return 0;
            
        // Проверка на отрицательные значения
        if (width < 0 || height < 0)
            return -1; // Ошибка: отрицательные размеры
            
        // Проверка на переполнение при умножении
        if (width > int.MaxValue / height)
            return 0; // Переполнение
            
        return width * height;
    }
    
    public static string GetMaterialType(int code)
    {
        string result = "";
        int tempCode = code;
        
        // Преобразуем код в строку материала
        while (tempCode > 0)
        {
            int digit = tempCode % 10;
            tempCode /= 10;
            
            switch (digit)
            {
                case 1:
                    result = "Кирпич" + result;
                    break;
                case 2:
                    result = "Бетон" + result;
                    break;
                case 3:
                    result = "Дерево" + result;
                    break;
                case 4:
                    result = "Гипсокартон" + result;
                    break;
                default:
                    result = "Неизвестный материал" + result;
                    break;
            }
            
            if (tempCode > 0)
                result = " + " + result;
        }
        
        return string.IsNullOrEmpty(result) ? "Не указан" : result;
    }
}