
public class Solution {
    public IList<int> FindSubstring(string s, string[] words) {
        List<int> result = new List<int>();

        if (words.Length == 0 || s.Length == 0)
            return result;

        int wordLength = words[0].Length;
        int wordCount = words.Length;
        int totalLength = wordLength * wordCount;

        if (s.Length < totalLength)
            return result;

        Dictionary<string, int> wordMap = new Dictionary<string, int>();

        foreach (string word in words) {
            if (!wordMap.ContainsKey(word))
                wordMap[word] = 0;

            wordMap[word]++;
        }

        for (int offset = 0; offset < wordLength; offset++) {
            int left = offset;
            int count = 0;

            Dictionary<string, int> seen = new Dictionary<string, int>();

            for (int right = offset; right + wordLength <= s.Length; right += wordLength) {
                string word = s.Substring(right, wordLength);

                if (!wordMap.ContainsKey(word)) {
                    seen.Clear();
                    count = 0;
                    left = right + wordLength;
                    continue;
                }

                if (!seen.ContainsKey(word))
                    seen[word] = 0;

                seen[word]++;
                count++;

                while (seen[word] > wordMap[word]) {
                    string leftWord = s.Substring(left, wordLength);

                    seen[leftWord]--;
                    count--;
                    left += wordLength;
                }

                if (count == wordCount) {
                    result.Add(left);

                    string leftWord = s.Substring(left, wordLength);
                    seen[leftWord]--;
                    count--;
                    left += wordLength;
                }
            }
        }

        return result;
    }
}
