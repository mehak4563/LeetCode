
public class Solution
{
    public int MyAtoi(string s)
    {
        int i = 0;
        int n = s.Length;

        while (i < n && s[i] == ' ')
        {
            i++;
        }

        int sign = 1;

        if (i < n && s[i] == '-')
        {
            sign = -1;
            i++;
        }
        else if (i < n && s[i] == '+')
        {
            i++;
        }

        int result = 0;

        while (i < n && s[i] >= '0' && s[i] <= '9')
        {
            int digit = s[i] - '0';

            if (result > int.MaxValue / 10 ||
                (result == int.MaxValue / 10 && digit > 7))
            {
                return sign == 1 ? int.MaxValue : int.MinValue;
            }

            result = result * 10 + digit;

            i++;
        }

        return result * sign;
    }
}
