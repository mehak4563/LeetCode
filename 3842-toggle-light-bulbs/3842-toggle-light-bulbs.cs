
public class Solution {
    public int[] ToggleLightBulbs(IList<int> bulbs) {
        int[] state = new int[101];

        foreach (int bulb in bulbs) {
            state[bulb] ^= 1;
        }

        List<int> result = new List<int>();

        for (int i = 1; i <= 100; i++) {
            if (state[i] == 1) {
                result.Add(i);
            }
        }

        return result.ToArray();
    }
}
