using Gomoku.Controller;
using Gomoku.Model;
using Moq;

namespace Gomoku.Tests;

[TestClass]
[TestCategory("Unit")]
public sealed class GameControllerTests
{
    //50. бот чекає хід чорних
    [TestMethod]
    public void SetOpponent_BlackToMove_BotWaits()
    {
        //arrange
        var game = new GomokuGame(15);
        var easyBot = new Mock<IMoveStrategy>();
        var hardBot = new Mock<IMoveStrategy>();
        var controller = new GameController(game, easyBot.Object, hardBot.Object);
        controller.SetOpponent(OpponentKind.EasyBot); //act
        easyBot.Verify(s => s.ChooseMove(It.IsAny<IReadOnlyBoard>(), It.IsAny<Stone>()), Times.Never()); //assert
    }

    //51. легкий бот відповідає на хід
    [TestMethod]
    public void PlayerMove_AgainstEasyBot_AsksEasyStrategyOnceAndPlaysItsMove()
    {
        //arrange
        var game = new GomokuGame(15);
        var easyBot = new Mock<IMoveStrategy>();
        var hardBot = new Mock<IMoveStrategy>();
        easyBot.Setup(s => s.ChooseMove(game.Board, Stone.White)).Returns(TestBoards.At("A1"));
        var controller = new GameController(game, easyBot.Object, hardBot.Object);
        controller.SetOpponent(OpponentKind.EasyBot);
        var moved = controller.PlayerMove(TestBoards.At("H8")); //act
        //assert
        Assert.IsTrue(moved);
        easyBot.Verify(s => s.ChooseMove(game.Board, Stone.White), Times.Once());
        hardBot.Verify(s => s.ChooseMove(It.IsAny<IReadOnlyBoard>(), It.IsAny<Stone>()), Times.Never());
        Assert.AreEqual(new Move(TestBoards.At("A1"), Stone.White), controller.LastMove);
        Assert.AreEqual(Stone.Black, controller.CurrentPlayer);
    }

    //52. складний бот відповідає на хід
    [TestMethod]
    public void PlayerMove_AgainstHardBot_AsksHardStrategyOnly()
    {
        //arrange
        var game = new GomokuGame(15);
        var easyBot = new Mock<IMoveStrategy>();
        var hardBot = new Mock<IMoveStrategy>();
        hardBot.Setup(s => s.ChooseMove(game.Board, Stone.White)).Returns(TestBoards.At("A1"));
        var controller = new GameController(game, easyBot.Object, hardBot.Object);
        controller.SetOpponent(OpponentKind.HardBot);
        controller.PlayerMove(TestBoards.At("H8")); //act
        //assert
        hardBot.Verify(s => s.ChooseMove(game.Board, Stone.White), Times.Once());
        easyBot.Verify(s => s.ChooseMove(It.IsAny<IReadOnlyBoard>(), It.IsAny<Stone>()), Times.Never());
    }

    //53. зайнята точка, бот чекає
    [TestMethod]
    public void PlayerMove_OccupiedCell_ReturnsFalseAndBotWaits()
    {
        //arrange
        var game = new GomokuGame(15);
        var easyBot = new Mock<IMoveStrategy>();
        var hardBot = new Mock<IMoveStrategy>();
        easyBot.SetupSequence(s => s.ChooseMove(game.Board, Stone.White))
            .Returns(TestBoards.At("A1"))
            .Returns(TestBoards.At("A2"));
        var controller = new GameController(game, easyBot.Object, hardBot.Object);
        controller.SetOpponent(OpponentKind.EasyBot);
        controller.PlayerMove(TestBoards.At("H8"));
        var moved = controller.PlayerMove(TestBoards.At("H8")); //act
        //assert
        Assert.IsFalse(moved);
        easyBot.Verify(s => s.ChooseMove(game.Board, Stone.White), Times.Once());
    }

    //54. виграшний хід, бот мовчить
    [TestMethod]
    public void PlayerMove_WinningMoveAgainstBot_BotDoesNotAnswer()
    {
        //arrange
        var game = new GomokuGame(15);
        var easyBot = new Mock<IMoveStrategy>();
        var hardBot = new Mock<IMoveStrategy>();
        hardBot.SetupSequence(s => s.ChooseMove(game.Board, Stone.White))
            .Returns(TestBoards.At("A1"))
            .Returns(TestBoards.At("A2"))
            .Returns(TestBoards.At("A3"))
            .Returns(TestBoards.At("A4"));
        var controller = new GameController(game, easyBot.Object, hardBot.Object);
        controller.SetOpponent(OpponentKind.HardBot);
        //act
        foreach (var cell in TestBoards.Cells("D8 E8 F8 G8 H8"))
        {
            controller.PlayerMove(cell);
        }
        //assert
        Assert.AreEqual(GameStatus.BlackWon, controller.Status);
        hardBot.Verify(s => s.ChooseMove(game.Board, Stone.White), Times.Exactly(4));
    }

    //55. бот ходить одразу
    [TestMethod]
    public void SetOpponent_WhiteToMove_BotMovesAtOnce()
    {
        //arrange
        var game = new GomokuGame(15);
        var easyBot = new Mock<IMoveStrategy>();
        var hardBot = new Mock<IMoveStrategy>();
        easyBot.Setup(s => s.ChooseMove(game.Board, Stone.White)).Returns(TestBoards.At("A1"));
        var controller = new GameController(game, easyBot.Object, hardBot.Object);
        controller.PlayerMove(TestBoards.At("H8"));
        controller.SetOpponent(OpponentKind.EasyBot); //act
        //assert
        easyBot.Verify(s => s.ChooseMove(game.Board, Stone.White), Times.Once());
        Assert.AreEqual(new Move(TestBoards.At("A1"), Stone.White), controller.LastMove);
    }

