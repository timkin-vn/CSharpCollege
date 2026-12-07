using TimeNotifier.Model;
using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace TimeNotifier.Forms
{
    public partial class AlertNotificationForm : Form
    {
        private const string ResourceDir = "Slideshow";
        private string[] _galleryFiles = Array.Empty<string>();
        private int _currentSlideIndex = 0;

        internal ReminderConfig Configuration { get; set; }

        public AlertNotificationForm()
        {
            InitializeComponent();
        }

        private void AlertNotificationForm_Load(object sender, EventArgs e)
        {
            if (Configuration == null) return;

            AlarmMessageLabel.Text = string.IsNullOrEmpty(Configuration.AlertText)
                ? "Внимание! Таймер сработал."
                : Configuration.AlertText;

            SnoozeButton.Text = $"Напомнить через {Configuration.PostponeMinutes} мин.";
            LoadPresentationFiles();
        }

        private void LoadPresentationFiles()
        {
            try
            {
                if (!Directory.Exists(ResourceDir))
                {
                    Directory.CreateDirectory(ResourceDir);
                }

                string[] allFiles = Directory.GetFiles(ResourceDir);
                var validImages = new System.Collections.Generic.List<string>();

                foreach (string file in allFiles)
                {
                    string ext = Path.GetExtension(file).ToLower();
                    if (ext == ".jpg" || ext == ".png" || ext == ".jpeg")
                    {
                        validImages.Add(file);
                    }
                }

                _galleryFiles = validImages.ToArray();

                if (_galleryFiles.Length > 0)
                {
                    ChangePicture();
                }
            }
            catch
            {
                _galleryFiles = Array.Empty<string>();
            }
        }

        private void AwakeTimer_Tick(object sender, EventArgs e)
        {
            if (_galleryFiles.Length == 0) return;

            _currentSlideIndex++;
            if (_currentSlideIndex >= _galleryFiles.Length)
            {
                _currentSlideIndex = 0;
            }

            ChangePicture();
        }

        private void ChangePicture()
        {
            try
            {
                if (AwakePictureBox.Image != null)
                {
                    AwakePictureBox.Image.Dispose();
                }
                AwakePictureBox.Image = Image.FromFile(_galleryFiles[_currentSlideIndex]);
            }
            catch
            {
            }
        }

        private void SnoozeButton_Click(object sender, EventArgs e)
        {
            if (Configuration != null)
            {
                Configuration.NeedsPostpone = true;
            }
            this.Close();
        }
    }
}
