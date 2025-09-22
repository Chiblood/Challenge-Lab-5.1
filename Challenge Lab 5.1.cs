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
            result ^= num; // XOR operation
        }
        return result;
    }
}