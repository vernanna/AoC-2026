namespace AoC2026_shared;

public static class EnumerableExtensions
{
    public static int Multiply(this IEnumerable<int> self) => self.Aggregate(1, (a, b) => a * b);
}