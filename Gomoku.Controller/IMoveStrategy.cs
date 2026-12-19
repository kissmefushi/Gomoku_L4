using Gomoku.Model;

namespace Gomoku.Controller;

public interface IMoveStrategy
{
    Cell ChooseMove(IReadOnlyBoard board, Stone stone);
}
