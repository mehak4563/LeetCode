
public class Solution {
    public int MaxLength(IList<string> arr) {
        return Backtrack(arr, 0, new HashSet<char>());
    }

    private int Backtrack(
        IList<string> arr,
        int index,
        HashSet<char> used
    ) {
        if (index == arr.Count) {
            return used.Count;
        }

        int maxLength = Backtrack(arr, index + 1, used);

        HashSet<char> current = new HashSet<char>();
        bool valid = true;

        foreach (char c in arr[index]) {
            if (used.Contains(c) || !current.Add(c)) {
                valid = false;
                break;
            }
        }

        if (valid) {
            foreach (char c in current) {
                used.Add(c);
            }

            maxLength = Math.Max(
                maxLength,
                Backtrack(arr, index + 1, used)
            );

            foreach (char c in current) {
                used.Remove(c);
            }
        }

        return maxLength;
    }
}
