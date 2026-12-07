using System;
using System.Drawing;
using System.Windows.Forms;

namespace GameClientServerP10
{
    // логический сервер игры (эмуляция Server)
    public class GameServer
    {
        private const int Size = 3;
        private string[,] grid = new string[Size, Size];
        private int movesCount = 0;
        private Random random = new Random();

        public void ResetServer()
        {
            movesCount = 0;
            for (int r = 0; r < Size; r++)
                for (int c = 0; c < Size; c++)
                    grid[r, c] = "";
        }

        public bool ProcessPlayerMove(int r, int c)
        {
            if (grid[r, c] != "") return false;
            grid[r, c] = "X";
            movesCount++;
            return true;
        }

        public Tuple<int, int> GenerateCpuMove()
        {
            if (movesCount >= 9) return null;

            while (true)
            {
                int r = random.Next(0, Size);
                int c = random.Next(0, Size);
                if (grid[r, c] == "")
                {
                    grid[r, c] = "O";
                    movesCount++;
                    return new Tuple<int, int>(r, c);
                }
            }
        }

        public string CheckGameState()
        {
            for (int i = 0; i < Size; i++)
            {
                if (grid[i, 0] != "" && grid[i, 0] == grid[i, 1] && grid[i, 1] == grid[i, 2]) return grid[i, 0];
                if (grid[0, i] != "" && grid[0, i] == grid[1, i] && grid[1, i] == grid[2, i]) return grid[0, i];
            }
            if (grid[0, 0] != "" && grid[0, 0] == grid[1, 1] && grid[1, 1] == grid[2, 2]) return grid[0, 0];
            if (grid[0, 2] != "" && grid[0, 2] == grid[1, 1] && grid[1, 1] == grid[2, 0]) return grid[0, 2];

            if (movesCount >= 9) return "Ничья";
            return "Играем";
        }
    }

    //интерфейс Client
    public partial class Form1 : Form
    {
        private const int BoardSize = 3;
        private Button[,] buttons = new Button[BoardSize, BoardSize];
        private Label lblStatus;
        private bool isPlayerTurn = true;

        // клиент хранит прямую ссылку на выделенный Сервер
        private GameServer serverInstance = new GameServer();

        public Form1()
        {
            this.Text = "клиент-серверная игра ";
            this.Size = new Size(340, 440);
            this.BackColor = Color.FromArgb(34, 34, 34);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            InitializeGameInterface();
            GenerateField();
            SendRestartRequest();
        }

        private void InitializeGameInterface()
        {
            lblStatus = new Label();
            lblStatus.Text = "подключено к серверу. ваш ход";
            lblStatus.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblStatus.ForeColor = Color.White;
            lblStatus.Location = new Point(20, 20);
            lblStatus.Size = new Size(200, 30);
            this.Controls.Add(lblStatus);

            Button btnNewGame = new Button();
            btnNewGame.Text = "перезапустить";
            btnNewGame.Font = new Font("Segoe UI", 8, FontStyle.Regular);
            btnNewGame.BackColor = Color.FromArgb(68, 64, 68);
            btnNewGame.ForeColor = Color.White;
            btnNewGame.FlatStyle = FlatStyle.Flat;
            btnNewGame.Location = new Point(220, 18);
            btnNewGame.Size = new Size(90, 26);
            btnNewGame.Click += (s, e) => SendRestartRequest();
            this.Controls.Add(btnNewGame);
        }

        private void GenerateField()
        {
            int cellSize = 80;
            int spacing = 10;
            int startX = 25;
            int startY = 70;

            for (int r = 0; r < BoardSize; r++)
            {
                for (int c = 0; c < BoardSize; c++)
                {
                    Button btn = new Button();
                    btn.Size = new Size(cellSize, cellSize);
                    btn.Location = new Point(startX + c * (cellSize + spacing), startY + r * (cellSize + spacing));
                    btn.FlatStyle = FlatStyle.Flat;
                    btn.FlatAppearance.BorderSize = 1;
                    btn.FlatAppearance.BorderColor = Color.FromArgb(60, 60, 60);
                    btn.Font = new Font("Segoe UI", 24, FontStyle.Bold);
                    btn.BackColor = Color.FromArgb(45, 45, 45);
                    btn.ForeColor = Color.White;

                    btn.Tag = new Tuple<int, int>(r, c);
                    btn.Click += Button_Click;

                    buttons[r, c] = btn;
                    this.Controls.Add(btn);
                }
            }
        }

        private void SendRestartRequest()
        {
            serverInstance.ResetServer(); //запрос на очистку сервера
            isPlayerTurn = true;
            lblStatus.Text = "Ваш ход (Х)";

            for (int r = 0; r < BoardSize; r++)
            {
                for (int c = 0; c < BoardSize; c++)
                {
                    buttons[r, c].Text = "";
                    buttons[r, c].BackColor = Color.FromArgb(45, 45, 45);
                }
            }
        }

        private void Button_Click(object sender, EventArgs e)
        {
            if (!isPlayerTurn) return;

            Button clickedButton = (Button)sender;
            var coordinates = (Tuple<int, int>)clickedButton.Tag;
            int row = coordinates.Item1;
            int col = coordinates.Item2;

            //запрос клиента: "хочу сходить сюда"
            bool isAccepted = serverInstance.ProcessPlayerMove(row, col);
            if (!isAccepted) return;

            clickedButton.Text = "X";
            clickedButton.ForeColor = Color.DodgerBlue;

            if (CheckServerGameState()) return;

            isPlayerTurn = false;
            lblStatus.Text = "Сервер думает...";

            Timer networkDelayTimer = new Timer();
            networkDelayTimer.Interval = 300; //задержка сети
            networkDelayTimer.Tick += (s, ev) =>
            {
                networkDelayTimer.Stop();

                // просим у сервера ход ии
                var cpuMove = serverInstance.GenerateCpuMove();
                if (cpuMove != null)
                {
                    buttons[cpuMove.Item1, cpuMove.Item2].Text = "O";
                    buttons[cpuMove.Item1, cpuMove.Item2].ForeColor = Color.Tomato;
                }

                isPlayerTurn = true;
                lblStatus.Text = "Ваш ход (Х)";
                CheckServerGameState();
            };
            networkDelayTimer.Start();
        }

        private bool CheckServerGameState()
        {
            string state = serverInstance.CheckGameState(); // запрашиваем статус у сервера

            if (state == "X")
            {
                MessageBox.Show("Победа! Сервер подтвердил ваш выигрыш.", "Клиент");
                SendRestartRequest();
                return true;
            }
            if (state == "O")
            {
                MessageBox.Show("Поражение! Сервер зарегистрировал победу ИИ.", "Клиент");
                SendRestartRequest();
                return true;
            }
            if (state == "Ничья")
            {
                MessageBox.Show("Ничья на сервере!", "Клиент");
                SendRestartRequest();
                return true;
            }
            return false;
        }
    }
}
