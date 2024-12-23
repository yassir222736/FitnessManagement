using FitnessBL.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FitnessBL.Model
{
    public class RunningSession
    {
        private double _averageSpeed;
        private int _duration;

        public int RunningSessionId { get; private set; }
        public Member Member { get; private set; }
        public DateTime Date { get; private set; }
        public IReadOnlyList<RunningSessionDetail> Intervals => _intervals.AsReadOnly();
        private readonly List<RunningSessionDetail> _intervals = new();

        public double AverageSpeed
        {
            get => _averageSpeed;
            private set
            {
                if (value < 0)
                    throw new DomeinException("Gemiddelde snelheid kan niet negatief zijn.");
                _averageSpeed = value;
            }
        }

        public int Duration
        {
            get => _duration;
            private set
            {
                if (value < 0)
                    throw new DomeinException("De totale looptijd moet groter dan 0 minuten zijn.");
                _duration = value;
            }
        }

        public RunningSession(int runningSessionId, Member member, DateTime date, double averageSpeed, int duration)
        {
            RunningSessionId = runningSessionId;
            Member = member;
            Date = date;
            AverageSpeed = averageSpeed;
            Duration = duration;
        }

        public void AddInterval(RunningSessionDetail interval)
        {
            _intervals.Add(interval);
        }
    }
}
