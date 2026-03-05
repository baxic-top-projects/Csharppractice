namespace Program;

public class BananaGun : Item
{
    public BananaGun(string material, int width, int weight)
    {
        base.material = material;
        base.width = width;
        base.weight = weight;
    }

    public override string Take()
    {
        return "banana gun takenX﹏X";
    }
    
    public void BubbleSort(int[] nums)
    {
        if (nums == null || nums.Length <= 1) return;

        int n = nums.Length;
        bool swapped;

        for (int i = 0; i < n - 1; i++)
        {
            swapped = false;
            
            for (int j = 0; j < n - i - 1; j++)
            {
                if (nums[j] > nums[j + 1])
                {
                    Swap(nums, j, j + 1);
                    swapped = true;
                }
            }
            
            if (!swapped) break;
        }
    }

    private void Swap(int[] nums, int i, int j)
    {
        int temp = nums[i];
        nums[i] = nums[j];
        nums[j] = temp;
    }

    public int BinarySearch(int[] nums, int target)
    {
        if (nums == null || nums.Length == 0) return -1;

        int left = 0;
        int right = nums.Length - 1;

        while (left <= right)
        {
            int mid = left + (right - left) / 2;
            
            if (nums[mid] == target)
            {
                return mid;
            }
            else if (nums[mid] < target)
            {
                left = mid + 1;
            }
            else
            {
                right = mid - 1;
            }
        }

        return -1;
    }
}