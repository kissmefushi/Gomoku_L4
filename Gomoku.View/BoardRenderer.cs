using System.Drawing.Drawing2D;
using Gomoku.Controller;
using Gomoku.Model;

namespace Gomoku.View;

internal static class BoardRenderer
{
    private const int HoverAlpha = 110;

    private static readonly Color BoardColor = Color.FromArgb(222, 184, 120);
    private static readonly Color LineColor = Color.FromArgb(90, 60, 30);
    private static readonly Color WinColor = Color.FromArgb(170, 210, 40, 40);

    public static void Draw(Graphics graphics, BoardLayout layout, GameController controller, Cell? hoverCell)
    {
        graphics.SmoothingMode = SmoothingMode.AntiAlias;
        graphics.Clear(BoardColor);
        DrawGrid(graphics, layout, controller.Board.Size);
        DrawStones(graphics, layout, controller.Board);
        DrawLastMove(graphics, layout, controller.LastMove);
        DrawWinningLine(graphics, layout, controller.WinningLine);
        DrawHover(graphics, layout, controller, hoverCell);
    }

    private static void DrawGrid(Graphics graphics, BoardLayout layout, int size)
    {
        using var pen = new Pen(LineColor);
        using var brush = new SolidBrush(LineColor);
        using var font = new Font(FontFamily.GenericSansSerif, Math.Max(6f, layout.CellSize * 0.32f));
        using var format = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
        var labelOffset = layout.CellSize * 0.6f;

        for (var i = 0; i < size; i++)
        {
            var rowStart = layout.PointOf(new Cell(i, 0));
            var rowEnd = layout.PointOf(new Cell(i, size - 1));
            graphics.DrawLine(pen, rowStart, rowEnd);
            graphics.DrawString(CellNotation.RowLabel(i), font, brush, rowStart.X - labelOffset, rowStart.Y, format);

            var columnStart = layout.PointOf(new Cell(0, i));
            var columnEnd = layout.PointOf(new Cell(size - 1, i));
            graphics.DrawLine(pen, columnStart, columnEnd);
            graphics.DrawString(CellNotation.ColumnLabel(i), font, brush, columnStart.X, columnStart.Y - labelOffset, format);
        }

        var center = layout.PointOf(new Cell(size / 2, size / 2));
        var dot = layout.CellSize * 0.1f;
        graphics.FillEllipse(brush, center.X - dot, center.Y - dot, 2 * dot, 2 * dot);
    }

    private static void DrawStones(Graphics graphics, BoardLayout layout, IReadOnlyBoard board)
    {
        for (var row = 0; row < board.Size; row++)
        {
            for (var column = 0; column < board.Size; column++)
            {
                var cell = new Cell(row, column);
                if (board[cell] != Stone.None)
                {
                    DrawStone(graphics, layout, cell, board[cell], byte.MaxValue);
                }
            }
        }
    }

    private static void DrawStone(Graphics graphics, BoardLayout layout, Cell cell, Stone stone, int alpha)
    {
        var center = layout.PointOf(cell);
        var radius = layout.CellSize * 0.45f;
        var bounds = new RectangleF(center.X - radius, center.Y - radius, 2 * radius, 2 * radius);
        var (light, dark) = stone == Stone.Black
            ? (Color.FromArgb(alpha, 110, 110, 110), Color.FromArgb(alpha, 15, 15, 15))
            : (Color.FromArgb(alpha, 255, 255, 255), Color.FromArgb(alpha, 190, 190, 190));

        using var path = new GraphicsPath();
        path.AddEllipse(bounds);
        using var brush = new PathGradientBrush(path)
        {
            CenterPoint = new PointF(center.X - radius / 3, center.Y - radius / 3),
            CenterColor = light,
            SurroundColors = [dark],
        };
        using var outline = new Pen(Color.FromArgb(alpha, 40, 40, 40));
        graphics.FillEllipse(brush, bounds);
        graphics.DrawEllipse(outline, bounds);
    }

    private static void DrawLastMove(Graphics graphics, BoardLayout layout, Move? lastMove)
    {
        if (lastMove is not { } move)
        {
            return;
        }

        var center = layout.PointOf(move.Cell);
        var marker = layout.CellSize * 0.12f;
        graphics.FillEllipse(Brushes.Red, center.X - marker, center.Y - marker, 2 * marker, 2 * marker);
    }

    private static void DrawWinningLine(Graphics graphics, BoardLayout layout, IReadOnlyList<Cell> line)
    {
        if (line.Count == 0)
        {
            return;
        }

        using var pen = new Pen(WinColor, layout.CellSize * 0.2f) { StartCap = LineCap.Round, EndCap = LineCap.Round };
        graphics.DrawLine(pen, layout.PointOf(line[0]), layout.PointOf(line[^1]));
    }

    private static void DrawHover(Graphics graphics, BoardLayout layout, GameController controller, Cell? hoverCell)
    {
        if (hoverCell is { } cell && controller.IsValidMove(cell))
        {
            DrawStone(graphics, layout, cell, controller.CurrentPlayer, HoverAlpha);
        }
    }
}
