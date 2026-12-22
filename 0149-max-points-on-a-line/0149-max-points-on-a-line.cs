
public class Solution {
    public int MaxPoints(int[][] points) {

        int n = points.Length;

        if (n <= 2) return n;

        int result = 0;

        for (int i = 0; i < n; i++) {

            Dictionary<(int, int), int> slopes =
                new Dictionary<(int, int), int>();

            int maxCount = 0;

            for (int j = i + 1; j < n; j++) {

                int dx = points[j][0] - points[i][0];
                int dy = points[j][1] - points[i][1];

                int gcd = GCD(Math.Abs(dx), Math.Abs(dy));

                dx /= gcd;
                dy /= gcd;

                if (dx == 0) {
                    dy = 1;
                }
                else if (dy == 0) {
                    dx = 1;
                }
                else if (dx < 0) {
                    dx = -dx;
                    dy = -dy;
                }

                var slope = (dy, dx);

                if (!slopes.ContainsKey(slope)) {
                    slopes[slope] = 0;
                }

                slopes[slope]++;

                maxCount = Math.Max(maxCount, slopes[slope]);
            }

            result = Math.Max(result, maxCount + 1);
        }

        return result;
    }

    private int GCD(int a, int b) {

        while (b != 0) {
            int temp = b;
            b = a % b;
            a = temp;
        }

        return a;
    }
}
