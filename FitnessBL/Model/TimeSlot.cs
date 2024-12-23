using FitnessBL.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FitnessBL.Model
{
    public class TimeSlot
    {
        private DateTime _startTime;

        public int TimeSlotId { get; private set; }

        public DateTime StartTime
        {
            get => _startTime;
            private set
            {
                if (value.Minute != 0 || value.Second != 0)
                    throw new DomeinException("Starttijd moet op het uur beginnen (bijvoorbeeld 8:00, 12:00).");
                _startTime = value;
            }
        }

        public DateTime EndTime => StartTime.AddHours(1);

        public string PartOfDay
        {
            get
            {
                if (StartTime.Hour >= 8 && StartTime.Hour < 12) return "Morning";
                if (StartTime.Hour >= 12 && StartTime.Hour < 18) return "Afternoon";
                if (StartTime.Hour >= 18 && StartTime.Hour < 22) return "Evening";
                throw new DomeinException("Starttijd valt buiten de toegestane tijden (8:00 - 22:00).");
            }
        }

        public TimeSlot(int timeSlotId, DateTime startTime)
        {
            TimeSlotId = timeSlotId;
            StartTime = startTime;

            if (StartTime.Hour < 8 || StartTime.Hour >= 22)
                throw new DomeinException("Tijdslot moet tussen 8:00 en 22:00 vallen.");
        }

        public TimeSlot(DateTime startTime, DateTime endTime)
        {
            if (startTime.Hour < 8 || startTime.Hour >= 22)
                throw new DomeinException("Tijdslot moet tussen 8:00 en 22:00 vallen.");

            if ((endTime - startTime).TotalHours != 1)
                throw new DomeinException("Een tijdslot moet exact 1 uur duren.");

            StartTime = startTime;
        }
    }
}
