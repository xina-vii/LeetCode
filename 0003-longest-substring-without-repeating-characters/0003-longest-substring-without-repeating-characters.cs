public class Solution {
    public int LengthOfLongestSubstring(string s) {
        int[] last = new int[65536];
        int left = 0, best = 0;

        for (int i = 0; i < s.Length; i++) {
            char c = s[i];
            if (last[c] > left) left = last[c];
            last[c] = i + 1;
            best = Math.Max(best, i - left + 1);
        }
        return best;
    }
}