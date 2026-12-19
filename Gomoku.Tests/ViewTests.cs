using System.Drawing;
using Gomoku.Model;
using Gomoku.View;

namespace Gomoku.Tests;

[TestClass]
[TestCategory("Unit")]
public sealed class CellNotationTests
{
    //67. запис точки
    [TestMethod]
    [DataRow(0, 0, "A1")]
    [DataRow(7, 7, "H8")]
    [DataRow(14, 14, "O15")]
    public void Format_Cell_ReturnsColumnLetterAndRowNumber(int row, int column, string expected)
    {
        var text = CellNotation.Format(new Cell(row, column)); //act
        Assert.AreEqual(expected, text); //assert
    }

    //68. підписи на краях дошки
    [TestMethod]
    public void Labels_LastLineOfNineteen_ReturnsSAndNineteen()
    {
        //assert
        Assert.AreEqual("S", CellNotation.ColumnLabel(18));
        Assert.AreEqual("19", CellNotation.RowLabel(18));
    }
}

[TestClass]
[TestCategory("Unit")]
public sealed class GameTextTests
{
    //69. назва гравця
    [TestMethod]
    [DataRow(Stone.Black, "чорні")]
    [DataRow(Stone.White, "білі")]
    public void StoneName_PlayerStone_ReturnsName(Stone stone, string expected)
    {
        var name = GameText.StoneName(stone); //act
        Assert.AreEqual(expected, name); //assert
    }

    //70. назва порожньої точки
    [TestMethod]
    public void StoneName_None_ThrowsArgumentOutOfRange()
    {
        Action act = () => GameText.StoneName(Stone.None); //act
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(act); //assert
    }

    //71. текст стану
    [TestMethod]
    [DataRow(GameStatus.InProgress, Stone.White, "Хід: білі")]
    [DataRow(GameStatus.BlackWon, Stone.Black, "Перемогли чорні!")]
    [DataRow(GameStatus.WhiteWon, Stone.White, "Перемогли білі!")]
    [DataRow(GameStatus.Draw, Stone.Black, "Нічия!")]
    public void Status_EachState_ReturnsText(GameStatus status, Stone currentPlayer, string expected)
    {
        var text = GameText.Status(status, currentPlayer); //act
        Assert.AreEqual(expected, text); //assert
    }

    //72. невідомий стан
    [TestMethod]
    public void Status_UnknownState_ThrowsArgumentOutOfRange()
    {
        Action act = () => GameText.Status((GameStatus)42, Stone.Black); //act
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(act); //assert
    }

    //73. останній хід
    [TestMethod]
    public void LastMove_Move_ShowsColorAndCell()
    {
        var text = GameText.LastMove(new Move(new Cell(8, 7), Stone.White)); //act
        Assert.AreEqual("Останній хід: білі → H9", text); //assert
    }

    //74. ходів ще не було
    [TestMethod]
    public void LastMove_Null_SaysNoMoves()
    {
        var text = GameText.LastMove(null); //act
        Assert.AreEqual("Ходів ще не було", text); //assert
    }

    //75. рахунок
    [TestMethod]
    public void Score_Counters_ShowsEachOnOwnLine()
    {
        //arrange
        var score = new Score { BlackWins = 2, WhiteWins = 1 };
        var expected = string.Join(Environment.NewLine, "Чорні: 2", "Білі: 1", "Нічиї: 0");
        var text = GameText.Score(score); //act
        Assert.AreEqual(expected, text); //assert
    }

    //76. назва суперника
    [TestMethod]
    [DataRow(OpponentKind.Human, "Інший гравець")]
    [DataRow(OpponentKind.EasyBot, "Бот — легкий")]
    [DataRow(OpponentKind.HardBot, "Бот — складний")]
    public void OpponentName_EachKind_ReturnsText(OpponentKind opponent, string expected)
    {
        var text = GameText.OpponentName(opponent); //act
        Assert.AreEqual(expected, text); //assert
    }

    //77. невідомий суперник
    [TestMethod]
    public void OpponentName_UnknownKind_ThrowsArgumentOutOfRange()
    {
        Action act = () => GameText.OpponentName((OpponentKind)42); //act
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(act); //assert
    }
}

[TestClass]
[TestCategory("Unit")]
public sealed class BoardLayoutTests
{
    //78. розмір клітинки
    [TestMethod]
    public void CellSize_SquareArea_FitsBoardWithMargins()
    {
        var layout = new BoardLayout(new Size(160, 160), 15); //act
        Assert.AreEqual(10f, layout.CellSize); //assert
    }

    //79. координати точки
    [TestMethod]
    public void PointOf_CenterCell_ReturnsCenterOfArea()
    {
        //arrange
        var layout = new BoardLayout(new Size(160, 160), 15);
        var point = layout.PointOf(TestBoards.At("H8")); //act
        Assert.AreEqual(new PointF(80, 80), point); //assert
    }

    //80. дошка по центру широкої області
    [TestMethod]
    public void PointOf_WideArea_CentersBoardHorizontally()
    {
        //arrange
        var layout = new BoardLayout(new Size(200, 160), 15);
        var point = layout.PointOf(TestBoards.At("A1")); //act
        Assert.AreEqual(new PointF(30, 10), point); //assert
    }

    //81. клік біля перетину
    [TestMethod]
    public void CellAt_PointNearIntersection_ReturnsNearestCell()
    {
        //arrange
        var layout = new BoardLayout(new Size(160, 160), 15);
        var cell = layout.CellAt(new Point(83, 77)); //act
        Assert.AreEqual(TestBoards.At("H8"), cell); //assert
    }

    //82. клік поза дошкою
    [TestMethod]
    [DataRow(2, 2)]
    [DataRow(158, 80)]
    [DataRow(80, 300)]
    public void CellAt_PointOutsideGrid_ReturnsNull(int x, int y)
    {
        //arrange
        var layout = new BoardLayout(new Size(160, 160), 15);
        var cell = layout.CellAt(new Point(x, y)); //act
        Assert.IsNull(cell); //assert
    }
}
