using Gomoku.Model;

namespace Gomoku.Controller;

public sealed class GameController
{
    private const Stone BotStone = Stone.White;

    private readonly GomokuGame _game;
    private readonly IMoveStrategy _easyBot;
    private readonly IMoveStrategy _hardBot;
    private IMoveStrategy? _opponent;

    public GameController(GomokuGame game, IMoveStrategy easyBot, IMoveStrategy hardBot)
    {
        _game = game;
        _easyBot = easyBot;
        _hardBot = hardBot;
        _game.Attach(new ScoreBoard(Score));
    }

    public Score Score { get; } = new();

    public IReadOnlyBoard Board => _game.Board;

    public Stone CurrentPlayer => _game.CurrentPlayer;

    public GameStatus Status => _game.Status;

    public Move? LastMove => _game.LastMove;

    public IReadOnlyList<Cell> WinningLine => _game.WinningLine;

    public static GameController Create(int boardSize) =>
        new(new GomokuGame(boardSize), new RandomNeighborStrategy(Random.Shared), new GreedyStrategy());

    public IDisposable Attach(IGameObserver observer) => _game.Attach(observer);

    public bool IsValidMove(Cell cell) => _game.IsValidMove(cell);

    public void SetOpponent(OpponentKind opponent)
    {
        _opponent = opponent switch
        {
            OpponentKind.EasyBot => _easyBot,
            OpponentKind.HardBot => _hardBot,
            _ => null,
        };
        MakeBotMoveIfNeeded();
    }

    public bool PlayerMove(Cell cell)
    {
        if (!_game.TryMakeMove(cell))
        {
            return false;
        }

        MakeBotMoveIfNeeded();
        return true;
    }

    public void NewGame(int boardSize) => _game.Restart(boardSize);

    private void MakeBotMoveIfNeeded()
    {
        if (_opponent is null || _game.Status != GameStatus.InProgress || _game.CurrentPlayer != BotStone)
        {
            return;
        }

        var cell = _opponent.ChooseMove(_game.Board, BotStone);
        if (!_game.TryMakeMove(cell))
        {
            throw new InvalidOperationException($"Бот обрав неможливий хід {cell}.");
        }
    }
}
