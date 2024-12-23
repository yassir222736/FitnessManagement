using FitnessBL.Model;
using FitnessRest.Dto;

namespace FitnessRest.Mapper
{
    public static class RunningSessionMapper
    {
        public static RunningSessionDto MapToDto(RunningSession domain)
        {
            if (domain == null) return null;

            var dto = new RunningSessionDto
            {
                RunningSessionId = domain.RunningSessionId,
                MemberId = domain.Member.MemberId,
                Date = domain.Date,
                AverageSpeed = domain.AverageSpeed,
                Duration = domain.Duration,
                Intervals = domain.Intervals.Select(i => new RunningSessionDetailDto
                {
                    RunningSessionDetailId = i.RunningSessionDetailId,
                    Speed = i.Speed,
                    IntervalTime = i.IntervalTime
                }).ToList()
            };

            return dto;
        }

        public static RunningSession MapToDomain(RunningSessionDto dto, Member member)
        {
            if (dto == null) return null;

            var runningSession = new RunningSession(
                dto.RunningSessionId,
                member,
                dto.Date,
                dto.AverageSpeed,
                dto.Duration
            );

            foreach (var intervalDto in dto.Intervals)
            {
                var interval = new RunningSessionDetail(
                    intervalDto.RunningSessionDetailId,
                    runningSession,
                    intervalDto.Speed,
                    intervalDto.IntervalTime
                );
                runningSession.AddInterval(interval);
            }

            return runningSession;
        }
    }
}
