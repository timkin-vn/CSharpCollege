using FifteenGame.Common.BusinessModels;
using FifteenGame.Common.Contracts.Services;
using FifteenGame.Common.Definitions;
using FifteenGame.Common.Infrastructure;
using Ninject;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;

namespace FifteenGame.Wpf.ViewModels
{
    public class MainWindowViewModel : ViewModelBase
    {
        private readonly IGameService _service = NinjectKernel.Instance.Get<IGameService>();
        private readonly Random _random = new Random();

        private GameModel _model;
        private UserModel _user;

        private bool _isGameOver;
        private bool _isBotThinking;
        private int _playerWins;
        private int _botWins;
        private int _draws;
        private int _difficultyIndex = 1;
        private string _statusMessage = "Ваш ход (X)";

        private static readonly int[][] WinLines =
        {
            new[] { 0, 1, 2 },
            new[] { 3, 4, 5 },
            new[] { 6, 7, 8 },
            new[] { 0, 3, 6 },
            new[] { 1, 4, 7 },
            new[] { 2, 5, 8 },
            new[] { 0, 4, 8 },
            new[] { 2, 4, 6 }
        };

        public ObservableCollection<CellViewModel> Cells { get; } = new ObservableCollection<CellViewModel>();

        public string UserName => _user?.Name ?? "<нет>";

        public string StatusMessage
        {
            get => _statusMessage;
            set { _statusMessage = value; OnPropertyChanged(nameof(StatusMessage)); }
        }

        public string StatusColor
        {
            get
            {
                if (StatusMessage.Contains("победили")) return "#34D399";
                if (StatusMessage.Contains("Бот")) return "#FB7185";
                if (StatusMessage.Contains("Ничья")) return "#FBBF24";
                return "#38BDF8";
            }
        }

        public int PlayerWins
        {
            get => _playerWins;
            set { _playerWins = value; OnPropertyChanged(nameof(PlayerWins)); }
        }

        public int BotWins
        {
            get => _botWins;
            set { _botWins = value; OnPropertyChanged(nameof(BotWins)); }
        }

        public int Draws
        {
            get => _draws;
            set { _draws = value; OnPropertyChanged(nameof(Draws)); }
        }

        public int DifficultyIndex
        {
            get => _difficultyIndex;
            set { _difficultyIndex = value; OnPropertyChanged(nameof(DifficultyIndex)); }
        }

        public MainWindowViewModel()
        {
            for (int i = 0; i < 9; i++)
            {
                Cells.Add(new CellViewModel
                {
                    Index = i,
                    Row = i / 3,
                    Column = i % 3
                });
            }
        }

        public void CommitUser(UserModel user)
        {
            _user = user;
            OnPropertyChanged(nameof(UserName));

            _model = _service.GetByUserId(_user.Id);
            SyncBoardFromModel();
        }

        public void Initialize()
        {
            NewGame(botStarts: false);
        }

        public async void NewGame(bool botStarts = false)
        {
            _isGameOver = false;
            _isBotThinking = false;

            if (_user != null)
            {
                if (_model != null && _model.Id > 0)
                {
                    _service.RemoveGame(_model.Id);
                }
                _model = _service.StartNewGame(_user.Id);
            }

            foreach (var cell in Cells)
            {
                cell.Symbol = "";
                cell.IsWinningCell = false;
            }

            if (botStarts)
            {
                StatusMessage = "Бот ходит первым...";
                OnPropertyChanged(nameof(StatusColor));
                await MakeBotMoveAsync();
            }
            else
            {
                StatusMessage = "Ваш ход (X)";
                OnPropertyChanged(nameof(StatusColor));
            }
        }

        public void ResetScore()
        {
            PlayerWins = 0;
            BotWins = 0;
            Draws = 0;
            NewGame(false);
        }

        public async void MakePlayerMove(CellViewModel cell)
        {
            if (_isGameOver || _isBotThinking || cell == null || !cell.IsEmpty)
            {
                return;
            }

            cell.Symbol = "X";
            if (_model != null)
            {
                _model = _service.MakeMove(_model.Id, cell.Row, cell.Column, Constants.PlayerCellValue);
            }

            if (CheckGameEnd("X"))
            {
                return;
            }

            await MakeBotMoveAsync();
        }

        private async Task MakeBotMoveAsync()
        {
            _isBotThinking = true;
            StatusMessage = "Бот думает (O)...";
            OnPropertyChanged(nameof(StatusColor));

            await Task.Delay(250);

            if (_isGameOver)
            {
                _isBotThinking = false;
                return;
            }

            int moveIndex = ChooseBotMove();
            if (moveIndex >= 0)
            {
                var targetCell = Cells[moveIndex];
                targetCell.Symbol = "O";

                if (_model != null)
                {
                    _model = _service.MakeMove(_model.Id, targetCell.Row, targetCell.Column, Constants.BotCellValue);
                }
            }

            _isBotThinking = false;

            if (!CheckGameEnd("O"))
            {
                StatusMessage = "Ваш ход (X)";
                OnPropertyChanged(nameof(StatusColor));
            }
        }

