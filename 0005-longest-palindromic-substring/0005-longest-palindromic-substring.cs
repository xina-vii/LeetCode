public class Solution {
    public string LongestPalindrome(string s) {
        int start = 0, maxLen = 1;

        for (int i = 0; i < s.Length; i++) {
            Expand(s, i, i, ref start, ref maxLen);
            Expand(s, i, i + 1, ref start, ref maxLen);
        }
        return s.Substring(start, maxLen);
    }

    private void Expand(string s, int l, int r, ref int start, ref int maxLen) {
        while (l >= 0 && r < s.Length && s[l] == s[r]) {
            l--;
            r++;
        }
        int len = r - l - 1;
        if (len > maxLen) {
            maxLen = len;
            start = l + 1;
        }
    }
}