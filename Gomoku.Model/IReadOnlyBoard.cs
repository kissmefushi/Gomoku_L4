namespace Gomoku.Model;

public interface IReadOnlyBoard
{
    int Size { get; }

    Stone this[Cell cell] { get; }
}
