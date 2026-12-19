using Gomoku.Model;

namespace Gomoku.Controller;

public sealed class ScoreBoard(Score score) : IGameObserver
{
    public void OnGameChanged(GomokuGame game, GameEventKind kind)
    {
        if (kind != GameEventKind.GameOver)
        {
            return;
        }

        switch (game.Status)
        {
            case GameStatus.BlackWon:
                score.BlackWins++;
                break;
            case GameStatus.WhiteWon:
                score.WhiteWins++;
                break;
            case GameStatus.Draw:
                score.Draws++;
                break;
        }
    }
}
