
public class Solution
{
    public bool CheckInclusion(string s1, string s2)
    {
        if (s1.Length > s2.Length)
            return false;

        int[] count1 = new int[26];
        int[] count2 = new int[26];

        for (int i = 0; i < s1.Length; i++)
        {
            count1[s1[i] - 'a']++;
            count2[s2[i] - 'a']++;
        }

        for (int i = 0; i <= s2.Length - s1.Length; i++)
        {
            if (i > 0)
            {
                count2[s2[i - 1] - 'a']--;
                count2[s2[i + s1.Length - 1] - 'a']++;
            }

            if (AreEqual(count1, count2))
                return true;
        }

        return false;
    }

    private bool AreEqual(int[] a, int[] b)
    {
        for (int i = 0; i < 26; i++)
        {
            if (a[i] != b[i])
                return false;
        }

        return true;
    }
}
