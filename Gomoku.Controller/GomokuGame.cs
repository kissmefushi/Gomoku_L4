using Gomoku.Model;

namespace Gomoku.Controller;

public sealed class GomokuGame(int boardSize)
{
    private const int WinLength = 5;

    private readonly List<IGameObserver> _observers = [];
    private GameState _state = CreateState(boardSize);

    public IReadOnlyBoard Board => _state.Board;

    public Stone CurrentPlayer => _state.CurrentPlayer;

    public GameStatus Status => _state.Status;

    public Move? LastMove => _state.LastMove;

    public IReadOnlyList<Cell> WinningLine => _state.WinningLine;

    public IDisposable Attach(IGameObserver observer)
    {
        ArgumentNullException.ThrowIfNull(observer);
        _observers.Add(observer);
        return new Subscription(this, observer);
    }

    public bool IsValidMove(Cell cell) =>
        Status == GameStatus.InProgress && Board.Contains(cell) && Board.IsEmpty(cell);

    public bool TryMakeMove(Cell cell)
    {
        if (!IsValidMove(cell))
        {
            return false;
        }

        _state.Board[cell] = CurrentPlayer;
        _state.MoveCount++;
        _state.LastMove = new Move(cell, CurrentPlayer);
        UpdateStatus(cell);

        Notify(GameEventKind.MoveMade);
        if (Status != GameStatus.InProgress)
        {
            Notify(GameEventKind.GameOver);
        }

        return true;
    }

    public void Restart(int newBoardSize)
    {
        _state = CreateState(newBoardSize);
        Notify(GameEventKind.NewGame);
    }

    private static GameState CreateState(int size)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(size, WinLength);
        return new GameState(size);
    }

    private void UpdateStatus(Cell cell)
    {
        var line = Board.LongestLineThrough(cell, CurrentPlayer);
        if (line.Count >= WinLength)
        {
            _state.WinningLine = line;
            _state.Status = CurrentPlayer == Stone.Black ? GameStatus.BlackWon : GameStatus.WhiteWon;
        }
        else if (_state.MoveCount == Board.Size * Board.Size)
        {
            _state.Status = GameStatus.Draw;
        }
        else
        {
            _state.CurrentPlayer = CurrentPlayer.Opponent();
        }
    }

    private void Notify(GameEventKind kind)
    {
        foreach (var observer in _observers.ToArray())
        {
            observer.OnGameChanged(this, kind);
        }
    }

    private sealed class Subscription(GomokuGame game, IGameObserver observer) : IDisposable
    {
        public void Dispose() => game._observers.Remove(observer);
    }
}
