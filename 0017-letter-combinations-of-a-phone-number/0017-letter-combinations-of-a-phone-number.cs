
public class Solution
{
    public IList<string> LetterCombinations(string digits)
    {
        List<string> result = new List<string>();

        if (string.IsNullOrEmpty(digits))
            return result;

        string[] phone = {
            "", "", "abc", "def", "ghi",
            "jkl", "mno", "pqrs", "tuv", "wxyz"
        };

        void Backtrack(int index, string current)
        {
            if (index == digits.Length)
            {
                result.Add(current);
                return;
            }

            string letters = phone[digits[index] - '0'];

            foreach (char letter in letters)
            {
                Backtrack(index + 1, current + letter);
            }
        }

        Backtrack(0, "");

        return result;
    }
}