    //56. гра двох людей
    [TestMethod]
    public void SetOpponent_Human_SwitchesToTwoPlayers()
    {
        //arrange
        var game = new GomokuGame(15);
        var easyBot = new Mock<IMoveStrategy>();
        var hardBot = new Mock<IMoveStrategy>();
        var controller = new GameController(game, easyBot.Object, hardBot.Object);
        controller.SetOpponent(OpponentKind.EasyBot);
        //act
        controller.SetOpponent(OpponentKind.Human);
        controller.PlayerMove(TestBoards.At("H8"));
        //assert
        Assert.AreEqual(Stone.White, controller.CurrentPlayer);
        easyBot.Verify(s => s.ChooseMove(It.IsAny<IReadOnlyBoard>(), It.IsAny<Stone>()), Times.Never());
    }

    //57. заміна стратегії посеред партії
    [TestMethod]
    public void SetOpponent_NewStrategyMidGame_OnlyNewStrategyIsUsed()
    {
        //arrange
        var game = new GomokuGame(15);
        var easyBot = new Mock<IMoveStrategy>();
        var hardBot = new Mock<IMoveStrategy>();
        easyBot.Setup(s => s.ChooseMove(game.Board, Stone.White)).Returns(TestBoards.At("A1"));
        hardBot.Setup(s => s.ChooseMove(game.Board, Stone.White)).Returns(TestBoards.At("A2"));
        var controller = new GameController(game, easyBot.Object, hardBot.Object);
        controller.SetOpponent(OpponentKind.EasyBot);
        controller.PlayerMove(TestBoards.At("H8"));
        //act
        controller.SetOpponent(OpponentKind.HardBot);
        controller.PlayerMove(TestBoards.At("H9"));
        //assert
        easyBot.Verify(s => s.ChooseMove(game.Board, Stone.White), Times.Once());
        hardBot.Verify(s => s.ChooseMove(game.Board, Stone.White), Times.Once());
        Assert.AreEqual(new Move(TestBoards.At("A2"), Stone.White), controller.LastMove);
    }

    //58. стратегія обрала зайняту точку
    [TestMethod]
    public void SetOpponent_StrategyPicksOccupiedCell_ThrowsInvalidOperation()
    {
        //arrange
        var game = new GomokuGame(15);
        var easyBot = new Mock<IMoveStrategy>();
        var hardBot = new Mock<IMoveStrategy>();
        hardBot.Setup(s => s.ChooseMove(game.Board, Stone.White)).Returns(TestBoards.At("H8"));
        var controller = new GameController(game, easyBot.Object, hardBot.Object);
        controller.PlayerMove(TestBoards.At("H8"));
        Action act = () => controller.SetOpponent(OpponentKind.HardBot); //act
        Assert.ThrowsExactly<InvalidOperationException>(act); //assert
    }

    //59. нова гра
    [TestMethod]
    public void NewGame_AfterMoves_ClearsBoardAndNotifies()
    {
        //arrange
        var game = new GomokuGame(15);
        var controller = new GameController(game, new Mock<IMoveStrategy>().Object, new Mock<IMoveStrategy>().Object);
        var observer = new Mock<IGameObserver>();
        using var subscription = controller.Attach(observer.Object);
        controller.PlayerMove(TestBoards.At("H8"));
        controller.NewGame(19); //act
        //assert
        observer.Verify(o => o.OnGameChanged(game, GameEventKind.NewGame), Times.Once());
        Assert.AreEqual(19, controller.Board.Size);
        Assert.HasCount(361, controller.Board.EmptyCells());
    }

    //60. підписка через контролер
    [TestMethod]
    public void Attach_ObserverViaController_ReceivesMoves()
    {
        //arrange
        var game = new GomokuGame(15);
        var controller = new GameController(game, new Mock<IMoveStrategy>().Object, new Mock<IMoveStrategy>().Object);
        var observer = new Mock<IGameObserver>();
        using var subscription = controller.Attach(observer.Object);
        controller.PlayerMove(TestBoards.At("H8")); //act
        observer.Verify(o => o.OnGameChanged(game, GameEventKind.MoveMade), Times.Once()); //assert
    }

    //61. можливість ходу через контролер
    [TestMethod]
    public void IsValidMove_FreeAndOccupiedCells_ReturnsWhetherAllowed()
    {
        //arrange
        var game = new GomokuGame(15);
        var controller = new GameController(game, new Mock<IMoveStrategy>().Object, new Mock<IMoveStrategy>().Object);
        controller.PlayerMove(TestBoards.At("H8"));
        //assert
        Assert.IsFalse(controller.IsValidMove(TestBoards.At("H8")));
        Assert.IsTrue(controller.IsValidMove(TestBoards.At("H9")));
    }

    //62. рахунок і виграшна лінія через контролер
    [TestMethod]
    public void PlayerMove_BlackWins_ControllerShowsScoreAndWinningLine()
    {
        //arrange
        var game = new GomokuGame(15);
        var controller = new GameController(game, new Mock<IMoveStrategy>().Object, new Mock<IMoveStrategy>().Object);
        //act
        foreach (var cell in TestBoards.Cells(TestBoards.BlackWinsInRow))
        {
            controller.PlayerMove(cell);
        }
        //assert
        Assert.AreEqual(1, controller.Score.BlackWins);
        Assert.AreEqual("D8 E8 F8 G8 H8", TestBoards.Format(controller.WinningLine));
    }
}
