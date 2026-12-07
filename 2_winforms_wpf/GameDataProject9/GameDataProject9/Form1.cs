using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using System.Xml;

namespace GameDataProject9
{
    public partial class Form1 : Form
    {
        private const int BoardSize = 3;
        private Button[,] buttons = new Button[BoardSize, BoardSize];
        private string[,] grid = new string[BoardSize, BoardSize];
        private int movesCount = 0;
        private Label lblStatus;
        private TextBox txtPlayerName;
        private bool isPlayerTurn = true;
        private Random random = new Random();

        // путь к файлу базы данных
        private string dbPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "GameHistoryDB.xml");

        public Form1()
        {
            this.Text = "Веб-игра: Крестики-Нолики с БД (Проект 9)";
            this.Size = new Size(340, 520);
            this.BackColor = Color.FromArgb(34, 34, 34);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            InitializeGameInterface();
            GenerateField();
            StartNewGame();
            InitializeXmlDatabase(); //создаем файл базы при старте
        }

        private void InitializeXmlDatabase()
        {
            if (!File.Exists(dbPath))
            {
                XmlDocument doc = new XmlDocument();
                XmlElement root = doc.CreateElement("History");
                doc.AppendChild(root);
                doc.Save(dbPath);
            }
        }

        private void InitializeGameInterface()
        {
            lblStatus = new Label();
            lblStatus.Text = "Ваш ход (Х)";
            lblStatus.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            lblStatus.ForeColor = Color.White;
            lblStatus.Location = new Point(20, 20);
            lblStatus.Size = new Size(150, 30);
            this.Controls.Add(lblStatus);

            Button btnNewGame = new Button();
            btnNewGame.Text = "Новая игра";
            btnNewGame.Font = new Font("Segoe UI", 9, FontStyle.Regular);
            btnNewGame.BackColor = Color.FromArgb(68, 64, 68);
            btnNewGame.ForeColor = Color.White;
            btnNewGame.FlatStyle = FlatStyle.Flat;
            btnNewGame.Location = new Point(185, 18);
            btnNewGame.Size = new Size(120, 30);
            btnNewGame.Click += (s, e) => StartNewGame();
            this.Controls.Add(btnNewGame);

            txtPlayerName = new TextBox();
            txtPlayerName.Text = "Игрок";
            txtPlayerName.Font = new Font("Segoe UI", 10);
            txtPlayerName.BackColor = Color.FromArgb(45, 45, 45);
            txtPlayerName.ForeColor = Color.White;
            txtPlayerName.BorderStyle = BorderStyle.FixedSingle;
            txtPlayerName.Location = new Point(25, 430);
            txtPlayerName.Size = new Size(140, 30);
            this.Controls.Add(txtPlayerName);

            Button btnHistory = new Button();
            btnHistory.Text = "История игр";
            btnHistory.Font = new Font("Segoe UI", 9, FontStyle.Regular);
            btnHistory.BackColor = Color.FromArgb(68, 64, 68);
            btnHistory.ForeColor = Color.White;
            btnHistory.FlatStyle = FlatStyle.Flat;
            btnHistory.Location = new Point(185, 428);
            btnHistory.Size = new Size(120, 30);
            btnHistory.Click += BtnHistory_Click;
            this.Controls.Add(btnHistory);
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

                    btn.Tag = new Tuple<int, int>(r, c);
                    btn.Click += Button_Click;

                    buttons[r, c] = btn;
                    this.Controls.Add(btn);
                }
            }
        }

        private void StartNewGame()
        {
            movesCount = 0;
            isPlayerTurn = true;
            lblStatus.Text = "Ваш ход (Х)";

            for (int r = 0; r < BoardSize; r++)
            {
                for (int c = 0; c < BoardSize; c++)
                {
                    grid[r, c] = "";
                    buttons[r, c].Text = "";
                    buttons[r, c].BackColor = Color.FromArgb(45, 45, 45);
                    buttons[r, c].ForeColor = Color.White;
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

            if (grid[row, col] != "") return;

            MakeMove(row, col, "X", Color.DodgerBlue);

            if (CheckGameEnd()) return;

            isPlayerTurn = false;
            lblStatus.Text = "Думает ИИ...";

            Timer cpuTimer = new Timer();
            cpuTimer.Interval = 400;
            cpuTimer.Tick += (s, ev) =>
            {
                cpuTimer.Stop();
                CpuMove();
                isPlayerTurn = true;
                lblStatus.Text = "Ваш ход (Х)";
                CheckGameEnd();
            };
            cpuTimer.Start();
        }

        private void MakeMove(int r, int c, string symbol, Color color)
        {
            grid[r, c] = symbol;
            buttons[r, c].Text = symbol;
            buttons[r, c].ForeColor = color;
            movesCount++;
        }

        private void CpuMove()
        {
            for (int r = 0; r < BoardSize; r++)
            {
                for (int c = 0; c < BoardSize; c++)
                {
                    if (grid[r, c] == "")
                    {
                        grid[r, c] = "O";
                        if (CheckWinCondition("O"))
                        {
                            MakeMove(r, c, "O", Color.Tomato);
                            return;
                        }
                        grid[r, c] = "";
                    }
                }
            }

            for (int r = 0; r < BoardSize; r++)
            {
                for (int c = 0; c < BoardSize; c++)
                {
                    if (grid[r, c] == "")
                    {
                        grid[r, c] = "X";
                        if (CheckWinCondition("X"))
                        {
                            MakeMove(r, c, "O", Color.Tomato);
                            return;
                        }
                        grid[r, c] = "";
                    }
                }
            }

            while (true)
            {
                int r = random.Next(0, BoardSize);
                int c = random.Next(0, BoardSize);
                if (grid[r, c] == "")
                {
                    MakeMove(r, c, "O", Color.Tomato);
                    break;
                }
            }
        }

        private bool CheckGameEnd()
        {
            if (CheckWinCondition("X"))
            {
                HighlightWin("X");
                SaveResultToDatabase("Победа");
                MessageBox.Show("Поздравляем! Вы обыграли ИИ!", "Победа!");
                StartNewGame();
                return true;
            }
            if (CheckWinCondition("O"))
            {
                HighlightWin("O");
                SaveResultToDatabase("Поражение");
                MessageBox.Show("ИИ оказался сильнее. Попробуйте еще раз!", "Поражение");
                StartNewGame();
                return true;
            }
            if (movesCount >= 9)
            {
                SaveResultToDatabase("Ничья");
                MessageBox.Show("Ничья! На поле не осталось свободных клеток.", "Конец игры");
                StartNewGame();
                return true;
            }
            return false;
        }

        private bool CheckWinCondition(string s)
        {
            for (int i = 0; i < BoardSize; i++)
            {
                if (grid[i, 0] == s && grid[i, 1] == s && grid[i, 2] == s) return true;
                if (grid[0, i] == s && grid[1, i] == s && grid[2, i] == s) return true;
            }
            if (grid[0, 0] == s && grid[1, 1] == s && grid[2, 2] == s) return true;
            if (grid[0, 2] == s && grid[1, 1] == s && grid[2, 0] == s) return true;
            return false;
        }

        private void HighlightWin(string s)
        {
            for (int i = 0; i < BoardSize; i++)
            {
                if (grid[i, 0] == s && grid[i, 1] == s && grid[i, 2] == s)
                {
                    buttons[i, 0].BackColor = buttons[i, 1].BackColor = buttons[i, 2].BackColor = Color.DarkGreen;
                }
                if (grid[0, i] == s && grid[1, i] == s && grid[2, i] == s)
                {
                    buttons[0, i].BackColor = buttons[1, i].BackColor = buttons[2, i].BackColor = Color.DarkGreen;
                }
            }
            if (grid[0, 0] == s && grid[1, 1] == s && grid[2, 2] == s)
            {
                buttons[0, 0].BackColor = buttons[1, 1].BackColor = buttons[2, 2].BackColor = Color.DarkGreen;
            }
            if (grid[0, 2] == s && grid[1, 1] == s && grid[2, 0] == s)
            {
                buttons[0, 2].BackColor = buttons[1, 1].BackColor = buttons[2, 0].BackColor = Color.DarkGreen;
            }
        }
        //сохранение в базу данных
        private void SaveResultToDatabase(string result)
        {
            try
            {
                string name = string.IsNullOrWhiteSpace(txtPlayerName.Text) ? "Игрок" : txtPlayerName.Text;
                XmlDocument doc = new XmlDocument();
                doc.Load(dbPath);
                XmlElement gameNode = doc.CreateElement("Game");
                XmlElement nameNode = doc.CreateElement("PlayerName");
                nameNode.InnerText = name;
                gameNode.AppendChild(nameNode);
                XmlElement resNode = doc.CreateElement("GameResult");
                resNode.InnerText = result;
                gameNode.AppendChild(resNode);
                XmlElement dateNode = doc.CreateElement("GameDate");
                dateNode.InnerText = DateTime.Now.ToString("dd.MM HH:mm");
                gameNode.AppendChild(dateNode);
                doc.DocumentElement.AppendChild(gameNode);
                doc.Save(dbPath);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка записи в базу данных: " + ex.Message);
            }
        }
        //чтение из базы данных
        private void BtnHistory_Click(object sender, EventArgs e)
        {
            string historyText = "История сыгранных матчей:\n\n";
            try
            {
                if (!File.Exists(dbPath))
                {
                    MessageBox.Show("История игр пока пуста!", "Таблица лидеров");
                    return;
                }
                XmlDocument doc = new XmlDocument();
                doc.Load(dbPath);
                XmlNodeList games = doc.SelectNodes("//Game");
                int count = 0;
                // считываем последние 10 игр с конца списка
                for (int i = games.Count - 1; i >= 0 && count < 10; i--)
                {
                    string name = games[i].SelectSingleNode("PlayerName").InnerText;
                    string res = games[i].SelectSingleNode("GameResult").InnerText;
                    string date = games[i].SelectSingleNode("GameDate").InnerText;
                    historyText += $"[{date}] {name} — {res}\n";
                    count++;
                }
                if (games.Count == 0) historyText += "Нет записей.";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка чтения базы данных: " + ex.Message);
                return;
            }
            MessageBox.Show(historyText, "Таблица лидеров");
        }
    }
}