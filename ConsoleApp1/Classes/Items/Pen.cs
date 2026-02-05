namespace Program;

public class Pen : Item
{
    public Pen(string material, int width, int weight)
    {
        base.material = material;
        base.width = width;
        base.weight = weight;
    }

    public override string Take()
    {
        return "a";
    }
    
    public int ThreeSumClosest(int[] nums, int target)
    {
            
        // 1. Сортируем массив, чтобы использовать метод двух указателей
        Array.Sort(nums);

        // Инициализируем ближайшую сумму суммой первых трех элементов.
        // Гарантируется, что длина массива >= 3.
        int closestSum = nums[0] + nums[1] + nums[2];

        // 2. Проходим по массиву, фиксируя первое число (i)
        for (int i = 0; i < nums.Length - 2; i++)
        {

            // Инициализируем два указателя
            int left = i + 1;
            int right = nums.Length - 1;

            while (left < right)
            {
                int currentSum = nums[i] + nums[left] + nums[right];

                // Если нашли точное совпадение, возвращаем сразу
                if (currentSum == target)
                {
                    return currentSum;
                }

                // Проверяем, ближе ли текущая сумма к цели, чем предыдущая лучшая
                if (Math.Abs(target - currentSum) < Math.Abs(target - closestSum))
                {
                    closestSum = currentSum;
                }

                // Логика движения указателей:
                // Если сумма меньше цели, нужно взять числа побольше -> сдвигаем левый указатель
                if (currentSum < target)
                {
                    left++;
                }
                // Если сумма больше цели, нужно взять числа поменьше -> сдвигаем правый указатель
                else
                {
                    right--;
                }
            }
        }
        return closestSum;
    }
    
    public IList<int> GrayCode(int n) {
        int size = 1 << n;           // 2^n
        var result = new List<int>(size);
        
        for (int i = 0; i < size; i++) {
            result.Add(i ^ (i >> 1)); // Gray code formula
        }
        
        return result;
    }
}