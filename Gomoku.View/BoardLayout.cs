using Gomoku.Model;

namespace Gomoku.View;

public sealed class BoardLayout
{
    private readonly int _boardSize;
    private readonly PointF _origin;

    public BoardLayout(Size area, int boardSize)
    {
        _boardSize = boardSize;
        CellSize = Math.Min(area.Width, area.Height) / (boardSize + 1f);
        var span = CellSize * (boardSize - 1);
        _origin = new PointF((area.Width - span) / 2, (area.Height - span) / 2);
    }

    public float CellSize { get; }

    public PointF PointOf(Cell cell) =>
        new(_origin.X + cell.Column * CellSize, _origin.Y + cell.Row * CellSize);

    public Cell? CellAt(Point location)
    {
        var column = (int)MathF.Round((location.X - _origin.X) / CellSize);
        var row = (int)MathF.Round((location.Y - _origin.Y) / CellSize);
        return row >= 0 && row < _boardSize && column >= 0 && column < _boardSize
            ? new Cell(row, column)
            : null;
    }
}
