using AoC2026_shared;

const char tree = '#';

var grid = Input.ReadGrid(c => c);

long output = 0;

foreach (var row in grid.Rows)
{
    foreach (var otherRow in grid.Rows.Skip(row.Number + 1))
    {
        var verticalDistance = otherRow.Number - row.Number;
        var matchingPairs = row.Cells
            .PairWith(otherRow.Cells)
            .Where(pair => pair.Item1.Value == tree && pair.Item2.Value == tree)
            .ToList();
        output += matchingPairs
            .Count(pair => matchingPairs.Any(otherPair =>
                otherPair.Item1.HorizontalDistanceTo(pair.Item1) == verticalDistance &&
                pair.Item1.Column.Number < otherPair.Item1.Column.Number));
    }
}

Console.WriteLine(output);