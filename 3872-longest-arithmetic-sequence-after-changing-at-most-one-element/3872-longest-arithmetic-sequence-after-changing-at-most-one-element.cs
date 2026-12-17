
public class Solution
{
    public int LongestArithmetic(int[] nums)
    {
        int n = nums.Length;

        int[] left = new int[n];
        int[] right = new int[n];

        left[0] = 1;

        // Longest arithmetic subarray ending at i
        for (int i = 1; i < n; i++)
        {
            if (i >= 2 &&
                nums[i] - nums[i - 1] ==
                nums[i - 1] - nums[i - 2])
            {
                left[i] = left[i - 1] + 1;
            }
            else
            {
                left[i] = 2;
            }
        }

        right[n - 1] = 1;

        // Longest arithmetic subarray starting at i
        for (int i = n - 2; i >= 0; i--)
        {
            if (i + 2 < n &&
                nums[i + 1] - nums[i] ==
                nums[i + 2] - nums[i + 1])
            {
                right[i] = right[i + 1] + 1;
            }
            else
            {
                right[i] = 2;
            }
        }

        int ans = 2;

        // Check existing arithmetic subarrays
        for (int i = 0; i < n; i++)
        {
            ans = Math.Max(ans, left[i]);
            ans = Math.Max(ans, right[i]);
        }

        // Try replacing every element
        for (int i = 0; i < n; i++)
        {
            // Replace first or last element
            if (i > 0)
                ans = Math.Max(ans, left[i - 1] + 1);

            if (i < n - 1)
                ans = Math.Max(ans, right[i + 1] + 1);

            // Replace a middle element
            if (i > 0 && i < n - 1)
            {
                int gap = nums[i + 1] - nums[i - 1];

                // Required difference must be an integer
                if (gap % 2 != 0)
                    continue;

                int d = gap / 2;

                int l = left[i - 1];
                int r = right[i + 1];

                // If left side has a different difference,
                // keep only its nearest element
                if (l >= 2 &&
                    nums[i - 1] - nums[i - 2] != d)
                {
                    l = 1;
                }

                // If right side has a different difference,
                // keep only its nearest element
                if (r >= 2 &&
                    nums[i + 2] - nums[i + 1] != d)
                {
                    r = 1;
                }

                ans = Math.Max(ans, l + 1 + r);
            }
        }

        return Math.Min(ans, n);
    }
}
