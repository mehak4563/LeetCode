
public class Solution {
    public int MinLights(int[] lights) {
        int n = lights.Length;
        int[] diff = new int[n + 1];

        for (int i = 0; i < n; i++) {
            if (lights[i] > 0) {
                int left = Math.Max(0, i - lights[i]);
                int right = Math.Min(n - 1, i + lights[i]);

                diff[left]++;
                diff[right + 1]--;
            }
        }

        int active = 0;
        int count = 0;

        for (int i = 0; i < n; i++) {
            active += diff[i];

            if (active > 0) {
                continue;
            }

            int bulb = Math.Min(n - 1, i + 1);

            int left = Math.Max(0, bulb - 1);
            int right = Math.Min(n - 1, bulb + 1);

            count++;

            if (left <= i) {
                active++;
            }

            diff[right + 1]--;
        }

        return count;
    }
}
