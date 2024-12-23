using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using FitnessBL.Model;
using FitnessDL.Model;

namespace FitnessDL.Mapper
{
    public static class TimeSlotMapper
    {
        public static TimeSlot MapToDomain(TimeSlotEF ef)
        {
            var startTime = new DateTime(
         DateTime.Now.Year,
         DateTime.Now.Month,
         DateTime.Now.Day,
         ef.StartTime, 0, 0);

            return new TimeSlot(
                ef.TimeSlotId,
                startTime
            );

        }

        public static TimeSlotEF MapToEF(TimeSlot domain)
        {
            return new TimeSlotEF
            {
                TimeSlotId = domain.TimeSlotId,
                StartTime = domain.StartTime.Hour, 
                EndTime = domain.EndTime.Hour, 
                PartOfDay = domain.PartOfDay
            };
        }
    }
}
