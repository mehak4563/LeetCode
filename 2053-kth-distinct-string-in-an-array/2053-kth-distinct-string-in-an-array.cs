
public class Solution
{
    public string KthDistinct(string[] arr, int k)
    {
        Dictionary<string, int> freq = new Dictionary<string, int>();

        foreach (string str in arr)
        {
            if (freq.ContainsKey(str))
                freq[str]++;
            else
                freq[str] = 1;
        }

        foreach (string str in arr)
        {
            if (freq[str] == 1)
            {
                k--;

                if (k == 0)
                    return str;
            }
        }

        return "";
    }
}
