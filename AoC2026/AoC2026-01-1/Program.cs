using AoC2026_shared;

var output = Input.ReadAllLines()
    .AsInts()
    .GroupBy(id => id)
    .OrderByDescending(g => g.Count())
    .Take(3)
    .Select(g => g.Key)
    .Multiply();

Console.WriteLine(output);