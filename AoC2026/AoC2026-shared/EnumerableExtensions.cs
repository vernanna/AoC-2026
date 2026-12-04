namespace AoC2026_shared;

public static class EnumerableExtensions
{
    public static int Multiply(this IEnumerable<int> self) => self.Aggregate(1, (a, b) => a * b);

    public static IEnumerable<(T, K)> PairWith<T, K>(this IEnumerable<T> self, IEnumerable<K> other)
    {
        var first = self.ToList();
        var second = other.ToList();
        if (first.Count != second.Count)
        {
            throw new ArgumentException("Both sequences must be the same length");
        }

        return first.Zip(second, (a, b) => (a, b));
    }
}