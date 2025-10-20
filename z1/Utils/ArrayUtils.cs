namespace z1.Utils;

public static class ArrayUtils
{
    public static int[] CreateRandom(int size, int seed)
    {
        var rnd = new Random(seed);
        var a = new int[size];
        for (int i = 0; i < size; i++)
        {
            a[i] = rnd.Next();
        }
        return a;
    }

    public static bool SequenceEqual(int[] a, int[] b)
    {
        if (ReferenceEquals(a, b)) return true;
        if (a is null || b is null) return false;
        if (a.Length != b.Length) return false;
        for (int i = 0; i < a.Length; i++)
        {
            if (a[i] != b[i]) return false;
        }
        return true;
    }
}
