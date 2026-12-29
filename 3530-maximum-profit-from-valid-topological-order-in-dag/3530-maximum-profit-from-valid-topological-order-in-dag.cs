public class Solution {
    public int MaxProfit(int n, int[][] edges, int[] score) {
        int total =1 << n;
        int [] indegree = new int[n];

        foreach(int[] edge in edges)
        {
            indegree[edge[1]] |= (1<< edge[0]);
        }
        
        long[] dp = new long [total];
        Array.Fill(dp, long.MinValue);
        dp[0] = 0;

        for(int mask =0; mask < total; mask++)
        {
            if(dp[mask] == long.MinValue)
            continue;
int position = System.Numerics.BitOperations.PopCount((uint)mask) + 1;
            for(int i = 0; i<n; i++)
            {
                if ((mask & (1 << i)) != 0)
    continue;

                if((indegree[i] & mask) != indegree[i])
                continue;

                int newMask = mask | (1 << i);
                
                long profit =  dp[mask] + (long) score[i] * position;

                dp[newMask] =  Math.Max(dp[newMask], profit);
            }
        }
        return (int)dp[total - 1];
    }
}