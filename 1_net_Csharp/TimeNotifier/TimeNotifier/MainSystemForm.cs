using TimeNotifier.Forms;
using TimeNotifier.Model;
using System;
using System.Media;
using System.Windows.Forms;

namespace TimeNotifier
{
    public partial class MainSystemForm : Form
    {
        private readonly ReminderConfig _runtimeConfig = new ReminderConfig();

        public MainSystemForm()
        {
            InitializeComponent();
        }

        private void ClockTimer_Tick(object sender, EventArgs e)
        {
            DisplayLabel.Text = DateTime.Now.ToString("T");

            if (!_runtimeConfig.IsEnabled) return;

            if (DateTime.Now >= _runtimeConfig.TargetTime && !_runtimeConfig.SignalTriggered)
            {
                _runtimeConfig.SignalTriggered = true;

                using (var alertWindow = new AlertNotificationForm { Configuration = _runtimeConfig })
                {
                    alertWindow.FormClosed += OnAlertWindowClosed;
                    alertWindow.ShowDialog();
                }
            }

            if (_runtimeConfig.SignalTriggered && _runtimeConfig.PlayAudio)
            {
                SystemSounds.Asterisk.Play();
            }
        }

        private void OnAlertWindowClosed(object sender, FormClosedEventArgs e)
        {
            if (sender is Form window)
            {
                window.FormClosed -= OnAlertWindowClosed;
            }

            if (_runtimeConfig.NeedsPostpone)
            {
                _runtimeConfig.TargetTime = DateTime.Now.AddMinutes(_runtimeConfig.PostponeMinutes);
                _runtimeConfig.SignalTriggered = false;
                _runtimeConfig.NeedsPostpone = false;
                _runtimeConfig.IsEnabled = true;
            }
            else
            {
                _runtimeConfig.IsEnabled = false;
                _runtimeConfig.SignalTriggered = false;
            }

            RefreshInterface();
        }

        private void AboutButton_Click(object sender, EventArgs e)
        {
            using (var about = new AppAboutForm())
            {
                about.ShowDialog();
            }
        }

        private void ExitButton_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void RefreshInterface()
        {
            if (_runtimeConfig.IsEnabled)
            {
                this.Text = $"Мониторинг времени [Сигнал: {_runtimeConfig.TargetTime.ToString("t")}]";
            }
            else
            {
                this.Text = "Диспетчер времени";
            }
        }

        private void SettingButton_Click(object sender, EventArgs e)
        {
            using (var configForm = new SetupForm { Configuration = _runtimeConfig })
            {
                if (configForm.ShowDialog() == DialogResult.OK)
                {
                    RefreshInterface();
                }
            }

        }
    }
}
