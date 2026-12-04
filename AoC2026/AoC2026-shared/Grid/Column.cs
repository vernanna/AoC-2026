namespace AoC2026_shared.Grid;

public class Column<T>
{
    private readonly Grid<T> grid;

    public Column(int number, IEnumerable<Cell<T>> cells, Grid<T> grid)
    {
        this.grid = grid;
        Number = number;
        Cells = cells.ToList();
    }

    public int Number { get; }

    public IReadOnlyCollection<Cell<T>> Cells { get; }

    public Cell<T> CellAt(int row) => Cells.ElementAt(row);
}