using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlarmClock.Model
{
    internal class AlarmClockState
    {
        /// <summary>
        /// Время срабатывания
        /// </summary>
        public DateTime AlarmTime { get; set; }
        public string Name { get; set; } = "Будильник";
        public List<DayOfWeek> Days { get; } = new List<DayOfWeek>();
        public DateTime? SnoozeUntil { get; set; }

        public void Schedule(DateTime now, TimeSpan time)
        {
            var next = now.Date + time;
            while (next <= now || (Days.Count > 0 && !Days.Contains(next.DayOfWeek)))
                next = next.AddDays(1);
            AlarmTime = next;
        }

        public override string ToString() => $"{Name} · {AlarmTime:HH:mm} · {(IsAlarmActive ? "вкл." : "выкл.")}";

        /// <summary>
        /// Сообщение при срабатывании
        /// </summary>
        public string AlarmMessage { get; set; }

        /// <summary>
        /// Включен режим ожидания срабатывания
        /// </summary>
        public bool IsAlarmActive { get; set; }

        /// <summary>
        /// Срабатывание сопровождается звуковым сигналом
        /// </summary>
        public bool IsSoundActive { get; set; }

        /// <summary>
        /// Срабатывание будильника зафиксировано
        /// </summary>
        public bool IsAwakeActivated { get; set; }
    }
}
