using AoC2026_shared.Grid;

namespace AoC2026_shared;

public static class Input
{
    public static IEnumerable<string> ReadAllLines()
    {
        return File.ReadAllLines("input.txt");
    }
    
    public static Grid<T> ReadGrid<T>(Func<char, T> parse)
    {
        var values = ReadAllLines()
            .Select(line => line.ToCharArray())
            .Select(partsPerLine => partsPerLine.Select(parse));
        
        return new Grid<T>(values);
    }

    public static Grid<T> ReadGrid<T>(string separator, Func<string, T> parse)
    {
        var values = ReadAllLines()
            .Select(line => line.Split(separator, StringSplitOptions.RemoveEmptyEntries))
            .Select(partsPerLine => partsPerLine.Select(parse));
        
        return new Grid<T>(values);
    }

    extension(IEnumerable<string> lines)
    {
        public IEnumerable<int> AsInts() => lines.Select(int.Parse);
    }
}