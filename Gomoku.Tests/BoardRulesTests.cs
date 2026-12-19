using Gomoku.Controller;
using Gomoku.Model;

namespace Gomoku.Tests;

[TestClass]
[TestCategory("Unit")]
public sealed class BoardRulesTests
{
    //6. зсув точки
    [TestMethod]
    public void Offset_PositiveAndNegativeSteps_ShiftsRowAndColumn()
    {
        //arrange
        var cell = new Cell(3, 4);
        var shifted = cell.Offset(1, -2); //act
        Assert.AreEqual(new Cell(4, 2), shifted); //assert
    }

    //7. центр
    [TestMethod]
    public void Center_OddSize_ReturnsMiddlePoint()
    {
        //arrange
        var board = new Board(15);
        var center = board.Center(); //act
        Assert.AreEqual(new Cell(7, 7), center); //assert
    }

    //8. межі дошки
    [TestMethod]
    [DataRow(0, 0, true)]
    [DataRow(14, 14, true)]
    [DataRow(-1, 0, false)]
    [DataRow(15, 3, false)]
    [DataRow(3, -1, false)]
    [DataRow(0, 15, false)]
    public void Contains_Cell_ReturnsWhetherInsideBoard(int row, int column, bool expected)
    {
        //arrange
        var board = new Board(15);
        var contains = board.Contains(new Cell(row, column)); //act
        Assert.AreEqual(expected, contains); //assert
    }

    //9. вільна і зайнята точка
    [TestMethod]
    public void IsEmpty_FreeAndOccupiedCells_ReturnsWhetherFree()
    {
        //arrange
        var board = TestBoards.Create(5, black: "C3");
        //assert
        Assert.IsFalse(board.IsEmpty(TestBoards.At("C3")));
        Assert.IsTrue(board.IsEmpty(TestBoards.At("C4")));
    }

    //10. список вільних точок
    [TestMethod]
    public void EmptyCells_TwoStonesOnBoard_SkipsThem()
    {
        //arrange
        var board = TestBoards.Create(5, black: "A1", white: "E5");
        var empty = board.EmptyCells().ToList(); //act
        //assert
        Assert.HasCount(23, empty);
        Assert.DoesNotContain(TestBoards.At("A1"), empty);
        Assert.DoesNotContain(TestBoards.At("E5"), empty);
    }

    //11. лінії в 4 напрямках
    [TestMethod]
    [DataRow("D8 E8 F8 G8", "C8", "C8 D8 E8 F8 G8")]
    [DataRow("H4 H5 H6", "H7", "H4 H5 H6 H7")]
    [DataRow("A1 B2 D4", "C3", "A1 B2 C3 D4")]
    [DataRow("E1 D2 B4", "C3", "E1 D2 C3 B4")]
    public void LongestLineThrough_StonesAlongAxis_ReturnsOrderedLine(string black, string through, string expected)
    {
        //arrange
        var board = TestBoards.Create(15, black: black);
        var line = board.LongestLineThrough(TestBoards.At(through), Stone.Black); //act
        Assert.AreEqual(expected, TestBoards.Format(line)); //assert
    }

    //12. камінь суперника на лінії
    [TestMethod]
    public void LongestLineThrough_OpponentStoneInTheWay_StopsBeforeIt()
    {
        //arrange
        var board = TestBoards.Create(15, black: "D8 E8", white: "F8");
        var line = board.LongestLineThrough(TestBoards.At("C8"), Stone.Black); //act
        Assert.AreEqual("C8 D8 E8", TestBoards.Format(line)); //assert
    }

    //13. порожня точка в лінії
    [TestMethod]
    public void LongestLineThrough_EmptyCellInGap_CountsCellAsStone()
    {
        //arrange
        var board = TestBoards.Create(15, black: "D8 E8 G8 H8");
        var line = board.LongestLineThrough(TestBoards.At("F8"), Stone.Black); //act
        Assert.HasCount(5, line); //assert
    }

    //14. лінія за межами
    [TestMethod]
    public void LongestLineThrough_CellOutsideBoard_ThrowsArgumentOutOfRange()
    {
        //arrange
        var board = new Board(5);
        Action act = () => board.LongestLineThrough(new Cell(9, 9), Stone.Black); //act
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(act); //assert
    }
}

[TestClass]
[TestCategory("Unit")]
public sealed class StoneTests
{
    //15. суперник
    [TestMethod]
    [DataRow(Stone.Black, Stone.White)]
    [DataRow(Stone.White, Stone.Black)]
    public void Opponent_PlayerStone_ReturnsOtherColor(Stone stone, Stone expected)
    {
        var opponent = stone.Opponent(); //act
        Assert.AreEqual(expected, opponent); //assert
    }

    //16. суперник порожньої точки
    [TestMethod]
    public void Opponent_None_ThrowsArgumentOutOfRange()
    {
        Action act = () => Stone.None.Opponent(); //act
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(act); //assert
    }
}
