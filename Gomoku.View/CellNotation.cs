using System.Globalization;
using Gomoku.Model;

namespace Gomoku.View;

public static class CellNotation
{
    public static string ColumnLabel(int column) => ((char)('A' + column)).ToString();

    public static string RowLabel(int row) => (row + 1).ToString(CultureInfo.InvariantCulture);

    public static string Format(Cell cell) => ColumnLabel(cell.Column) + RowLabel(cell.Row);
}
