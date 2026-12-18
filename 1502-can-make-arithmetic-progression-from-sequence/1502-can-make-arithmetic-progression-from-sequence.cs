
public class Solution
{
    public bool CanMakeArithmeticProgression(int[] arr)
    {
        Array.Sort(arr);

        int difference = arr[1] - arr[0];

        for (int i = 1; i < arr.Length - 1; i++)
        {
            if (arr[i + 1] - arr[i] != difference)
            {
                return false;
            }
        }

        return true;
    }
}
