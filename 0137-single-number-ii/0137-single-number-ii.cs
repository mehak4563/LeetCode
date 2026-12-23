
public class Solution {
    public int SingleNumber(int[] nums) {
        int result = 0;

        for (int i = 0; i < 32; i++) {
            int count = 0;

            foreach (int num in nums) {
                if (((num >> i) & 1) == 1) {
                    count++;
                }
            }

            if (count % 3 != 0) {
                result |= (1 << i);
            }
        }

        return result;
    }
}
