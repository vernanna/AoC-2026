namespace AoC2026_shared.Grid;

public class Cell<T>
{
    private T value;
    private Grid<T> grid;

    public Cell(T value, Grid<T> grid)
    {
        this.value = value;
        this.grid = grid;
    }
}