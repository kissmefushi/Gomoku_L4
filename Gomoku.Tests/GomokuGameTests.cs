using Gomoku.Controller;
using Gomoku.Model;

namespace Gomoku.Tests;

[TestClass]
[TestCategory("Unit")]
public sealed class GomokuGameTests
{
    //17. нова гра
    [TestMethod]
    public void Constructor_Size15_StartsNewGame()
    {
        var game = new GomokuGame(15); //act
        //assert
        Assert.AreEqual(15, game.Board.Size);
        Assert.AreEqual(Stone.Black, game.CurrentPlayer);
        Assert.AreEqual(GameStatus.InProgress, game.Status);
        Assert.IsNull(game.LastMove);
        Assert.IsEmpty(game.WinningLine);
    }

    //18. дошка менша за 5
    [TestMethod]
    public void Constructor_BoardSmallerThanFive_ThrowsArgumentOutOfRange()
    {
        Action act = () => new GomokuGame(4); //act
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(act); //assert
    }

    //19. хід
    [TestMethod]
    public void TryMakeMove_FreeCell_PlacesStoneAndPassesTurn()
    {
        //arrange
        var game = new GomokuGame(15);
        var cell = TestBoards.At("H8");
        var moved = game.TryMakeMove(cell); //act
        //assert
        Assert.IsTrue(moved);
        Assert.AreEqual(Stone.Black, game.Board[cell]);
        Assert.AreEqual(new Move(cell, Stone.Black), game.LastMove);
        Assert.AreEqual(Stone.White, game.CurrentPlayer);
    }

    //20. зайнята точка
    [TestMethod]
    public void TryMakeMove_OccupiedCell_ReturnsFalseAndKeepsTurn()
    {
        //arrange
        var game = new GomokuGame(15);
        TestBoards.Play(game, "H8");
        var moved = game.TryMakeMove(TestBoards.At("H8")); //act
        //assert
        Assert.IsFalse(moved);
        Assert.AreEqual(Stone.White, game.CurrentPlayer);
    }

    //21. хід за межами
    [TestMethod]
    [DataRow(-1, 0)]
    [DataRow(0, 15)]
    public void TryMakeMove_CellOutsideBoard_ReturnsFalse(int row, int column)
    {
        //arrange
        var game = new GomokuGame(15);
        var moved = game.TryMakeMove(new Cell(row, column)); //act
        Assert.IsFalse(moved); //assert
    }

    //22. перемога чорних
    [TestMethod]
    public void TryMakeMove_FiveInRow_BlackWinsWithWinningLine()
    {
        //arrange
        var game = new GomokuGame(15);
        TestBoards.Play(game, TestBoards.BlackWinsInRow); //act
        //assert
        Assert.AreEqual(GameStatus.BlackWon, game.Status);
        Assert.AreEqual("D8 E8 F8 G8 H8", TestBoards.Format(game.WinningLine));
        Assert.AreEqual(Stone.Black, game.CurrentPlayer);
    }

    //23. перемога білих
    [TestMethod]
    public void TryMakeMove_FiveOnDiagonal_WhiteWins()
    {
        //arrange
        var game = new GomokuGame(15);
        TestBoards.Play(game, TestBoards.WhiteWinsOnDiagonal); //act
        //assert
        Assert.AreEqual(GameStatus.WhiteWon, game.Status);
        Assert.AreEqual("A1 B2 C3 D4 E5", TestBoards.Format(game.WinningLine));
    }

    //24. хід після кінця гри
    [TestMethod]
    public void TryMakeMove_AfterGameOver_ReturnsFalse()
    {
        //arrange
        var game = new GomokuGame(15);
        TestBoards.Play(game, TestBoards.BlackWinsInRow);
        var moved = game.TryMakeMove(TestBoards.At("A1")); //act
        Assert.IsFalse(moved); //assert
    }

    //25. нічия
    [TestMethod]
    public void TryMakeMove_LastFreeCellWithoutFive_EndsInDraw()
    {
        //arrange
        var game = new GomokuGame(5);
        TestBoards.Play(game, TestBoards.DrawOnFiveByFive); //act
        //assert
        Assert.AreEqual(GameStatus.Draw, game.Status);
        Assert.IsEmpty(game.WinningLine);
    }

    //26. можливість ходу
    [TestMethod]
    [DataRow("H9", true)]
    [DataRow("H8", false)]
    [DataRow("P1", false)]
    public void IsValidMove_Cell_ReturnsWhetherMoveAllowed(string notation, bool expected)
    {
        //arrange
        var game = new GomokuGame(15);
        TestBoards.Play(game, "H8");
        var valid = game.IsValidMove(TestBoards.At(notation)); //act
        Assert.AreEqual(expected, valid); //assert
    }

    //27. після кінця гри ходити не можна
    [TestMethod]
    public void IsValidMove_GameOver_ReturnsFalse()
    {
        //arrange
        var game = new GomokuGame(15);
        TestBoards.Play(game, TestBoards.BlackWinsInRow);
        var valid = game.IsValidMove(TestBoards.At("A1")); //act
        Assert.IsFalse(valid); //assert
    }

    //28. нова партія з іншим розміром
    [TestMethod]
    public void Restart_NewSize_ResetsStateOnNewBoard()
    {
        //arrange
        var game = new GomokuGame(15);
        TestBoards.Play(game, TestBoards.BlackWinsInRow);
        game.Restart(9); //act
        //assert
        Assert.AreEqual(9, game.Board.Size);
        Assert.AreEqual(GameStatus.InProgress, game.Status);
        Assert.AreEqual(Stone.Black, game.CurrentPlayer);
        Assert.IsNull(game.LastMove);
        Assert.IsEmpty(game.WinningLine);
        Assert.HasCount(81, game.Board.EmptyCells());
    }

    //29. нова партія на замалій дошці
    [TestMethod]
    public void Restart_BoardSmallerThanFive_ThrowsArgumentOutOfRange()
    {
        //arrange
        var game = new GomokuGame(15);
        Action act = () => game.Restart(3); //act
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(act); //assert
    }
}
