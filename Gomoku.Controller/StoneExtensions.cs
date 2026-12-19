using Gomoku.Model;

namespace Gomoku.Controller;

public static class StoneExtensions
{
    public static Stone Opponent(this Stone stone) => stone switch
    {
        Stone.Black => Stone.White,
        Stone.White => Stone.Black,
        _ => throw new ArgumentOutOfRangeException(nameof(stone), stone, "Порожня точка не має суперника."),
    };
}
