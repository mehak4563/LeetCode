public class Solution
{
    public int SecondHighest(string s)
    {
        int largest = -1;
        int secondLargest = -1;

        foreach (char c in s)
        {
            if (char.IsDigit(c))
            {
                int digit = c - '0';

                if (digit > largest)
                {
                    secondLargest = largest;
                    largest = digit;
                }
                else if (digit < largest && digit > secondLargest)
                {
                    secondLargest = digit;
                }
            }
        }

        return secondLargest;
    }
}