
public class Solution {
    public long AppealSum(string s) {
        int n = s.Length;

        int[] lastSeen = new int[26];
        Array.Fill(lastSeen, -1);

        long result = 0;
        long currentAppeal = 0;

        for (int i = 0; i < n; i++) {
            int index = s[i] - 'a';

            currentAppeal += i - lastSeen[index];

            result += currentAppeal;

            lastSeen[index] = i;
        }

        return result;
    }
}
