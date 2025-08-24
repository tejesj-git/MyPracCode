internal class Program
{
    private static void Main(string[] args)
    {
        int[] nums = { 2, 7, 11, 15 };
        int target = 9;
        int[] result = new Program().TwoSum(nums, target);
        Console.WriteLine($"Indices: [{result[0]}, {result[1]}]");
    }
    public int[] TwoSum(int[] nums, int target) {
        Dictionary<int, int> numIndices = new Dictionary<int, int>();
        for (int i = 0; i < nums.Length; i++)
        {
            int complement = target - nums[i];
            if (numIndices.ContainsKey(complement))
            {
                return new int[] { numIndices[complement], i };
            }
            numIndices[nums[i]] = i;
        }
        return Array.Empty<int>();
    }
}