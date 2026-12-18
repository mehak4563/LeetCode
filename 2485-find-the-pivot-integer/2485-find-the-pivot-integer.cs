public class Solution {
    public int PivotInteger(int n) {
        int totalSum = n*(n+1)/2;

        int pivot = (int)Math.Sqrt(totalSum);

        if(pivot * pivot == totalSum)
        {
            return pivot;

        }
        return -1;
    }
}