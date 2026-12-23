
public class Solution {
    public IList<int> GrayCode(int n) {
        List<int> result = new List<int>();

        int total = 1 << n;

        for (int i = 0; i < total; i++) {
            int gray = i ^ (i >> 1);
            result.Add(gray);
        }

        return result;
    }
}
