public class Solution {
    public int MaximumSaleItems(int[][] items, int budget) {
        int n = items.Length;
        long[] cnt = new long[n + 1];
        long[] S = new long[n + 1];
        foreach (var it in items) cnt[it[0]]++;

        for (int f = 1; f <= n; f++) {
            if (cnt[f] == 0) continue;
            long s = 0;
            for (int m = f; m <= n; m += f) s += cnt[m];
            S[f] = s;
        }

        long pm = long.MaxValue;
        var g = new List<(long price, long d)>();
        foreach (var it in items) {
            pm = Math.Min(pm, it[1]);
            long d = S[it[0]] - 1;
            if (d > 0) g.Add((it[1], d));
        }
        g.Sort();

        long B = budget;
        long ans = B / pm;
        long cost = 0, t = 0;

        foreach (var (p, d) in g) {
            if (p >= 2 * pm) break;
            long x = Math.Min(d, (B - cost) / p);
            cost += x * p;
            t += x;
            ans = Math.Max(ans, 2 * t + (B - cost) / pm);
            if (x < d) break;
        }
        return (int)ans;
    }
}