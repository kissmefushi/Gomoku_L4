using Gomoku.Controller;
using Gomoku.Model;
using Moq;

namespace Gomoku.Tests;

[TestClass]
[TestCategory("Component")]
public sealed class GameComponentTests
{
    //63. гра двох людей
    [TestMethod]
    public void PlayerMove_TwoPlayers_ColorsAlternate()
    {
        //arrange
        var controller = GameController.Create(15);
        //act
        var first = controller.PlayerMove(TestBoards.At("H8"));
        var second = controller.PlayerMove(TestBoards.At("H9"));
        //assert
        Assert.IsTrue(first);
        Assert.IsTrue(second);
        Assert.AreEqual(Stone.Black, controller.Board[TestBoards.At("H8")]);
        Assert.AreEqual(Stone.White, controller.Board[TestBoards.At("H9")]);
        Assert.AreEqual(Stone.Black, controller.CurrentPlayer);
    }

    //64. відповідь складного бота
    [TestMethod]
    public void PlayerMove_AgainstHardBot_ViewSeesBothMoves()
    {
        //arrange
        var controller = GameController.Create(15);
        var view = new Mock<IGameObserver>();
        using var subscription = controller.Attach(view.Object);
        controller.SetOpponent(OpponentKind.HardBot);
        controller.PlayerMove(TestBoards.At("H8")); //act
        //assert
        view.Verify(o => o.OnGameChanged(It.IsAny<GomokuGame>(), GameEventKind.MoveMade), Times.Exactly(2));
        var botMove = controller.LastMove.GetValueOrDefault();
        Assert.AreEqual(Stone.White, botMove.Stone);
        Assert.Contains(botMove.Cell, TestBoards.Cells("G7 H7 I7 G8 I8 G9 H9 I9"));
    }

    //65. повна партія з рахунком
    [TestMethod]
    [DataRow(1)]
    [DataRow(7)]
    [DataRow(42)]
    public void FullGame_EasyPlayerAgainstHardBot_HardBotWinsAndScoreCounts(int seed)
    {
        //arrange
        var controller = GameController.Create(15);
        controller.SetOpponent(OpponentKind.HardBot);
        var player = new RandomNeighborStrategy(new Random(seed));
        //act
        while (controller.Status == GameStatus.InProgress)
        {
            controller.PlayerMove(player.ChooseMove(controller.Board, Stone.Black));
        }
        //assert
        Assert.AreEqual(GameStatus.WhiteWon, controller.Status);
        Assert.AreEqual(1, controller.Score.WhiteWins);
    }

    //66. нова партія після кінця
    [TestMethod]
    public void NewGame_AfterFinishedGame_KeepsScoreAndClearsBoard()
    {
        //arrange
        var controller = GameController.Create(15);
        foreach (var cell in TestBoards.Cells(TestBoards.BlackWinsInRow))
        {
            controller.PlayerMove(cell);
        }
        controller.NewGame(15); //act
        //assert
        Assert.AreEqual(1, controller.Score.BlackWins);
        Assert.AreEqual(GameStatus.InProgress, controller.Status);
        Assert.HasCount(225, controller.Board.EmptyCells());
    }
}
