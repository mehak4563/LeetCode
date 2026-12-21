
public class Solution {
    private Dictionary<string, bool> memo = new Dictionary<string, bool>();

    public bool PossiblyEquals(string s1, string s2) {
        memo.Clear();
        return Solve(s1, s2, 0, 0, 0);
    }

    private bool Solve(string s1, string s2, int i, int j, int diff) {
        string key = i + "," + j + "," + diff;

        if (memo.ContainsKey(key))
            return memo[key];

        if (i == s1.Length && j == s2.Length) {
            return diff == 0;
        }

        if (i < s1.Length && char.IsDigit(s1[i])) {
            int num = 0;

            for (int k = i; k < s1.Length && k < i + 3 && char.IsDigit(s1[k]); k++) {
                num = num * 10 + (s1[k] - '0');

                if (Solve(s1, s2, k + 1, j, diff + num))
                    return memo[key] = true;
            }
        }

        if (j < s2.Length && char.IsDigit(s2[j])) {
            int num = 0;

            for (int k = j; k < s2.Length && k < j + 3 && char.IsDigit(s2[k]); k++) {
                num = num * 10 + (s2[k] - '0');

                if (Solve(s1, s2, i, k + 1, diff - num))
                    return memo[key] = true;
            }
        }

        if (diff > 0) {
            if (j < s2.Length && char.IsLetter(s2[j])) {
                if (Solve(s1, s2, i, j + 1, diff - 1))
                    return memo[key] = true;
            }
        }
        else if (diff < 0) {
            if (i < s1.Length && char.IsLetter(s1[i])) {
                if (Solve(s1, s2, i + 1, j, diff + 1))
                    return memo[key] = true;
            }
        }
        else {
            if (i < s1.Length && j < s2.Length &&
                char.IsLetter(s1[i]) && char.IsLetter(s2[j])) {

                if (s1[i] == s2[j]) {
                    if (Solve(s1, s2, i + 1, j + 1, 0))
                        return memo[key] = true;
                }
            }
        }

        return memo[key] = false;
    }
}
