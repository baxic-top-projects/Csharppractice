namespace Program;
public class SolutionOgorodnov2 
{
    public double MyPow(double x, int n) 
    {
        // Базовый случай: любое число в степени 0 равно 1
        if (n == 0) return 1.0;
        
        // Обрабатываем случай, когда n может быть минимальным int,
        // так как -n может вызвать переполнение
        long power = n;
        
        // Если степень отрицательная, вычисляем обратную величину
        if (power < 0) 
        {
            x = 1 / x;
            power = -power;
        }
        
        double result = 1.0;
        double currentProduct = x;
        
        // Используем метод бинарного возведения в степень
        while (power > 0)
        {
            // Если текущий бит степени равен 1, умножаем результат
            if ((power & 1) == 1) 
            {
                result *= currentProduct;
            }
            
            // Возводим currentProduct в квадрат
            currentProduct *= currentProduct;
            
            // Сдвигаем биты степени вправо
            power >>= 1;
        }
        
        return result;
    }
}