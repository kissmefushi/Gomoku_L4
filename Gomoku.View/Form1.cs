using Gomoku.Controller;
using Gomoku.Model;

namespace Gomoku.View;

public partial class Form1 : Form, IGameObserver
{
    private readonly GameController _controller;
    private readonly IDisposable _subscription;
    private Cell? _hoverCell;

    public Form1()
    {
        InitializeComponent();
        _controller = GameController.Create((int)numericBoardSize.Value);
        _subscription = _controller.Attach(this);
        comboOpponent.DataSource = Enum.GetValues<OpponentKind>();
        RefreshView();
    }

    public void OnGameChanged(GomokuGame game, GameEventKind kind) => RefreshView();

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        _subscription.Dispose();
        base.OnFormClosed(e);
    }

    private BoardLayout CurrentLayout() => new(pictureBoard.ClientSize, _controller.Board.Size);

    private void RefreshView()
    {
        labelStatus.Text = GameText.Status(_controller.Status, _controller.CurrentPlayer);
        labelLastMove.Text = GameText.LastMove(_controller.LastMove);
        labelScore.Text = GameText.Score(_controller.Score);
        pictureBoard.Invalidate();
    }

    private void PictureBoard_Paint(object? sender, PaintEventArgs e) =>
        BoardRenderer.Draw(e.Graphics, CurrentLayout(), _controller, _hoverCell);

    private void PictureBoard_MouseClick(object? sender, MouseEventArgs e)
    {
        if (CurrentLayout().CellAt(e.Location) is { } cell)
        {
            _controller.PlayerMove(cell);
        }
    }

    private void PictureBoard_MouseMove(object? sender, MouseEventArgs e)
    {
        _hoverCell = CurrentLayout().CellAt(e.Location);
        pictureBoard.Invalidate();
    }

    private void PictureBoard_MouseLeave(object? sender, EventArgs e)
    {
        _hoverCell = null;
        pictureBoard.Invalidate();
    }

    private void ComboOpponent_Format(object? sender, ListControlConvertEventArgs e) =>
        e.Value = GameText.OpponentName((OpponentKind)e.ListItem!);

    private void ComboOpponent_SelectionChangeCommitted(object? sender, EventArgs e) =>
        _controller.SetOpponent((OpponentKind)comboOpponent.SelectedItem!);

    private void ButtonNewGame_Click(object? sender, EventArgs e) =>
        _controller.NewGame((int)numericBoardSize.Value);
}
