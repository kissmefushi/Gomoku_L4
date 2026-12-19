using Gomoku.Model;

namespace Gomoku.Controller;

public static class BoardRules
{
    private static readonly (int Row, int Column)[] Axes = [(0, 1), (1, 0), (1, 1), (1, -1)];

    public static Cell Offset(this Cell cell, int rowStep, int columnStep) =>
        new(cell.Row + rowStep, cell.Column + columnStep);

    public static Cell Center(this IReadOnlyBoard board) => new(board.Size / 2, board.Size / 2);

    public static bool Contains(this IReadOnlyBoard board, Cell cell) =>
        cell.Row >= 0 && cell.Row < board.Size && cell.Column >= 0 && cell.Column < board.Size;

    public static bool IsEmpty(this IReadOnlyBoard board, Cell cell) => board[cell] == Stone.None;

    public static IEnumerable<Cell> EmptyCells(this IReadOnlyBoard board)
    {
        for (var row = 0; row < board.Size; row++)
        {
            for (var column = 0; column < board.Size; column++)
            {
                var cell = new Cell(row, column);
                if (board.IsEmpty(cell))
                {
                    yield return cell;
                }
            }
        }
    }

    public static IReadOnlyList<Cell> LongestLineThrough(this IReadOnlyBoard board, Cell cell, Stone stone)
    {
        if (!board.Contains(cell))
        {
            throw new ArgumentOutOfRangeException(nameof(cell), cell, "Точка поза межами дошки.");
        }

        return Axes
            .Select(axis => LineAlong(board, cell, stone, axis.Row, axis.Column))
            .OrderByDescending(line => line.Count)
            .First();
    }

    private static List<Cell> LineAlong(IReadOnlyBoard board, Cell cell, Stone stone, int rowStep, int columnStep)
    {
        List<Cell> line = [cell];
        for (var next = cell.Offset(-rowStep, -columnStep); Holds(board, next, stone); next = next.Offset(-rowStep, -columnStep))
        {
            line.Insert(0, next);
        }

        for (var next = cell.Offset(rowStep, columnStep); Holds(board, next, stone); next = next.Offset(rowStep, columnStep))
        {
            line.Add(next);
        }

        return line;
    }

    private static bool Holds(IReadOnlyBoard board, Cell cell, Stone stone) =>
        board.Contains(cell) && board[cell] == stone;
}
