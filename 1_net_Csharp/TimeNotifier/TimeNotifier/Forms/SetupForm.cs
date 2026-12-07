using TimeNotifier.Model;
using System;
using System.Windows.Forms;

namespace TimeNotifier.Forms
{
    public partial class SetupForm : Form
    {
        internal ReminderConfig Configuration { get; set; }

        public SetupForm()
        {
            InitializeComponent();
        }

        private void SetupForm_Load(object sender, EventArgs e)
        {
            if (Configuration == null) return;

            DateTime defaultDisplay = DateTime.Now;
            if (Configuration.TargetTime > defaultDisplay)
            {
                AlarmTimeTextBox.Text = Configuration.TargetTime.ToString("HH:mm");
            }
            else
            {
                AlarmTimeTextBox.Text = defaultDisplay.AddHours(1).ToString("HH:mm");
            }

            AlarmMessageTextBox.Text = Configuration.AlertText;
            IsAlarmActiveCheckBox.Checked = Configuration.IsEnabled;
            IsSoundActiveCheckBox.Checked = Configuration.PlayAudio;
            SnoozeMinutesTextBox.Text = Configuration.PostponeMinutes.ToString();
        }

        private void OkButton_Click(object sender, EventArgs e)
        {
            if (!DateTime.TryParse(AlarmTimeTextBox.Text, out DateTime parsedTime))
            {
                MessageBox.Show("Указан некорректный формат времени.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (int.TryParse(SnoozeMinutesTextBox.Text, out int minutes) && minutes > 0)
            {
                Configuration.PostponeMinutes = minutes;
            }
            else
            {
                MessageBox.Show("Интервал повтора должен быть больше нуля.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DateTime now = DateTime.Now;
            DateTime computedDate = new DateTime(now.Year, now.Month, now.Day, parsedTime.Hour, parsedTime.Minute, 0);

            if (computedDate <= now)
            {
                computedDate = computedDate.AddDays(1);
            }

            Configuration.TargetTime = computedDate;
            Configuration.AlertText = AlarmMessageTextBox.Text.Trim();
            Configuration.IsEnabled = IsAlarmActiveCheckBox.Checked;
            Configuration.PlayAudio = IsSoundActiveCheckBox.Checked;
            Configuration.NeedsPostpone = false;

            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
