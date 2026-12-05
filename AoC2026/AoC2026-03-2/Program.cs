using AoC2026_shared;
using AoC2026_shared.Grid;

const char tree = '#';

var grid = Input.ReadGrid(c => c);

var trees = grid.Cells.Where(cell => cell.Value == tree).ToList();

var x = new List<HashSet<Cell<char>>>();

foreach (var firstTree in trees)
{
    foreach (var secondTree in trees)
    {
        if (firstTree == secondTree)
        {
            continue;
        }

        var horizontalDistance = firstTree.HorizontalDistanceTo(secondTree);
        var verticalDistance = firstTree.VerticalDistanceTo(secondTree);

        var thirdTree = trees
            .SingleOrDefault(t =>
                t != firstTree && t != secondTree &&
                t.Column.Number == secondTree.ColumnNumber + verticalDistance &&
                t.Row.Number == secondTree.RowNumber - horizontalDistance);
        if (thirdTree == null)
        {
            continue;
        }

        var fourthTree = trees
            .SingleOrDefault(t =>
                t != firstTree && t != secondTree && t != thirdTree &&
                t.Column.Number == thirdTree.ColumnNumber - horizontalDistance &&
                t.Row.Number == thirdTree.RowNumber - verticalDistance);
        if (fourthTree == null)
        {
            continue;
        }

        if (firstTree.SquaredDistanceTo(fourthTree) == firstTree.SquaredDistanceTo(secondTree))
        {
            var square = new HashSet<Cell<char>> { firstTree, secondTree, thirdTree, fourthTree };
            if (!x.Any(otherSquare => otherSquare.SetEquals(square)))
            {
                x.Add(square);
            }
        }
    }
}


// var combinations = trees.Combinations(2);
// var output = combinations.Count(IsSquare);

Console.WriteLine(x.Count);

bool IsSquare<T>(IReadOnlyCollection<Cell<T>> cells)
{
    if (cells.Count != 4)
    {
        return false;
    }

    var distances = cells.Combinations(2)
        .Select(combination =>
        {
            var pair = combination.ToList();
            return pair.ElementAt(0).SquaredDistanceTo(pair.ElementAt(1));
        })
        .OrderBy(distance => distance)
        .ToList();

    if (distances.Any(distance => distance <= 0))
    {
        return false;
    }

    if (distances.Take(4).Distinct().Count() != 1)
    {
        return false;
    }

    if (distances.Skip(4).Distinct().Count() != 1)
    {
        return false;
    }

    return true;
}