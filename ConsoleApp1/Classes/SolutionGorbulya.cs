namespace Program;

public class SolutionGorbulya

{
    public int Search(int[] nums, int target)
    { int left = 0; 
        int right = nums.Length - 1;
            while (left <= right)
            {
                int mid = left + (right - left) / 2;

                // Если нашли искомый элемент
                if (nums[mid] == target)
                    return mid;

                // Определяем, какая половина отсортирована
                if (nums[left] <= nums[mid])
                {
                    // Левая половина отсортирована
                    if (nums[left] <= target && target < nums[mid])
                        right = mid - 1; // Ищем в левой половине
                    else
                        left = mid + 1; // Ищем в правой половине
                }
                else
                {
                    // Правая половина отсортирована
                    if (nums[mid] < target && target <= nums[right])
                        left = mid + 1; // Ищем в правой половине
                    else
                        right = mid - 1; // Ищем в левой половине
                }
            }

            // Элемент не найден
            return -1;
        }
}