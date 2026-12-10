using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using GraphEditor.Game;

namespace GraphEditor
{
    public partial class GraphEditorForm : Form
    {
        private const int CellGap = 9;
        private const int MaximumBoardSide = 520;

        private readonly SignalGameService _gameService = new SignalGameService();
        private SignalGameModel _game;

        private static readonly Color InactiveCellColor = Color.FromArgb(27, 39, 59);
        private static readonly Color ActiveCellColor = Color.FromArgb(48, 211, 176);
        private static readonly Color CellBorderColor = Color.FromArgb(76, 101, 129);
        private static readonly Color RelayColor = Color.FromArgb(255, 195, 79);

        public GraphEditorForm()
        {
            InitializeComponent();
            StartNewGame();
        }

        private void StartNewGame()
        {
            _game = _gameService.CreateNewGame();
            UpdateGameStatus();
            gameBoardPanel.Invalidate();
        }

        private void NewGameButton_Click(object sender, System.EventArgs e)
        {
            StartNewGame();
        }

        private void GameBoardPanel_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            Rectangle boardBounds;
            int cellSize;
            GetBoardGeometry(gameBoardPanel.ClientSize, out boardBounds, out cellSize);

            using (var inactiveBrush = new SolidBrush(InactiveCellColor))
            using (var activeBrush = new SolidBrush(ActiveCellColor))
            using (var borderPen = new Pen(CellBorderColor, 1.5f))
            using (var relayBorderPen = new Pen(RelayColor, 2f))
            using (var indicatorBrush = new SolidBrush(Color.FromArgb(20, 91, 83)))
            using (var relayMarkerBrush = new SolidBrush(RelayColor))
            {
                for (int row = 0; row < SignalGameModel.BoardSize; row++)
                {
                    for (int column = 0; column < SignalGameModel.BoardSize; column++)
                    {
                        Rectangle cellBounds = GetCellBounds(boardBounds, cellSize, row, column);
                        bool isLit = _game != null && _game.IsLit(row, column);
                        bool isRelay = SignalGameService.IsRelayCell(row, column);

                        e.Graphics.FillRectangle(isLit ? activeBrush : inactiveBrush, cellBounds);
                        e.Graphics.DrawRectangle(isRelay ? relayBorderPen : borderPen, cellBounds);

                        if (isLit)
                        {
                            int indicatorSize = Math.Max(8, cellSize / 6);
                            int indicatorX = cellBounds.Left + (cellSize - indicatorSize) / 2;
                            int indicatorY = cellBounds.Top + (cellSize - indicatorSize) / 2;
                            e.Graphics.FillEllipse(indicatorBrush, indicatorX, indicatorY, indicatorSize, indicatorSize);
                        }

                        if (isRelay)
                        {
                            int markerSize = Math.Max(7, cellSize / 9);
                            int markerCenterX = cellBounds.Right - markerSize;
                            int markerCenterY = cellBounds.Top + markerSize;
                            var marker = new[]
                            {
                                new Point(markerCenterX, markerCenterY - markerSize),
                                new Point(markerCenterX + markerSize, markerCenterY),
                                new Point(markerCenterX, markerCenterY + markerSize),
                                new Point(markerCenterX - markerSize, markerCenterY),
                            };
                            e.Graphics.FillPolygon(relayMarkerBrush, marker);
                        }
                    }
                }
            }
        }

        private void GameBoardPanel_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left || _game == null || _game.IsFinished)
            {
                return;
            }

            Rectangle boardBounds;
            int cellSize;
            GetBoardGeometry(gameBoardPanel.ClientSize, out boardBounds, out cellSize);

            int pitch = cellSize + CellGap;
            int offsetX = e.X - boardBounds.Left - CellGap;
            int offsetY = e.Y - boardBounds.Top - CellGap;

            if (offsetX < 0 || offsetY < 0)
            {
                return;
            }

            int column = offsetX / pitch;
            int row = offsetY / pitch;

            if (row >= SignalGameModel.BoardSize || column >= SignalGameModel.BoardSize ||
                offsetX % pitch >= cellSize || offsetY % pitch >= cellSize)
            {
                return;
            }

            if (_gameService.MakeMove(_game, row, column))
            {
                UpdateGameStatus();
                gameBoardPanel.Invalidate();
            }
        }

        private void UpdateGameStatus()
        {
            if (_game == null)
            {
                return;
            }

            int remainingMoves = _game.MoveLimit - _game.MovesUsed;
            moveCountLabel.Text = string.Format("Осталось ходов: {0}", remainingMoves);

            if (_game.IsWon)
            {
                statusLabel.Text = "Сигнал восстановлен! Вы победили.";
                statusLabel.ForeColor = Color.FromArgb(68, 220, 174);
            }
            else if (_game.IsLost)
            {
                statusLabel.Text = "Ходы закончились. Начните новую игру.";
                statusLabel.ForeColor = Color.FromArgb(255, 142, 128);
            }
            else
            {
                statusLabel.Text = "Погасите все клетки, нажимая на поле.";
                statusLabel.ForeColor = Color.FromArgb(226, 233, 242);
            }
        }

        private static void GetBoardGeometry(Size panelSize, out Rectangle boardBounds, out int cellSize)
        {
            int availableSide = System.Math.Max(0, System.Math.Min(panelSize.Width - 48, panelSize.Height - 48));
            int maximumCellSize = (MaximumBoardSide - CellGap * (SignalGameModel.BoardSize + 1)) / SignalGameModel.BoardSize;
            cellSize = System.Math.Max(1, System.Math.Min(maximumCellSize,
                (availableSide - CellGap * (SignalGameModel.BoardSize + 1)) / SignalGameModel.BoardSize));

            int boardSide = cellSize * SignalGameModel.BoardSize + CellGap * (SignalGameModel.BoardSize + 1);
            boardBounds = new Rectangle(
                (panelSize.Width - boardSide) / 2,
                (panelSize.Height - boardSide) / 2,
                boardSide,
                boardSide);
        }

        private static Rectangle GetCellBounds(Rectangle boardBounds, int cellSize, int row, int column)
        {
            int pitch = cellSize + CellGap;
            return new Rectangle(
                boardBounds.Left + CellGap + column * pitch,
                boardBounds.Top + CellGap + row * pitch,
                cellSize,
                cellSize);
        }
    }
}
