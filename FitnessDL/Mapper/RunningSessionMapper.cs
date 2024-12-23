using FitnessBL.Model;
using FitnessDL.Mapper;
using FitnessDL.Model;
using FitnessDL;
namespace FitnessDL.Mapper
{
    public static class RunningSessionMapper
    {
        public static RunningSession MapToDomain(RunningSessionMainEF ef, FitnessContext context)
        {
            if (ef == null)
                throw new ArgumentNullException(nameof(ef), "Het RunningSessionMainEF object mag niet null zijn.");

            if (ef.Member == null)
                throw new Exception($"Member met ID {ef.MemberId} bestaat niet.");

            // Default waardes als er geen details zijn
            double averageSpeed = 0;
            int totalDuration = 0;

            if (ef.RunningSessionDetails != null && ef.RunningSessionDetails.Any())
            {
                averageSpeed = ef.RunningSessionDetails.Average(d => d.IntervalSpeed);
                totalDuration = ef.RunningSessionDetails.Sum(d => d.IntervalTime);
            }

            var runningSession = new RunningSession(
                ef.RunningSessionId,
                MemberMapper.MapToDomain(ef.Member),
                ef.Date,
                averageSpeed,
                totalDuration
            );

            if (ef.RunningSessionDetails != null)
            {
                foreach (var detailEF in ef.RunningSessionDetails)
                {
                    runningSession.AddInterval(
                        RunningSessionDetailMapper.MapToDomain(detailEF, runningSession)
                    );
                }
            }

            return runningSession;
        }

        public static RunningSessionMainEF MapToEF(RunningSession domain, FitnessContext context)
        {
            if (domain == null)
                throw new ArgumentNullException(nameof(domain), "Het RunningSession object mag niet null zijn.");

            var runningSessionEF = new RunningSessionMainEF
            {
                RunningSessionId = domain.RunningSessionId,
                MemberId = domain.Member.MemberId, 
                Date = domain.Date,
                RunningSessionDetails = domain.Intervals
                    .Select(interval => RunningSessionDetailMapper.MapToEF(interval))
                    .ToList()
            };

            return runningSessionEF;
        }
    }
}
