using System;

namespace TimeNotifier.Model
{
    internal class ReminderConfig
    {
        public DateTime TargetTime { get; set; }
        public string AlertText { get; set; }
        public bool IsEnabled { get; set; }
        public bool PlayAudio { get; set; }
        public bool SignalTriggered { get; set; }
        public int PostponeMinutes { get; set; }
        public bool NeedsPostpone { get; set; }

        public ReminderConfig()
        {
            TargetTime = DateTime.Now;
            AlertText = string.Empty;
            IsEnabled = false;
            PlayAudio = false;
            SignalTriggered = false;
            PostponeMinutes = 5;
            NeedsPostpone = false;
        }
    }
}
