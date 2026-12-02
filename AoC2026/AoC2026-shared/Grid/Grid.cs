namespace AoC2026_shared.Grid;

public class Grid<T>
{
    private readonly List<List<Cell<T>>> cells;

    public Grid(IEnumerable<IEnumerable<T>> values)
    {
        cells = values
            .Select(row => row.Select(value => new Cell<T>(value, this)).ToList())
            .ToList();
        
        if (cells.Any(row => row.Count != NumberOfColumns))
        {
            throw new ArgumentException("All rows must be the same length");
        }
    }

    public int NumberOfRows => cells.Count;

    public int NumberOfColumns => cells.First().Count;

    public IEnumerable<IEnumerable<Cell<T>>> Rows => cells;
    
    public IEnumerable<IEnumerable<Cell<T>>> Columns => Enumerable.Range(0, NumberOfColumns).Select(column => cells.Select(row => row[column]).ToList());
    
    public Cell<T> ElementAt(int row, int column) => cells[row][column];
}