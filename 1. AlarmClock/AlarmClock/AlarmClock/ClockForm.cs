using AlarmClock.Forms;
using AlarmClock.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Media;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AlarmClock
{
    public partial class ClockForm : Form
    {
        private readonly List<AlarmClockState> _alarms = new List<AlarmClockState>();
        private AlarmClockState _ringing;

        public ClockForm()
        {
            InitializeComponent();
        }

        private void ClockTimer_Tick(object sender, EventArgs e)
        {
            DisplayLabel.Text = DateTime.Now.ToLongTimeString();

            if (_ringing != null)
            {
                if (_ringing.IsSoundActive) SystemSounds.Beep.Play();
                return;
            }

            var now = DateTime.Now;
            var alarm = _alarms.Where(item => item.IsAlarmActive && (item.SnoozeUntil ?? item.AlarmTime) <= now)
                .OrderBy(item => item.SnoozeUntil ?? item.AlarmTime).FirstOrDefault();
            if (alarm == null) return;

            _ringing = alarm;
            using (var awake = new AwakeForm { ClockState = alarm })
            {
                if (alarm.IsSoundActive) SystemSounds.Beep.Play();
                if (awake.ShowDialog() == DialogResult.Retry)
                    alarm.SnoozeUntil = DateTime.Now.AddMinutes(5);
                else
                {
                    alarm.SnoozeUntil = null;
                    if (alarm.Days.Count == 0) alarm.IsAlarmActive = false;
                    else alarm.Schedule(DateTime.Now, alarm.AlarmTime.TimeOfDay);
                }
            }
            _ringing = null;
            UpdateView();
        }

        private void ExitButton_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void AboutButton_Click(object sender, EventArgs e)
        {
            var aboutForm = new AboutForm();
            aboutForm.ShowDialog();
        }

        private void SettingsButton_Click(object sender, EventArgs e)
        {
            using (var listForm = new Form { Text = "Будильники", ClientSize = new Size(410, 240), StartPosition = FormStartPosition.CenterParent })
            {
                var list = new ListBox { Dock = DockStyle.Fill };
                var actions = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 40 };
                listForm.Controls.Add(list);
                listForm.Controls.Add(actions);
                Action refresh = () => { list.Items.Clear(); list.Items.AddRange(_alarms.ToArray()); UpdateView(); };
                var add = new Button { Text = "Добавить", AutoSize = true };
                var edit = new Button { Text = "Настроить", AutoSize = true };
                var remove = new Button { Text = "Удалить", AutoSize = true };
                actions.Controls.AddRange(new Control[] { add, edit, remove });
                add.Click += (buttonSender, buttonArgs) =>
                {
                    var alarm = new AlarmClockState { IsAlarmActive = true };
                    using (var settings = new SettingsForm { ClockState = alarm })
                        if (settings.ShowDialog(listForm) == DialogResult.OK) _alarms.Add(alarm);
                    refresh();
                };
                edit.Click += (buttonSender, buttonArgs) =>
                {
                    var alarm = list.SelectedItem as AlarmClockState;
                    if (alarm == null) return;
                    using (var settings = new SettingsForm { ClockState = alarm }) settings.ShowDialog(listForm);
                    refresh();
                };
                remove.Click += (buttonSender, buttonArgs) =>
                {
                    _alarms.Remove(list.SelectedItem as AlarmClockState);
                    refresh();
                };
                refresh();
                listForm.ShowDialog(this);
            }
        }

        private void UpdateView()
        {
            var next = _alarms.Where(alarm => alarm.IsAlarmActive)
                .OrderBy(alarm => alarm.SnoozeUntil ?? alarm.AlarmTime).FirstOrDefault();
            Text = next == null ? "Будильник" : $"Будильник · {next.Name} · {next.SnoozeUntil ?? next.AlarmTime:ddd HH:mm}";
        }
    }
}