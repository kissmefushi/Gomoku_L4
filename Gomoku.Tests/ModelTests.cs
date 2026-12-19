using Gomoku.Model;

namespace Gomoku.Tests;

[TestClass]
[TestCategory("Unit")]
public sealed class ModelTests
{
    //1. Equals і GetHashCode
    [TestMethod]
    public void Cell_SameCoordinates_EqualWithSameHashCode()
    {
        //arrange
        var first = new Cell(5, 6);
        var second = new Cell(5, 6);
        //assert
        Assert.AreEqual(first, second);
        Assert.AreEqual(first.GetHashCode(), second.GetHashCode());
    }

    //2. HashSet без дублікатів
    [TestMethod]
    public void HashSet_SameCellTwice_StoresItOnce()
    {
        HashSet<Cell> cells = [new Cell(1, 1), new Cell(1, 1), new Cell(2, 2)]; //act
        Assert.HasCount(2, cells); //assert
    }

    //3. нова дошка
    [TestMethod]
    public void Board_New_HasSizeAndEmptyCells()
    {
        var board = new Board(15); //act
        //assert
        Assert.AreEqual(15, board.Size);
        Assert.AreEqual(Stone.None, board[new Cell(0, 0)]);
        Assert.AreEqual(Stone.None, board[new Cell(14, 14)]);
    }

    //4. дошка зберігає камінь
    [TestMethod]
    public void Board_SetStone_ReturnsSameStone()
    {
        //arrange
        var board = new Board(5);
        var cell = new Cell(2, 3);
        board[cell] = Stone.White; //act
        Assert.AreEqual(Stone.White, board[cell]); //assert
    }

    //5. початковий стан партії
    [TestMethod]
    public void GameState_New_HasStartValues()
    {
        var state = new GameState(9); //act
        //assert
        Assert.AreEqual(9, state.Board.Size);
        Assert.AreEqual(Stone.Black, state.CurrentPlayer);
        Assert.AreEqual(GameStatus.InProgress, state.Status);
        Assert.IsNull(state.LastMove);
        Assert.IsEmpty(state.WinningLine);
        Assert.AreEqual(0, state.MoveCount);
    }
}
