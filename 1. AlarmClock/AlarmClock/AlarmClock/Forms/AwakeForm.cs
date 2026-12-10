using AlarmClock.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AlarmClock.Forms
{
    public partial class AwakeForm : Form
    {
        private const string ImageFolderName = "Images";

        private string[] _imageFileNames;

        private int _imageIndex;

        internal AlarmClockState ClockState { get; set; }

        public AwakeForm()
        {
            InitializeComponent();
            var snooze = new Button { Text = "Отложить на 5 минут", Dock = DockStyle.Bottom, Height = 36 };
            snooze.Click += (sender, args) => { DialogResult = DialogResult.Retry; Close(); };
            Controls.Add(snooze);
            snooze.BringToFront();
        }

        private void AwakeForm_Load(object sender, EventArgs e)
        {
            Text = ClockState.Name;
            AlarmMessageLabel.Text = ClockState.AlarmMessage;
            InitializeImages();
        }

        private void InitializeImages()
        {
            var imageFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, ImageFolderName);
            if (!Directory.Exists(imageFolder)) return;
            _imageFileNames = Directory.EnumerateFiles(imageFolder).ToArray();
            if (_imageFileNames.Length == 0) return;
            _imageIndex = 0;
            AwakePictureBox.Load(_imageFileNames[_imageIndex]);
        }

        private void AwakeTimer_Tick(object sender, EventArgs e)
        {
            if (_imageFileNames == null || _imageFileNames.Length == 0) return;
            _imageIndex++;
            if (_imageIndex >= _imageFileNames.Length)
            {
                _imageIndex = 0;
            }

            AwakePictureBox.Load(_imageFileNames[_imageIndex]);
        }
    }
}
