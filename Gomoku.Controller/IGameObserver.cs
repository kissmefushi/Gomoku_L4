namespace Gomoku.Controller;

public interface IGameObserver
{
    void OnGameChanged(GomokuGame game, GameEventKind kind);
}
