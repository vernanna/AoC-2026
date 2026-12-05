using AoC2026_shared;
using AoC2026_shared.Grid;

const char wildcard = '?';

var barcode = string.Join(string.Empty, Input.ReadAllLines());

var output = NumberOfInstructions(barcode);

Console.WriteLine(output);

int NumberOfInstructions(string barcode)
{
    for (var i = 1; i < barcode.Length; i++)
    {
        if (barcode
            .Chunk(i)
            .Combinations(2)
            .All(pair => Matches(pair.ElementAt(0), pair.ElementAt(1))))
        {
            return i;
        }
    }

    return barcode.Length;
}

bool Matches(IReadOnlyCollection<char> first, IReadOnlyCollection<char> second)
{
    var length = Math.Min(first.Count, second.Count);
    return first
        .Take(length)
        .PairWith(second.Take(length))
        .All(pair => pair.Item1 == pair.Item2 || pair.Item1 == wildcard || pair.Item2 == wildcard);
}