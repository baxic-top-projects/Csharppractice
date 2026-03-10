using System;

namespace Program;

public class Balcony : Room
{
    public override string Exist()
    {
        return "Балкон не существует и не выполняет свою функцию, он бездельник.";
    }
    
    public static int CalculateArea(int length, int width)
    {
        if (length < 0 || width < 0)
            return -1;
        
        if (length == 0 || width == 0)
            return 0;
        
        if (length > int.MaxValue / width)
            return -2;
        
        return length * width;
    }
    
    public static string GetBalconyType(int code)
    {
        string result = "";
        int tempCode = Math.Abs(code);

        while (tempCode > 0)
        {
            int digit = tempCode % 10;
            tempCode /= 10;

            switch (digit)
            {
                case 1:
                    result = "Открытый" + result;
                    break;
                case 2:
                    result = "Застекленный" + result;
                    break;
                case 3:
                    result = "Французский" + result;
                    break;
                case 4:
                    result = "С панорамным остеклением" + result;
                    break;
                case 5:
                    result = "С козырьком" + result;
                    break;
                default:
                    result = "Неизвестный тип" + result;
                    break;
            }

            if (tempCode > 0)
                result = " + " + result;
        }

        return string.IsNullOrEmpty(result) ? "Не указан" : result;
    }
    
    public static string GetMaterialType(int code)
    {
        string result = "";
        int tempCode = Math.Abs(code);

        while (tempCode > 0)
        {
            int digit = tempCode % 10;
            tempCode /= 10;

            switch (digit)
            {
                case 1:
                    result = "Бетон" + result;
                    break;
                case 2:
                    result = "Металл" + result;
                    break;
                case 3:
                    result = "Дерево" + result;
                    break;
                case 4:
                    result = "Кирпич" + result;
                    break;
                case 5:
                    result = "Стекло" + result;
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