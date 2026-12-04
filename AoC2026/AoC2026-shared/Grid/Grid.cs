namespace AoC2026_shared.Grid;

public class Grid<T>
{
    private readonly List<Cell<T>> cells;
    private readonly List<Row<T>> rows;
    private readonly List<Column<T>> columns;

    public Grid(IEnumerable<IEnumerable<T>> values)
    {
        var cellValues = values.ToList();
        cells = cellValues
            .SelectMany((rowValues, rowNumber) => rowValues
                .Select((value, columnNumber) => new Cell<T>(value, rowNumber, columnNumber, this)))
            .ToList();
        rows = cellValues.Select((_, rowNumber) => new Row<T>(rowNumber, cells.Where(cell => cell.RowNumber == rowNumber), this)).ToList();
        columns = cellValues.First().Select((_, columnNumber) => new Column<T>(columnNumber, cells.Where(cell => cell.ColumnNumber == columnNumber), this)).ToList();

        if (rows.Any(row => row.Cells.Count != NumberOfColumns))
        {
            throw new ArgumentException("All rows must be the same length");
        }
    }

    public int NumberOfRows => rows.Count;

    public int NumberOfColumns => columns.Count;

    public IReadOnlyCollection<Row<T>> Rows => rows;

    public IReadOnlyCollection<Column<T>> Columns => columns;

    public Row<T> Row(int row) => rows[row];

    public Column<T> Column(int column) => columns[column];

    public IEnumerable<Cell<T>> Cells => cells;

    public Cell<T> ElementAt(int row, int column) => Row(row).CellAt(column);
}