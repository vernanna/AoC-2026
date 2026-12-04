namespace AoC2026_shared.Grid;

public class Cell<T>
{
    private readonly Grid<T> grid;
    
    public Cell(T value, int rowNumber, int columnNumber, Grid<T> grid)
    {
        Value = value;
        RowNumber = rowNumber;
        ColumnNumber = columnNumber;
        this.grid = grid;
    }

    public T Value { get; }
    
    public int RowNumber { get; }
    
    public int ColumnNumber { get; }

    public Row<T> Row => grid.Row(RowNumber);

    public Column<T> Column => grid.Column(ColumnNumber);

    public int HorizontalDistanceTo(Cell<T> other) => Math.Abs(ColumnNumber - other.ColumnNumber);

    public int VerticalDistanceTo(Cell<T> other) => Math.Abs(RowNumber - other.RowNumber);

    public double SquaredDistanceTo(Cell<T> other) =>
        Math.Pow(VerticalDistanceTo(other), 2) + Math.Pow(HorizontalDistanceTo(other), 2);

    public double DistanceTo(Cell<T> other) => Math.Sqrt(SquaredDistanceTo(other));
}