namespace z1.Algorithms;

public sealed class SingleThreadReversal : IReversalAlgorithm
{
    public string Name => "SingleThread";

    public void Reverse(int[] data)
    {
        int n = data.Length;
        int half = n / 2;
        for (int i = 0; i < half; i++)
        {
            int j = n - 1 - i;
            int tmp = data[i];
            data[i] = data[j];
            data[j] = tmp;
        }
    }
}
