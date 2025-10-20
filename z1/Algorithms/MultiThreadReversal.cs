using System.Threading;

namespace z1.Algorithms;

public sealed class MultiThreadReversal : IReversalAlgorithm
{
    private readonly int _requestedThreads;

    public MultiThreadReversal(int threads)
    {
        _requestedThreads = Math.Max(1, threads);
    }

    public string Name => $"MultiThread({_requestedThreads})";

    public void Reverse(int[] data)
    {
        int n = data.Length;
        int pairs = n / 2;
        if (pairs <= 0)
        {
            return;
        }

        int threadCount = Math.Min(_requestedThreads, pairs);
        int chunk = pairs / threadCount;
        int remainder = pairs % threadCount;

        var threads = new Thread[threadCount];
        int start = 0;
        for (int t = 0; t < threadCount; t++)
        {
            int len = chunk + (t < remainder ? 1 : 0);
            int s = start;
            int e = s + len;
            threads[t] = new Thread(() => ProcessRange(data, n, s, e));
            threads[t].Start();
            start = e;
        }

        for (int t = 0; t < threadCount; t++)
        {
            threads[t].Join();
        }
    }

    private static void ProcessRange(int[] data, int n, int start, int end)
    {
        for (int i = start; i < end; i++)
        {
            int j = n - 1 - i;
            int tmp = data[i];
            data[i] = data[j];
            data[j] = tmp;
        }
    }
}
