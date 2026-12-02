using AlarmClock.Models;
using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Media;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AlarmClock.Forms
{
    public partial class AwakeForm : Form
    {
        private const string ImageFolderName = "Images";
        private string[] _imageFileNames;
        private int _imageIndex;
        private SoundPlayer _soundPlayer;
        private CancellationTokenSource _beepCts;
        private bool _isSnoozed = false;

        public AlarmState AlarmState { get; set; }

        public AwakeForm()
        {
            InitializeComponent();
            SetupAwakeControls();
        }

        private void SetupAwakeControls()
        {
            this.BackColor = Color.FromArgb(24, 24, 27);
            this.ForeColor = Color.White;
            this.Size = new Size(560, 480);
            this.StartPosition = FormStartPosition.CenterScreen;

            // Скрываем стандартную белую кнопку с формы
            foreach (Control c in this.Controls)
            {
                if (c is Button)
                {
                    c.Visible = false;
                }
            }

            AwakePictureBox.SetBounds(20, 20, this.ClientSize.Width - 40, this.ClientSize.Height - 90);
            AwakePictureBox.SizeMode = PictureBoxSizeMode.Zoom;

            int btnWidth = (this.ClientSize.Width - 55) / 2;
            int btnY = AwakePictureBox.Bottom + 15;

            var snoozeBtn = new Button
            {
                Text = "Отложить (+5 мин)",
                Size = new Size(btnWidth, 40),
                Location = new Point(20, btnY),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(250, 204, 21),
                ForeColor = Color.Black,
                Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            snoozeBtn.FlatAppearance.BorderSize = 0;
            snoozeBtn.Click += (s, e) =>
            {
                _isSnoozed = true;
                AlarmState.AlarmTime = DateTime.Now.AddMinutes(5);
                AlarmState.IsAlarmActive = true;
                AlarmState.IsAwakeActivated = false;
                Close();
            };
            this.Controls.Add(snoozeBtn);

            var stopBtn = new Button
            {
                Text = "Я проснулся (Выкл)",
                Size = new Size(btnWidth, 40),
                Location = new Point(snoozeBtn.Right + 15, btnY),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(220, 38, 38),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            stopBtn.FlatAppearance.BorderSize = 0;
            stopBtn.Click += (s, e) => Close();
            this.Controls.Add(stopBtn);
        }

        private void AwakeForm_Load(object sender, EventArgs e)
        {
            int hour = DateTime.Now.Hour;
            string greeting = hour < 6 ? "Доброй ночи!" :
                              hour < 12 ? "Доброе утро!" :
                              hour < 18 ? "Добрый день!" : "Добрый вечер!";

            Text = string.IsNullOrWhiteSpace(AlarmState.AlarmMessage)
                ? greeting
                : $"{greeting} — {AlarmState.AlarmMessage}";

            InitializeImages();
            StartAlarmSound();
        }

        private void StartAlarmSound()
        {
            if (!AlarmState.IsSoundActive) return;

            if (!string.IsNullOrEmpty(AlarmState.SoundFilePath) && File.Exists(AlarmState.SoundFilePath))
            {
                try
                {
                    _soundPlayer = new SoundPlayer(AlarmState.SoundFilePath);
                    _soundPlayer.PlayLooping();
                    return;
                }
                catch { }
            }

            _beepCts = new CancellationTokenSource();
            var token = _beepCts.Token;

            Task.Run(() =>
            {
                while (!token.IsCancellationRequested)
                {
                    try
                    {
                        Console.Beep(880, 200);
                        if (token.IsCancellationRequested) break;
                        Console.Beep(1100, 200);
                        if (token.IsCancellationRequested) break;
                        Console.Beep(1320, 350);
                        Thread.Sleep(450);
                    }
                    catch
                    {
                        SystemSounds.Exclamation.Play();
                        Thread.Sleep(800);
                    }
                }
            }, token);
        }

        private void InitializeImages()
        {
            if (!Directory.Exists(ImageFolderName)) return;

            _imageFileNames = Directory.EnumerateFiles(ImageFolderName).ToArray();
            if (_imageFileNames.Length > 0)
            {
                _imageIndex = 0;
                AwakePictureBox.Load(_imageFileNames[_imageIndex]);
            }
        }

        private void AwakeTimer_Tick(object sender, EventArgs e)
        {
            if (_imageFileNames == null || _imageFileNames.Length == 0) return;

            _imageIndex = (_imageIndex + 1) % _imageFileNames.Length;
            AwakePictureBox.Load(_imageFileNames[_imageIndex]);
        }

        private void AwakeForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            _beepCts?.Cancel();
            _beepCts?.Dispose();
            _soundPlayer?.Stop();
            _soundPlayer?.Dispose();

            if (!_isSnoozed)
            {
                AlarmState.IsAlarmActive = false;
                AlarmState.IsAwakeActivated = false;
            }
        }
    }
}