        private void SyncBoardFromModel()
        {
            if (_model == null) return;

            _isGameOver = false;
            for (int r = 0; r < Constants.RowCount; r++)
            {
                for (int c = 0; c < Constants.ColumnCount; c++)
                {
                    int idx = r * 3 + c;
                    int val = _model[r, c];
                    Cells[idx].IsWinningCell = false;
                    Cells[idx].Symbol = val == Constants.PlayerCellValue ? "X"
                                      : val == Constants.BotCellValue ? "O"
                                      : "";
                }
            }

            StatusMessage = "Ваш ход (X)";
            OnPropertyChanged(nameof(StatusColor));
        }

        private bool CheckGameEnd(string lastSymbol)
        {
            string[] board = Cells.Select(c => c.Symbol).ToArray();

            foreach (var line in WinLines)
            {
                int a = line[0], b = line[1], c = line[2];
                if (!string.IsNullOrEmpty(board[a]) &&
                    board[a] == board[b] &&
                    board[a] == board[c])
                {
                    _isGameOver = true;
                    Cells[a].IsWinningCell = true;
                    Cells[b].IsWinningCell = true;
                    Cells[c].IsWinningCell = true;

                    if (lastSymbol == "X")
                    {
                        PlayerWins++;
                        StatusMessage = "Вы победили!";
                    }
                    else
                    {
                        BotWins++;
                        StatusMessage = "Бот победил!";
                    }
                    OnPropertyChanged(nameof(StatusColor));
                    return true;
                }
            }

            if (board.All(s => !string.IsNullOrEmpty(s)))
            {
                _isGameOver = true;
                Draws++;
                StatusMessage = "Ничья!";
                OnPropertyChanged(nameof(StatusColor));
                return true;
            }

            return false;
        }

        private int ChooseBotMove()
        {
            string[] board = Cells.Select(c => c.Symbol).ToArray();
            var emptyIndices = Enumerable.Range(0, 9).Where(i => string.IsNullOrEmpty(board[i])).ToList();
            if (!emptyIndices.Any()) return -1;

            if (_difficultyIndex == 0 && _random.NextDouble() < 0.75)
            {
                return emptyIndices[_random.Next(emptyIndices.Count)];
            }

            if (_difficultyIndex == 1)
            {
                foreach (int i in emptyIndices)
                {
                    board[i] = "O";
                    bool win = EvaluateWinner(board) == "O";
                    board[i] = "";
                    if (win) return i;
                }

                foreach (int i in emptyIndices)
                {
                    board[i] = "X";
                    bool block = EvaluateWinner(board) == "X";
                    board[i] = "";
                    if (block) return i;
                }

                if (emptyIndices.Contains(4) && _random.NextDouble() < 0.7)
                    return 4;

                return emptyIndices[_random.Next(emptyIndices.Count)];
            }

            if (emptyIndices.Count == 9)
            {
                int[] bestStarts = { 0, 2, 4, 6, 8 };
                return bestStarts[_random.Next(bestStarts.Length)];
            }

            int bestScore = int.MinValue;
            int bestMove = emptyIndices[0];

            foreach (int i in emptyIndices)
            {
                board[i] = "O";
                int score = Minimax(board, 0, false);
                board[i] = "";

                if (score > bestScore)
                {
                    bestScore = score;
                    bestMove = i;
                }
            }

            return bestMove;
        }

        private int Minimax(string[] board, int depth, bool isMaximizing)
        {
            string winner = EvaluateWinner(board);
            if (winner == "O") return 10 - depth;
            if (winner == "X") return depth - 10;
            if (board.All(s => !string.IsNullOrEmpty(s))) return 0;
            if (isMaximizing)
            {
                int best = int.MinValue;
                for (int i = 0; i < 9; i++)
                {
                    if (string.IsNullOrEmpty(board[i]))
                    {
                        board[i] = "O";
                        best = Math.Max(best, Minimax(board, depth + 1, false));
                        board[i] = "";
                    }
                }
                return best;
            }
            else
            {
                int best = int.MaxValue;
                for (int i = 0; i < 9; i++)
                {
                    if (string.IsNullOrEmpty(board[i]))
                    {
                        board[i] = "X";
                        best = Math.Min(best, Minimax(board, depth + 1, true));
                        board[i] = "";
                    }
                }
                return best;
            }
        }
        private string EvaluateWinner(string[] board)
        {
            foreach (var line in WinLines)
            {
                int a = line[0], b = line[1], c = line[2];
                if (!string.IsNullOrEmpty(board[a]) &&
                board[a] == board[b] &&
                board[a] == board[c])
                {
                    return board[a];
                }
            }
            return null;
        }
    }
}