using AlarmClock.Forms;
using AlarmClock.Models;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace AlarmClock
{
    public partial class AlarmClockForm : Form
    {
        private AlarmState _alarmState = new AlarmState();
        private Label _dateLabel;
        private Label _countdownLabel;

        public AlarmClockForm()
        {
            InitializeComponent();
            ApplyModernDarkTheme();
            this.Resize += (s, e) => CenterControls();
        }

        private void ApplyModernDarkTheme()
        {
            this.BackColor = Color.FromArgb(24, 24, 27);
            this.ForeColor = Color.White;
            this.FormBorderStyle = FormBorderStyle.Sizable;
            this.MaximizeBox = true;
            this.MinimumSize = new Size(650, 300);
            this.Size = new Size(760, 360);

            DisplayLabel.BackColor = Color.FromArgb(32, 32, 36);
            DisplayLabel.ForeColor = Color.FromArgb(56, 189, 248);
            DisplayLabel.Font = new Font("Segoe UI", 48F, FontStyle.Bold);
            DisplayLabel.TextAlign = ContentAlignment.MiddleCenter;
            DisplayLabel.AutoSize = false;

            StyleButton(SettingsButton, Color.FromArgb(56, 189, 248), Color.Black);
            StyleButton(AboutButton, Color.FromArgb(45, 45, 50), Color.White);
            StyleButton(ExitButton, Color.FromArgb(220, 38, 38), Color.White);

            _dateLabel = new Label
            {
                AutoSize = false,
                ForeColor = Color.FromArgb(161, 161, 170),
                Font = new Font("Segoe UI", 12F, FontStyle.Regular),
                TextAlign = ContentAlignment.MiddleCenter
            };
            this.Controls.Add(_dateLabel);

            _countdownLabel = new Label
            {
                AutoSize = false,
                ForeColor = Color.FromArgb(250, 204, 21),
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter,
                Text = "Будильник отключен"
            };
            this.Controls.Add(_countdownLabel);

            CenterControls();
        }

        private void CenterControls()
        {
            if (_dateLabel == null || _countdownLabel == null) return;

            int margin = 30;
            int btnWidth = 170;
            int btnHeight = 42;
            int displayWidth = this.ClientSize.Width - btnWidth - margin * 3;
            int displayHeight = Math.Max(130, this.ClientSize.Height - 130);

            DisplayLabel.Location = new Point(margin, margin);
            DisplayLabel.Size = new Size(displayWidth, displayHeight);

            // Масштабируем шрифт часов под размер окна
            float fontSize = Math.Max(36F, Math.Min(displayWidth / 7.5f, displayHeight / 1.8f));
            DisplayLabel.Font = new Font("Segoe UI", fontSize, FontStyle.Bold);

            _dateLabel.Location = new Point(margin, DisplayLabel.Bottom + 12);
            _dateLabel.Size = new Size(displayWidth, 28);

            _countdownLabel.Location = new Point(margin, _dateLabel.Bottom + 6);
            _countdownLabel.Size = new Size(displayWidth, 28);

            int btnX = DisplayLabel.Right + margin;
            SettingsButton.SetBounds(btnX, margin, btnWidth, btnHeight);
            AboutButton.SetBounds(btnX, margin + btnHeight + 12, btnWidth, btnHeight);
            ExitButton.SetBounds(btnX, margin + (btnHeight + 12) * 2, btnWidth, btnHeight);
        }

        private void StyleButton(Button btn, Color backColor, Color foreColor)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.BackColor = backColor;
            btn.ForeColor = foreColor;
            btn.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btn.Cursor = Cursors.Hand;
        }

        private void ClockTimer_Tick(object sender, EventArgs e)
        {
            DateTime now = DateTime.Now;
            DisplayLabel.Text = now.ToLongTimeString();
            _dateLabel.Text = now.ToString("dddd, dd MMMM yyyy");

            if (!_alarmState.IsAlarmActive)
            {
                _countdownLabel.Text = "Будильник отключен";
                _countdownLabel.ForeColor = Color.Gray;
                return;
            }

            TimeSpan remaining = _alarmState.AlarmTime - now;
            if (remaining.TotalSeconds > 0)
            {
                _countdownLabel.ForeColor = Color.FromArgb(250, 204, 21);
                _countdownLabel.Text = $"До звонка: {remaining.Hours:D2}:{remaining.Minutes:D2}:{remaining.Seconds:D2}";
            }

            if (!_alarmState.IsAwakeActivated &&
                now.Hour == _alarmState.AlarmTime.Hour &&
                now.Minute == _alarmState.AlarmTime.Minute &&
                now.Second == 0)
            {
                _alarmState.IsAwakeActivated = true;

                using (var awakeForm = new AwakeForm { AlarmState = _alarmState })
                {
                    awakeForm.ShowDialog();
                }
                UpdateControls();
            }
        }

        private void AwakeForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            ((Form)sender).FormClosed -= AwakeForm_FormClosed;
            UpdateControls();
        }

        private void ExitButton_Click(object sender, EventArgs e) => Close();

        private void AboutButton_Click(object sender, EventArgs e)
        {
            using (var form = new AboutForm())
            {
                form.ShowDialog();
            }
        }

        private void SettingsButton_Click(object sender, EventArgs e)
        {
            using (var form = new SettingsForm { AlarmState = _alarmState })
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    UpdateControls();
                }
            }
        }

        private void UpdateControls()
        {
            if (_alarmState.IsAlarmActive)
            {
                Text = $"Smart Alarm — Активен на {_alarmState.AlarmTime:HH:mm}";
            }
            else
            {
                Text = "Smart Alarm";
                _countdownLabel.Text = "Будильник отключен";
                _countdownLabel.ForeColor = Color.Gray;
            }
        }
    }
}
