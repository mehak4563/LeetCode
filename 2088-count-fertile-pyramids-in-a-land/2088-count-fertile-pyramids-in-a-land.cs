public class Solution {
    public int CountPyramids(int[][] grid) {
        int m = grid.Length;
        int n = grid[0].Length;
        int count = 0;

        int[,] down = new int[m, n];
        int[,] up = new int[m, n];

        for (int i = 0; i < m; i++) {
            for (int j = 0; j < n; j++) {
                down[i, j] = grid[i][j];
                up[i, j] = grid[i][j];
            }
        }

        for (int i = m - 2; i >= 0; i--) {
            for (int j = 1; j < n - 1; j++) {
                if (grid[i][j] == 1) {
                    down[i, j] = 1 + Math.Min(
                        down[i + 1, j],
                        Math.Min(down[i + 1, j - 1],
                                 down[i + 1, j + 1])
                    );

                    count += down[i, j] - 1;
                }
            }
        }

        for (int i = 1; i < m; i++) {
            for (int j = 1; j < n - 1; j++) {
                if (grid[i][j] == 1) {
                    up[i, j] = 1 + Math.Min(
                        up[i - 1, j],
                        Math.Min(up[i - 1, j - 1],
                                 up[i - 1, j + 1])
                    );

                    count += up[i, j] - 1;
                }
            }
        }

        return count;
    }
}