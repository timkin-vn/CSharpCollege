using AlarmClock.Models;
using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace AlarmClock.Forms
{
    public partial class SettingsForm : Form
    {
        public AlarmState AlarmState { get; set; }
        private Button _selectSoundButton;
        private Label _soundFileLabel;

        public SettingsForm()
        {
            InitializeComponent();
            SetupCustomUI();
        }

        private void SetupCustomUI()
        {
            this.BackColor = Color.FromArgb(24, 24, 27);
            this.ForeColor = Color.White;
            this.Height += 55;

            _selectSoundButton = new Button
            {
                Text = "Выбрать мелодию (.wav)...",
                Location = new Point(IsSoundActiveCheckBox.Left, IsSoundActiveCheckBox.Bottom + 10),
                Size = new Size(180, 30),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(45, 45, 50),
                ForeColor = Color.White,
                Cursor = Cursors.Hand
            };
            _selectSoundButton.FlatAppearance.BorderSize = 0;
            _selectSoundButton.Click += SelectSoundButton_Click;
            this.Controls.Add(_selectSoundButton);

            _soundFileLabel = new Label
            {
                Location = new Point(_selectSoundButton.Right + 10, _selectSoundButton.Top + 7),
                AutoSize = true,
                ForeColor = Color.FromArgb(56, 189, 248),
                Text = "Стандартный сигнал"
            };
            this.Controls.Add(_soundFileLabel);

            foreach (Control c in this.Controls)
            {
                if (c is Button btn && btn != _selectSoundButton)
                {
                    btn.Top += 45;
                    btn.FlatStyle = FlatStyle.Flat;
                    btn.FlatAppearance.BorderSize = 0;
                }
            }

            OkButton.BackColor = Color.FromArgb(56, 189, 248);
            OkButton.ForeColor = Color.Black;
        }

        private void SelectSoundButton_Click(object sender, EventArgs e)
        {
            using (var dialog = new OpenFileDialog())
            {
                dialog.Filter = "Аудиофайлы WAV (*.wav)|*.wav";
                dialog.Title = "Выберите мелодию будильника";

                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    AlarmState.SoundFilePath = dialog.FileName;
                    _soundFileLabel.Text = Path.GetFileName(dialog.FileName);
                }
            }
        }

        private void SettingsForm_Load(object sender, EventArgs e)
        {
            AlarmTimeTextBox.Text = AlarmState.AlarmTime < DateTime.Now
                ? DateTime.Now.AddHours(1).ToString("HH:mm")
                : AlarmState.AlarmTime.ToString("HH:mm");

            AlarmMessageTextBox.Text = AlarmState.AlarmMessage;
            IsAlarmActiveCheckBox.Checked = AlarmState.IsAlarmActive;
            IsSoundActiveCheckBox.Checked = AlarmState.IsSoundActive;

            if (!string.IsNullOrEmpty(AlarmState.SoundFilePath))
            {
                _soundFileLabel.Text = Path.GetFileName(AlarmState.SoundFilePath);
            }
        }

        private void OkButton_Click(object sender, EventArgs e)
        {
            if (!TimeSpan.TryParse(AlarmTimeTextBox.Text, out var alarmTime))
            {
                MessageBox.Show("Введено неверное время (формат ЧЧ:ММ)", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            AlarmState.AlarmTime = alarmTime > DateTime.Now.TimeOfDay
                ? DateTime.Today + alarmTime
                : DateTime.Today.AddDays(1) + alarmTime;

            AlarmState.AlarmMessage = AlarmMessageTextBox.Text;
            AlarmState.IsAlarmActive = IsAlarmActiveCheckBox.Checked;
            AlarmState.IsSoundActive = IsSoundActiveCheckBox.Checked;

            DialogResult = DialogResult.OK;
        }
    }
}
