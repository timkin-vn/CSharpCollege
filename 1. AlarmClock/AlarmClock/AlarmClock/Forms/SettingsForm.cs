using AlarmClock.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AlarmClock.Forms
{
    public partial class SettingsForm : Form
    {
        internal AlarmClockState ClockState { get; set; }

        private readonly TextBox _name = new TextBox { Left = 137, Top = 116, Width = 175 };
        private readonly CheckedListBox _days = new CheckedListBox { Left = 137, Top = 145, Width = 175, Height = 119, CheckOnClick = true };
        private readonly DayOfWeek[] _week = { DayOfWeek.Monday, DayOfWeek.Tuesday, DayOfWeek.Wednesday, DayOfWeek.Thursday, DayOfWeek.Friday, DayOfWeek.Saturday, DayOfWeek.Sunday };

        public SettingsForm()
        {
            InitializeComponent();
            ClientSize = new Size(ClientSize.Width, 305);
            OkButton.Top = CancelSettingsButton.Top = 271;
            Controls.AddRange(new Control[] { _name, _days,
                new Label { Text = "Название", Left = 12, Top = 119 },
                new Label { Text = "Дни повтора", Left = 12, Top = 147 } });
            _days.Items.AddRange(new object[] { "Понедельник", "Вторник", "Среда", "Четверг", "Пятница", "Суббота", "Воскресенье" });
        }

        private void SettingsForm_Load(object sender, EventArgs e)
        {
            _name.Text = ClockState.Name;
            for (int i = 0; i < _week.Length; i++)
                _days.SetItemChecked(i, ClockState.Days.Contains(_week[i]));
            if (ClockState.AlarmTime != default(DateTime))
            {
                AlarmTimeTextBox.Text = ClockState.AlarmTime.ToString("HH:mm");
            }
            else
            {
                AlarmTimeTextBox.Text = DateTime.Now.AddHours(1).ToString("HH:mm");
            }

            AlarmMessageTextBox.Text = ClockState.AlarmMessage;
            IsAlarmActiveCheckBox.Checked = ClockState.IsAlarmActive;
            IsSoundActiveCheckBox.Checked = ClockState.IsSoundActive;
        }

        private void OkButton_Click(object sender, EventArgs e)
        {
            if (!TimeSpan.TryParse(AlarmTimeTextBox.Text, out var alarmTime) || alarmTime < TimeSpan.Zero || alarmTime >= TimeSpan.FromDays(1))
            {
                MessageBox.Show("Время задано неверно", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            ClockState.Name = string.IsNullOrWhiteSpace(_name.Text) ? "Будильник" : _name.Text.Trim();
            ClockState.Days.Clear();
            foreach (int index in _days.CheckedIndices) ClockState.Days.Add(_week[index]);
            ClockState.SnoozeUntil = null;
            ClockState.Schedule(DateTime.Now, alarmTime);
            ClockState.AlarmMessage = AlarmMessageTextBox.Text;
            ClockState.IsAlarmActive = IsAlarmActiveCheckBox.Checked;
            ClockState.IsSoundActive = IsSoundActiveCheckBox.Checked;

            DialogResult = DialogResult.OK;
        }
    }
}
