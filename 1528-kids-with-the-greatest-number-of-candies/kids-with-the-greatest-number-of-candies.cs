public class Solution {
    public IList<bool> KidsWithCandies(int[] candies, int extraCandies) {
        int maxCandies = candies.Max();
        List<bool> result = new List<bool>(candies.Length);

        foreach (int c in candies) {
            if (c + extraCandies >= maxCandies) {
            result.Add(true);
        } else {
            result.Add(false);
        }
    }
    return result;
}
}