using Gomoku.Model;

namespace Gomoku.View;

public static class GameText
{
    public static string StoneName(Stone stone) => stone switch
    {
        Stone.Black => "чорні",
        Stone.White => "білі",
        _ => throw new ArgumentOutOfRangeException(nameof(stone), stone, "Порожня точка не належить гравцю."),
    };

    public static string Status(GameStatus status, Stone currentPlayer) => status switch
    {
        GameStatus.InProgress => $"Хід: {StoneName(currentPlayer)}",
        GameStatus.BlackWon => "Перемогли чорні!",
        GameStatus.WhiteWon => "Перемогли білі!",
        GameStatus.Draw => "Нічия!",
        _ => throw new ArgumentOutOfRangeException(nameof(status), status, "Невідомий стан гри."),
    };

    public static string LastMove(Move? move) => move is { } last
        ? $"Останній хід: {StoneName(last.Stone)} → {CellNotation.Format(last.Cell)}"
        : "Ходів ще не було";

    public static string Score(Score score) =>
        $"Чорні: {score.BlackWins}{Environment.NewLine}Білі: {score.WhiteWins}{Environment.NewLine}Нічиї: {score.Draws}";

    public static string OpponentName(OpponentKind opponent) => opponent switch
    {
        OpponentKind.Human => "Інший гравець",
        OpponentKind.EasyBot => "Бот — легкий",
        OpponentKind.HardBot => "Бот — складний",
        _ => throw new ArgumentOutOfRangeException(nameof(opponent), opponent, "Невідомий суперник."),
    };
}
