using System.Diagnostics;

namespace z1.Benchmark;

public static class Benchmarker
{
    public static long AverageMs(int repeat, Action action)
    {
        long total = 0;
        for (int i = 0; i < repeat; i++)
        {
            var sw = Stopwatch.StartNew();
            action();
            sw.Stop();
            total += sw.ElapsedMilliseconds;
        }
        return total / Math.Max(1, repeat);
    }
}
