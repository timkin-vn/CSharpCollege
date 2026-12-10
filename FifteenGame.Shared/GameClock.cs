using System;

namespace FifteenGame
{
    public static class GameClock
    {
        private const int DurationSeconds = 180;

        private static long Now => DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();

        public static long Start() => Now + DurationSeconds * 1000;

        public static bool IsExpired(long? deadline) => deadline.HasValue && deadline.Value <= Now;

        public static int SecondsRemaining(long? deadline)
        {
            if (!deadline.HasValue) return 0;
            return (int)Math.Max(0, Math.Ceiling((deadline.Value - Now) / 1000.0));
        }

        public static string Format(int seconds) => $"{seconds / 60:00}:{seconds % 60:00}";
    }
}
