namespace Gomoku.Model;

public sealed class Board(int size) : IReadOnlyBoard
{
    private readonly Stone[,] _stones = new Stone[size, size];

    public int Size { get; } = size;

    public Stone this[Cell cell]
    {
        get => _stones[cell.Row, cell.Column];
        set => _stones[cell.Row, cell.Column] = value;
    }
}
