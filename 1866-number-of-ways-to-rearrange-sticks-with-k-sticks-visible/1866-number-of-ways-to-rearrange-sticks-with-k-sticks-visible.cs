
public class Solution
{
    public int RearrangeSticks(int n, int k)
    {
        const long MOD = 1000000007;

        long[,] dp = new long[n + 1, k + 1];

        dp[0, 0] = 1;

        for (int i = 1; i <= n; i++)
        {
            for (int j = 1; j <= Math.Min(i, k); j++)
            {
                
                long visible = dp[i - 1, j - 1];

                
                long hidden = (i - 1) * dp[i - 1, j];

                dp[i, j] = (visible + hidden) % MOD;
            }
        }

        return (int)dp[n, k];
    }
}
