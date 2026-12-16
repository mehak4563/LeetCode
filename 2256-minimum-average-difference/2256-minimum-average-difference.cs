
public class Solution
{
    public int MinimumAverageDifference(int[] nums)
    {
        long totalSum = 0;

        foreach (int num in nums)
        {
            totalSum += num;
        }

        long leftSum = 0;
        long minDifference = long.MaxValue;
        int result = 0;

        for (int i = 0; i < nums.Length; i++)
        {
            leftSum += nums[i];

            long leftAverage = leftSum / (i + 1);

            long rightSum = totalSum - leftSum;

            long rightAverage = 0;

            if (i < nums.Length - 1)
            {
                rightAverage = rightSum / (nums.Length - i - 1);
            }

            long difference = Math.Abs(leftAverage - rightAverage);

            if (difference < minDifference)
            {
                minDifference = difference;
                result = i;
            }
        }

        return result;
    }
}
