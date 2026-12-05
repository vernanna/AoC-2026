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

    public static IEnumerable<T> SkipIndex<T>(this IEnumerable<T> self, int indexToSkip) =>
        self.Where((item, index) => index != indexToSkip);

    public static bool SequenceEqual<T>(this IEnumerable<T> self, IEnumerable<T> other, Func<T, T, bool> areEqual)
    {
        var firstItems = self.ToList();
        var secondItems = other.ToList();

        if (firstItems.Count != secondItems.Count)
        {
            return false;
        }

        for (var i = 0; i < firstItems.Count; i++)
        {
            if (!areEqual(firstItems.ElementAt(i), secondItems.ElementAt(i)))
            {
                return false;
            }
        }

        return true;
    }

    public static TCollection Do<TCollection, T>(this TCollection self, Action<T> action) where TCollection : IReadOnlyCollection<T>
    {
        foreach (var item in self)
        {
            action(item);
        }

        return self;
    }

    public static IEnumerable<(T, T)> ConsecutivePairs<T>(this IEnumerable<T> self)
    {
        var items = self.ToList();
        return items.Zip(items.Skip(1), (a, b) => (a, b));
    }
    
    public static IEnumerable<T> Except<T>(this IEnumerable<T> self, T item) => self.Where(x => !EqualityComparer<T>.Default.Equals(x, item));
}