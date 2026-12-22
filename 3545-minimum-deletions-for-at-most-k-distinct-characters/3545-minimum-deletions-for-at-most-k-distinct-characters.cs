
public class Solution {
    public int MinDeletion(string s, int k) {
        int[] freq = new int[26];

        foreach (char c in s) {
            freq[c - 'a']++;
        }

        List<int> frequencies = new List<int>();

        foreach (int count in freq) {
            if (count > 0) {
                frequencies.Add(count);
            }
        }

        if (frequencies.Count <= k) {
            return 0;
        }

        frequencies.Sort();

        int deletions = 0;
        int removeCount = frequencies.Count - k;

        for (int i = 0; i < removeCount; i++) {
            deletions += frequencies[i];
        }

        return deletions;
    }
}
