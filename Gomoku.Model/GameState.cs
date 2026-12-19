namespace Gomoku.Model;

public sealed class GameState(int boardSize)
{
    public Board Board { get; } = new(boardSize);

    public Stone CurrentPlayer { get; set; } = Stone.Black;

    public GameStatus Status { get; set; } = GameStatus.InProgress;

    public Move? LastMove { get; set; }

    public IReadOnlyList<Cell> WinningLine { get; set; } = [];

    public int MoveCount { get; set; }
}
