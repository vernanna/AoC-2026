namespace AoC2026_shared.Grid;

public class Row<T>
{
    private readonly Grid<T> grid;

    public Row(int number, IEnumerable<Cell<T>> cells, Grid<T> grid)
    {
        this.grid = grid;
        Number = number;
        Cells = cells.ToList();
    }

    public int Number { get; }

    public IReadOnlyCollection<Cell<T>> Cells { get; }

    public Cell<T> CellAt(int column) => Cells.ElementAt(column);
}