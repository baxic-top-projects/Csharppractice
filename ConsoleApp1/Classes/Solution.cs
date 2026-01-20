namespace Program;

public class Solution
{
    public int[] TwoSum(int[] nums, int target)
    {
        // Словарь для хранения числа и его индекса
        Dictionary<int, int> numIndexMap = new Dictionary<int, int>();

        for (int i = 0; i < nums.Length; i++)
        {
            int complement = target - nums[i];

            // Проверяем, есть ли complement в словаре
            if (numIndexMap.ContainsKey(complement))
            {
                // Возвращаем индекс complement и текущий индекс i
                return new int[] { numIndexMap[complement], i };
            }

            // Если complement не найден, добавляем текущее число в словарь
            // Если число уже есть в словаре, это не проблема, но по условию
            // мы не можем использовать один элемент дважды, поэтому важно
            // проверять complement до добавления текущего элемента.
            if (!numIndexMap.ContainsKey(nums[i]))
            {
                numIndexMap.Add(nums[i], i);
            }
        }

        // По условию всегда есть решение, поэтому сюда не попадём
        
        return new int[0];
    }
}  
