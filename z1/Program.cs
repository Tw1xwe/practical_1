using z1.Algorithms;
using z1.Utils;
using z1.Benchmark;

var argsMap = ParseArgs(args);
int size = argsMap.TryGetValue("size", out var s) && int.TryParse(s, out var sv) ? sv : 1000000;
int threads = argsMap.TryGetValue("threads", out var t) && int.TryParse(t, out var tv) ? Math.Max(1, tv) : Math.Max(1, Environment.ProcessorCount);
int repeat = argsMap.TryGetValue("repeat", out var r) && int.TryParse(r, out var rv) ? Math.Max(1, rv) : 3;
bool verify = argsMap.TryGetValue("verify", out var v) && bool.TryParse(v, out var vv) ? vv : true;

Console.WriteLine($"Size={size}");
Console.WriteLine($"Threads={threads}");
Console.WriteLine($"Repeat={repeat}");
Console.WriteLine($"Verify={verify}");

var original = ArrayUtils.CreateRandom(size, seed: 42);

var singleAlgo = new SingleThreadReversal();
long singleMs = Benchmarker.AverageMs(repeat, () =>
{
    var clone = (int[])original.Clone();
    singleAlgo.Reverse(clone);
});
Console.WriteLine($"Single-thread time: {singleMs} ms");

var multiAlgo = new MultiThreadReversal(threads);
long multiMs = Benchmarker.AverageMs(repeat, () =>
{
    var clone = (int[])original.Clone();
    multiAlgo.Reverse(clone);
});
Console.WriteLine($"Multi-thread ({threads}) time: {multiMs} ms");

if (verify)
{
    var a = (int[])original.Clone();
    var b = (int[])original.Clone();
    singleAlgo.Reverse(a);
    multiAlgo.Reverse(b);
    Console.WriteLine($"Outputs equal: {ArrayUtils.SequenceEqual(a, b)}");
}

double speedup = multiMs > 0 ? (double)singleMs / multiMs : double.NaN;
Console.WriteLine($"Speedup: {speedup:0.###}x");

static Dictionary<string, string> ParseArgs(string[] args)
{
    var dict = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
    for (int i = 0; i < args.Length; i++)
    {
        var a = args[i];
        if (a.StartsWith("--"))
        {
            var key = a[2..];
            string val = "true";
            if (i + 1 < args.Length && !args[i + 1].StartsWith("--"))
            {
                val = args[++i];
            }
            dict[key] = val;
        }
    }
    return dict;
}
