public class Solution {
    public int LongestGoodSubsequence(int[] nums) {
        int n = nums.Length;

        int max = nums.Max();
        int min = nums.Min();
        int maxDiff = max - min;

        bool[] isPrime = new bool[maxDiff +1];
        for (int i =2; i<=maxDiff; i++)
        isPrime[i] = true;
        for (int i =2; i * i<=maxDiff; i++)
        {
            if (isPrime[i])
            {
                for (int j = i * i; j<= maxDiff; j +=i)
                isPrime[j] = false;
                
            }
        }
        int[] dp = new int[n];
        int ans =1;
        for(int i = 0; i < n; i++)
        {
            dp[i] = 1; 
            for (int j =0; j<i; j++)
            {
                int diff = Math.Abs(nums[i] - nums[j]);
                if(diff >= 2 && isPrime[diff])
              {
                  dp[i]= Math.Max(dp[i], dp[j] + 1);
              }  
            }
            ans = Math.Max(ans, dp[i]);
        }

        return ans;
    }
}