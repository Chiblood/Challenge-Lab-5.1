/* Challenge Lab 5.1
Given a non-empty array of integers nums, every element appears twice except for one. Find that single one.

Example 1:
Input: nums = [2,2,1]
Output: 1

Example 2:
Input: nums = [4,1,2,1,2]
Output: 4

Example 3:
Input: nums = [1]
Output: 1
*/
public class Program
{
    public static void Main(string[] args)
    {
        int[] nums1 = { 2, 2, 1 };
        Console.WriteLine($"Input: nums = [{string.Join(",", nums1)}]");
        Console.WriteLine($"Output: {SingleNumber(nums1)}");

        int[] nums2 = { 4, 1, 2, 1, 2 };
        Console.WriteLine($"Input: nums = [{string.Join(",", nums2)}]");
        Console.WriteLine($"Output: {SingleNumber(nums2)}");

        int[] nums3 = { 1 };
        Console.WriteLine($"Input: nums = [{string.Join(",", nums3)}]");
        Console.WriteLine($"Output: {SingleNumber(nums3)}");
    }

    public static int SingleNumber(int[] nums)
    {
        int result = 0;
        foreach (int num in nums)
        {
            Console.WriteLine($"Checking number: {num}");
            result = result ^ num; // XOR operation, returns 1 if the bits are different, otherwise returns 0
            Console.WriteLine($"Intermediate result: {result}");
        }
        return result;

        // Time Complexity: O(n) - We traverse the array once.
        // Space Complexity: O(1) - We use a constant amount of space.

        // dictionary approach
        // Dictionary<int, int> counts = new Dictionary<int, int>();
        // foreach (int num in nums)
        // {
        //     if (counts.ContainsKey(num))
        //     {
        //         counts[num]++;
        //     }
        //     else
        //     {
        //         counts[num] = 1;
        //     }
        // }
        // foreach (var kvp in counts)
        // {
        //     if (kvp.Value == 1)
        //     {
        //         return kvp.Key;
        //     }
        // }
        // return -1; // Should never reach here if input is valid
    }
}