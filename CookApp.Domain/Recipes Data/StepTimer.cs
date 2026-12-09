using System;

namespace CookApp.Domain.Recipes_Data
{
    public sealed record StepTimer
    {
        public TimeSpan Duration { get; }

        public StepTimer(TimeSpan duration)
        {
            if (duration <= TimeSpan.Zero)
                throw new ArgumentException("Длительность таймера должна быть больше нуля", nameof(duration));
            Duration = duration;
        }

        public static StepTimer FromMinutes(int minutes) => new(TimeSpan.FromMinutes(minutes));
    }
}