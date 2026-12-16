
public class Solution
{
    private const long LIMIT = 2000000001;

    public int NthUglyNumber(int n, int a, int b, int c)
    {
        long low = 1;
        long high = 2000000000;

        long ab = LCM(a, b);
        long ac = LCM(a, c);
        long bc = LCM(b, c);
        long abc = LCM(ab, c);

        while (low < high)
        {
            long mid = low + (high - low) / 2;

            long count = mid / a + mid / b + mid / c
                       - mid / ab - mid / ac - mid / bc
                       + mid / abc;

            if (count >= n)
                high = mid;
            else
                low = mid + 1;
        }

        return (int)low;
    }

    private long GCD(long a, long b)
    {
        while (b != 0)
        {
            long temp = b;
            b = a % b;
            a = temp;
        }

        return a;
    }

    private long LCM(long a, long b)
    {
        if (a >= LIMIT || b >= LIMIT)
            return LIMIT;

        long result = (a / GCD(a, b)) * b;

        return result >= LIMIT ? LIMIT : result;
    }
}
