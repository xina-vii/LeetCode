public class Solution {
    public string Convert(string s, int numRows) {
        if (numRows == 1 || numRows >= s.Length) return s;

        var rows = new StringBuilder[numRows];
        for (int i = 0; i < numRows; i++) rows[i] = new StringBuilder();

        int row = 0, dir = 1;
        foreach (char c in s) {
            rows[row].Append(c);
            if (row == 0) dir = 1;
            else if (row == numRows - 1) dir = -1;
            row += dir;
        }

        var res = new StringBuilder();
        foreach (var sb in rows) res.Append(sb);
        return res.ToString();
    }
}