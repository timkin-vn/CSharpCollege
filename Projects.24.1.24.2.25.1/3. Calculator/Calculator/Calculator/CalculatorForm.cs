using Calculator.Business.Models;
using Calculator.Business.Services;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace Calculator
{
    public partial class CalculatorForm : Form
    {
        private CalculatorModel _calculatorModel = new CalculatorModel();
        private CalculatorService _service = new CalculatorService();

        private Label _expressionLabel;
        private ListBox _historyListBox;
        private Button _clearHistoryBtn;

        public CalculatorForm()
        {
            InitializeComponent();
            BuildModernCalculatorUI();
            DisplayValue();
        }

        private void BuildModernCalculatorUI()
        {
            this.Text = "Калькулятор";
            this.BackColor = Color.FromArgb(24, 24, 27);
            this.ForeColor = Color.White;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.KeyPreview = true;
            this.Size = new Size(680, 520);
            this.StartPosition = FormStartPosition.CenterScreen;

            // Скрываем старые элементы из дизайнера, чтобы построить идеальную сетку
            foreach (Control c in this.Controls)
            {
                if (c != DisplayLabel) c.Visible = false;
            }

            int pad = 18;
            int calcWidth = 370;

            // Верхняя строка текущего выражения (например, "25 * 4 =")
            _expressionLabel = new Label
            {
                Location = new Point(pad, pad),
                Size = new Size(calcWidth, 26),
                BackColor = Color.FromArgb(32, 32, 36),
                ForeColor = Color.FromArgb(161, 161, 170),
                Font = new Font("Segoe UI", 11F, FontStyle.Regular),
                TextAlign = ContentAlignment.BottomRight,
                Padding = new Padding(0, 0, 12, 0),
                Text = ""
            };
            this.Controls.Add(_expressionLabel);

            // Главное табло результата
            DisplayLabel.Location = new Point(pad, _expressionLabel.Bottom);
            DisplayLabel.Size = new Size(calcWidth, 68);
            DisplayLabel.BackColor = Color.FromArgb(32, 32, 36);
            DisplayLabel.ForeColor = Color.White;
            DisplayLabel.Font = new Font("Segoe UI", 30F, FontStyle.Bold);
            DisplayLabel.TextAlign = ContentAlignment.MiddleRight;
            DisplayLabel.Padding = new Padding(0, 0, 10, 0);

            // Сетка кнопок (5 строк x 4 столбца)
            string[,] buttons =
            {
                { "%",  "√",  "x²", "1/x" },
                { "C",  "⌫",  "±",  "/"   },
                { "7",  "8",  "9",  "*"   },
                { "4",  "5",  "6",  "-"   },
                { "1",  "2",  "3",  "+"   },
                { "0",  ",",  "=",  ""    }
            };

            int cols = 4;
            int rows = 6;
            int gap = 8;
            int btnW = (calcWidth - gap * (cols - 1)) / cols;
            int btnH = 52;
            int startY = DisplayLabel.Bottom + 14;

            for (int r = 0; r < rows; r++)
            {
                for (int c = 0; c < cols; c++)
                {
                    string text = buttons[r, c];
                    if (string.IsNullOrEmpty(text)) continue;

                    int width = btnW;
                    int x = pad + c * (btnW + gap);
                    int y = startY + r * (btnH + gap);

                    // Кнопка "=" занимает 2 ячейки внизу справа
                    if (text == "=")
                    {
                        width = btnW * 2 + gap;
                    }

                    var btn = CreateCalcButton(text, new Point(x, y), new Size(width, btnH));
                    this.Controls.Add(btn);
                }
            }

            // Правая панель: История вычислений
            int historyX = pad + calcWidth + 20;
            int historyW = this.ClientSize.Width - historyX - pad;

            var historyTitle = new Label
            {
                Text = "Журнал вычислений",
                Location = new Point(historyX, pad),
                Size = new Size(historyW, 28),
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                ForeColor = Color.FromArgb(245, 158, 11)
            };
            this.Controls.Add(historyTitle);

            _historyListBox = new ListBox
            {
                Location = new Point(historyX, historyTitle.Bottom + 6),
                Size = new Size(historyW, 375),
                BackColor = Color.FromArgb(32, 32, 36),
                ForeColor = Color.FromArgb(228, 228, 231),
                BorderStyle = BorderStyle.None,
                Font = new Font("Segoe UI", 10.5F, FontStyle.Regular)
            };
            _historyListBox.DoubleClick += (s, e) =>
            {
                if (_historyListBox.SelectedItem != null)
                {
                    _service.LoadFromHistory(_calculatorModel, _historyListBox.SelectedItem.ToString());
                    DisplayValue();
                }
            };
            this.Controls.Add(_historyListBox);

            _clearHistoryBtn = new Button
            {
                Text = "Очистить журнал",
                Location = new Point(historyX, _historyListBox.Bottom + 10),
                Size = new Size(historyW, 36),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(45, 45, 52),
                ForeColor = Color.FromArgb(161, 161, 170),
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            _clearHistoryBtn.FlatAppearance.BorderSize = 0;
            _clearHistoryBtn.Click += (s, e) =>
            {
                _calculatorModel.History.Clear();
                RefreshHistory();
            };
            this.Controls.Add(_clearHistoryBtn);

            this.KeyDown += CalculatorForm_KeyDown;
        }

        private Button CreateCalcButton(string text, Point location, Size size)
        {
            Color backColor;
            Color foreColor = Color.White;

            if (char.IsDigit(text[0]) || text == ",")
            {
                backColor = Color.FromArgb(45, 45, 52); // Цифры
            }
            else if (text == "+" || text == "-" || text == "*" || text == "/" || text == "=")
            {
                backColor = Color.FromArgb(245, 158, 11); // Акцентные операторы
                foreColor = Color.Black;
            }
            else if (text == "C")
            {
                backColor = Color.FromArgb(220, 38, 38); // Сброс
            }
            else
            {
                backColor = Color.FromArgb(63, 63, 70); // Инженерные и служебные
            }

            var btn = new Button
            {
                Text = text,
                Location = location,
                Size = size,
                FlatStyle = FlatStyle.Flat,
                BackColor = backColor,
                ForeColor = foreColor,
                Font = new Font("Segoe UI", 13F, FontStyle.Bold),
                Cursor = Cursors.Hand,
                TabStop = false
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.Click += OnCalcButtonClick;
            return btn;
        }

        private void OnCalcButtonClick(object sender, EventArgs e)
        {
            string key = ((Button)sender).Text;

            if (key.Length == 1 && char.IsDigit(key[0]))
            {
                _service.PressDigit(_calculatorModel, key);
            }
            else
            {
                switch (key)
                {
                    case ",": _service.PressDecimal(_calculatorModel); break;
                    case "C": _service.PressClear(_calculatorModel); break;
                    case "⌫": _service.PressBackspace(_calculatorModel); break;
                    case "±": _service.PressNegate(_calculatorModel); break;
                    case "%": _service.PressPercent(_calculatorModel); break;
                    case "+":
                    case "-":
                    case "*":
                    case "/": _service.PressOperation(_calculatorModel, key); break;
                    case "=": _service.PressEqual(_calculatorModel); break;
                    case "√": _service.PressSquareRoot(_calculatorModel); break;
                    case "x²": _service.PressSquare(_calculatorModel); break;
                    case "1/x": _service.PressReciprocal(_calculatorModel); break;
                }
            }

            DisplayValue();
        }

        private void CalculatorForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode >= Keys.D0 && e.KeyCode <= Keys.D9 && !e.Shift)
            {
                _service.PressDigit(_calculatorModel, (e.KeyCode - Keys.D0).ToString());
            }
            else if (e.KeyCode >= Keys.NumPad0 && e.KeyCode <= Keys.NumPad9)
            {
                _service.PressDigit(_calculatorModel, (e.KeyCode - Keys.NumPad0).ToString());
            }
            else
            {
                switch (e.KeyCode)
                {
                    case Keys.Oemcomma:
                    case Keys.OemPeriod:
                    case Keys.Decimal:
                        _service.PressDecimal(_calculatorModel);
                        break;
                    case Keys.Back:
                        _service.PressBackspace(_calculatorModel);
                        break;
                    case Keys.Escape:
                        _service.PressClear(_calculatorModel);
                        break;
                    case Keys.Add:
                        _service.PressOperation(_calculatorModel, "+");
                        break;
                    case Keys.Subtract:
                    case Keys.OemMinus:
                        _service.PressOperation(_calculatorModel, "-");
                        break;
                    case Keys.Multiply:
                        _service.PressOperation(_calculatorModel, "*");
                        break;
                    case Keys.Divide:
                    case Keys.OemQuestion:
                        _service.PressOperation(_calculatorModel, "/");
                        break;
                    case Keys.Enter:
                        _service.PressEqual(_calculatorModel);
                        break;
                    default:
                        return;
                }
            }
            e.Handled = true;
            DisplayValue();
        }
        private void DisplayValue()
        {
            _expressionLabel.Text = _calculatorModel.ExpressionText;
            if (!string.IsNullOrEmpty(_calculatorModel.ErrorMessage))
            {
                DisplayLabel.ForeColor = Color.FromArgb(248, 113, 113);
                DisplayLabel.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
                DisplayLabel.Text = _calculatorModel.ErrorMessage;
            }
            else
            {
                DisplayLabel.ForeColor = Color.White;
                DisplayLabel.Font = _calculatorModel.InputBuffer.Length > 11
                ? new Font("Segoe UI", 21F, FontStyle.Bold)
                : new Font("Segoe UI", 30F, FontStyle.Bold);
                DisplayLabel.Text = _calculatorModel.InputBuffer;
            }
            RefreshHistory();
        }
        private void RefreshHistory()
        {
            if (_historyListBox.Items.Count != _calculatorModel.History.Count)
            {
                _historyListBox.Items.Clear();
                foreach (var item in _calculatorModel.History)
                {
                    _historyListBox.Items.Add(item);
                }
            }
        }
        // Оставляем старые обработчики пустыми на случай привязки в Designer.cs
        private void DigitButton_Click(object sender, EventArgs e) { }
        private void ClearButton_Click(object sender, EventArgs e) { }
        private void MoveXToYButton_Click(object sender, EventArgs e) { }
        private void OperationButton_Click(object sender, EventArgs e) { }
        private void EqualButton_Click(object sender, EventArgs e) { }
        private void SquareRootButton_Click(object sender, EventArgs e) { }
        private void SquareButton_Click(object sender, EventArgs e) { }
    }
}