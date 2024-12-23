using FitnessBL.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FitnessBL.Model
{
    public class RunningSessionDetail
    {
        private double _speed;
        private int _intervalTime;

        public int RunningSessionDetailId { get; private set; }
        public RunningSession RunningSession { get; private set; }

        public double Speed
        {
            get => _speed;
            private set
            {
                if (value < 0)
                    throw new DomeinException("Snelheid kan niet negatief zijn.");
                _speed = value;
            }
        }

        public int IntervalTime
        {
            get => _intervalTime;
            private set
            {
                if (value <= 0)
                    throw new DomeinException("Intervaltijd moet groter dan 0 minuten zijn.");
                _intervalTime = value;
            }
        }

        public RunningSessionDetail(int runningSessionDetailId, RunningSession runningSession, double speed, int intervalTime)
        {
            if (runningSession == null)
                throw new DomeinException("RunningSession mag niet null zijn.");

            RunningSessionDetailId = runningSessionDetailId;
            RunningSession = runningSession;
            Speed = speed;
            IntervalTime = intervalTime;
        }

    }
}
