using FitnessBL.Model;
using FitnessDL.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FitnessDL.Mapper
{
    public static class RunningSessionDetailMapper
    {
        public static RunningSessionDetail MapToDomain(RunningSessionDetailEF ef, RunningSession runningSession)
        {
            return new RunningSessionDetail(
                ef.SeqNr, 
                runningSession,
                ef.IntervalSpeed, 
                ef.IntervalTime 
            );
        }

        // Map van Domein naar EF
        public static RunningSessionDetailEF MapToEF(RunningSessionDetail domain)
        {
            return new RunningSessionDetailEF
            {
                SeqNr = domain.RunningSessionDetailId, 
                RunningSessionId = domain.RunningSession.RunningSessionId, 
                IntervalSpeed = domain.Speed, 
                IntervalTime = domain.IntervalTime 
            };
        }
    }
}


