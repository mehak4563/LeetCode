
public class Solution
{
    public int[] ClosestPrimes(int left, int right)
    {
        bool[] isPrime = new bool[right + 1];

        for (int i = 2; i <= right; i++)
        {
            isPrime[i] = true;
        }

        for (int i = 2; i * i <= right; i++)
        {
            if (isPrime[i])
            {
                for (int j = i * i; j <= right; j += i)
                {
                    isPrime[j] = false;
                }
            }
        }

        int first = -1;
        int second = -1;
        int minDifference = int.MaxValue;

        int previousPrime = -1;

        for (int i = Math.Max(left, 2); i <= right; i++)
        {
            if (isPrime[i])
            {
                if (previousPrime != -1)
                {
                    int difference = i - previousPrime;

                    if (difference < minDifference)
                    {
                        minDifference = difference;
                        first = previousPrime;
                        second = i;
                    }

                    if (minDifference == 2)
                        break;
                }

                previousPrime = i;
            }
        }

        return new int[] { first, second };
    }
}
