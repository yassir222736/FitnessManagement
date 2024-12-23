using FitnessBL.Model; // Verwijst naar de businesslaag
using FitnessDL.Model; // Verwijst naar de datalaag
using Microsoft.EntityFrameworkCore; // Voor database-interacties
using FitnessBL.Exceptions;
using System;
using System.Linq;

namespace FitnessDL.Mapper
{
    public static class CyclingSessionMapper
    {
        public static CyclingSession MapToDomain(CyclingSessionEF ef, FitnessContext context)
        {
            if (ef == null)
            {
                throw new DomeinException("CyclingSessionEF mag niet null zijn.");
            }

            var member = MemberMapper.MapToDomain(ef.Member);
            if (member == null)
            {
                throw new DomeinException($"Member met ID {ef.MemberId} bestaat niet.");
            }

            return new CyclingSession(
     ef.CyclingSessionId,
     member,
     ef.Date,
     ef.Duration,
     ef.AvgWatt,
     ef.MaxWatt,
     ef.AvgCadence,
     ef.MaxCadence,
     ef.TrainingType,
     ef.Comment
 );

        }

        public static CyclingSessionEF MapToEF(CyclingSession domain, FitnessContext context)
        {
            if (domain == null)
            {
                throw new DomeinException("CyclingSession mag niet null zijn.");
            }

            var member = context.Members.SingleOrDefault(m => m.MemberId == domain.Member.MemberId);

            return new CyclingSessionEF
            {
                CyclingSessionId = domain.CyclingSessionId,
                MemberId = member.MemberId, 
                Date = domain.Date,
                Duration = domain.Duration,
                AvgWatt = domain.AverageWatt,
                MaxWatt = domain.MaximumWatt, 
                AvgCadence = domain.AverageCadence, 
                MaxCadence = domain.MaximumCadence, 
                TrainingType = domain.TrainingType,
                Comment = domain.Comment
            };
        }
    }
}
