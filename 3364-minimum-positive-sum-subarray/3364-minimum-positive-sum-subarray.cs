public class Solution
{
    public int MinimumSumSubarray(IList<int> nums, int l, int r)
    {
        int minSum = int.MaxValue;

        for (int i = 0; i < nums.Count; i++)
        {
            int sum = 0;

            for (int j = i; j < nums.Count && j - i + 1 <= r; j++)
            {
                sum += nums[j];

                int length = j - i + 1;

                if (length >= l && sum > 0)
                {
                    minSum = Math.Min(minSum, sum);
                }
            }
        }

        return minSum == int.MaxValue ? -1 : minSum;
    }
}