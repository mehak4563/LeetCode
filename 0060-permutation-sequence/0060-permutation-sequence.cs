
public class Solution
{
    public string GetPermutation(int n, int k)
    {
        List<int> numbers = new List<int>();
        int[] factorial = new int[n + 1];

        factorial[0] = 1;

        for (int i = 1; i <= n; i++)
        {
            factorial[i] = factorial[i - 1] * i;
            numbers.Add(i);
        }

        k--; 

        string result = "";

        for (int i = n; i >= 1; i--)
        {
            int index = k / factorial[i - 1];

            result += numbers[index];

            numbers.RemoveAt(index);

            k %= factorial[i - 1];
        }

        return result;
    }
}
