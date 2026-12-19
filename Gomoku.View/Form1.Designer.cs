namespace Gomoku.View
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            pictureBoard = new PictureBox();
            labelStatus = new Label();
            labelLastMove = new Label();
            labelScoreTitle = new Label();
            labelScore = new Label();
            labelOpponent = new Label();
            comboOpponent = new ComboBox();
            labelBoardSize = new Label();
            numericBoardSize = new NumericUpDown();
            buttonNewGame = new Button();
            labelHint = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBoard).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericBoardSize).BeginInit();
            SuspendLayout();
            //
            // pictureBoard
            //
            pictureBoard.BackColor = Color.FromArgb(222, 184, 120);
            pictureBoard.Cursor = Cursors.Hand;
            pictureBoard.Location = new Point(12, 12);
            pictureBoard.Name = "pictureBoard";
            pictureBoard.Size = new Size(640, 640);
            pictureBoard.TabIndex = 0;
            pictureBoard.TabStop = false;
            pictureBoard.Paint += PictureBoard_Paint;
            pictureBoard.MouseClick += PictureBoard_MouseClick;
            pictureBoard.MouseLeave += PictureBoard_MouseLeave;
            pictureBoard.MouseMove += PictureBoard_MouseMove;
            //
            // labelStatus
            //
            labelStatus.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            labelStatus.Location = new Point(668, 12);
            labelStatus.Name = "labelStatus";
            labelStatus.Size = new Size(220, 32);
            labelStatus.TabIndex = 1;
            labelStatus.Text = "Хід: чорні";
            //
            // labelLastMove
            //
            labelLastMove.Location = new Point(668, 48);
            labelLastMove.Name = "labelLastMove";
            labelLastMove.Size = new Size(220, 40);
            labelLastMove.TabIndex = 2;
            labelLastMove.Text = "Ходів ще не було";
            //
            // labelScoreTitle
            //
            labelScoreTitle.AutoSize = true;
            labelScoreTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            labelScoreTitle.Location = new Point(668, 100);
            labelScoreTitle.Name = "labelScoreTitle";
            labelScoreTitle.Size = new Size(57, 15);
            labelScoreTitle.TabIndex = 3;
            labelScoreTitle.Text = "Рахунок";
            //
            // labelScore
            //
            labelScore.Location = new Point(668, 122);
            labelScore.Name = "labelScore";
            labelScore.Size = new Size(220, 60);
            labelScore.TabIndex = 4;
            labelScore.Text = "Чорні: 0";
            //
            // labelOpponent
            //
            labelOpponent.AutoSize = true;
            labelOpponent.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            labelOpponent.Location = new Point(668, 200);
            labelOpponent.Name = "labelOpponent";
            labelOpponent.Size = new Size(64, 15);
            labelOpponent.TabIndex = 5;
            labelOpponent.Text = "Суперник";
            //
            // comboOpponent
            //
            comboOpponent.DropDownStyle = ComboBoxStyle.DropDownList;
            comboOpponent.FormattingEnabled = true;
            comboOpponent.Location = new Point(668, 222);
            comboOpponent.Name = "comboOpponent";
            comboOpponent.Size = new Size(220, 23);
            comboOpponent.TabIndex = 6;
            comboOpponent.SelectionChangeCommitted += ComboOpponent_SelectionChangeCommitted;
            comboOpponent.Format += ComboOpponent_Format;
            //
            // labelBoardSize
            //
            labelBoardSize.AutoSize = true;
            labelBoardSize.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            labelBoardSize.Location = new Point(668, 262);
            labelBoardSize.Name = "labelBoardSize";
            labelBoardSize.Size = new Size(89, 15);
            labelBoardSize.TabIndex = 7;
            labelBoardSize.Text = "Розмір дошки";
            //
            // numericBoardSize
            //
            numericBoardSize.Location = new Point(668, 284);
            numericBoardSize.Maximum = new decimal(new int[] { 19, 0, 0, 0 });
            numericBoardSize.Minimum = new decimal(new int[] { 5, 0, 0, 0 });
            numericBoardSize.Name = "numericBoardSize";
            numericBoardSize.Size = new Size(80, 23);
            numericBoardSize.TabIndex = 8;
            numericBoardSize.Value = new decimal(new int[] { 15, 0, 0, 0 });
            //
            // buttonNewGame
            //
            buttonNewGame.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            buttonNewGame.Location = new Point(668, 326);
            buttonNewGame.Name = "buttonNewGame";
            buttonNewGame.Size = new Size(220, 40);
            buttonNewGame.TabIndex = 9;
            buttonNewGame.Text = "Нова гра";
            buttonNewGame.UseVisualStyleBackColor = true;
            buttonNewGame.Click += ButtonNewGame_Click;
            //
            // labelHint
            //
            labelHint.ForeColor = SystemColors.GrayText;
            labelHint.Location = new Point(668, 582);
            labelHint.Name = "labelHint";
            labelHint.Size = new Size(220, 70);
            labelHint.TabIndex = 10;
            labelHint.Text = "Клацніть на перетин ліній, щоб поставити камінь. Новий розмір дошки діє з наступної гри.";
            //
            // Form1
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(900, 664);
            Controls.Add(labelHint);
            Controls.Add(buttonNewGame);
            Controls.Add(numericBoardSize);
            Controls.Add(labelBoardSize);
            Controls.Add(comboOpponent);
            Controls.Add(labelOpponent);
            Controls.Add(labelScore);
            Controls.Add(labelScoreTitle);
            Controls.Add(labelLastMove);
            Controls.Add(labelStatus);
            Controls.Add(pictureBoard);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "П'ять в ряд";
            ((System.ComponentModel.ISupportInitialize)pictureBoard).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericBoardSize).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBoard;
        private Label labelStatus;
        private Label labelLastMove;
        private Label labelScoreTitle;
        private Label labelScore;
        private Label labelOpponent;
        private ComboBox comboOpponent;
        private Label labelBoardSize;
        private NumericUpDown numericBoardSize;
        private Button buttonNewGame;
        private Label labelHint;
    }
}
