using System;

namespace Program;

public class WindowSill : Room
{
    public override string Exist()
    {
        return "Подоконник существует и служит основой для окна(он врет)";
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
                    result = "Пластик" + result;
                    break;
                case 2:
                    result = "Дерево" + result;
                    break;
                case 3:
                    result = "МДФ" + result;
                    break;
                case 4:
                    result = "Камень" + result;
                    break;
                case 5:
                    result = "Бетон" + result;
                    break;
                case 6:
                    result = "Металл" + result;
                    break;
                default:
                    result = "Неизвестный материал(метанфетомин)" + result;
                    break;
            }

            if (tempCode > 0)
                result = " + " + result;
        }

        return string.IsNullOrEmpty(result) ? "Не указан" : result;
    }
}