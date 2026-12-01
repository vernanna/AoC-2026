namespace AoC2026_shared;

public static class Input
{
    public static IEnumerable<string> ReadAllLines()
    {
        return File.ReadAllLines("input.txt");
    }

    extension(IEnumerable<string> lines)
    {
        public IEnumerable<int> AsInts() => lines.Select(int.Parse);
    }
}