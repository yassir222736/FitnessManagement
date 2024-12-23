using FitnessBL.Model;
using FitnessRest.Dto;

namespace FitnessRest.Mapper
{
    public class CyclingSessionMapper
    {
        public static CyclingSessionDto MapToDto(CyclingSession domain)
        {
            if (domain == null) return null;

            return new CyclingSessionDto
            {
                CyclingSessionId = domain.CyclingSessionId,
                MemberId = domain.Member.MemberId,
                Date = domain.Date,
                Duration = domain.Duration,
                AverageWatt = domain.AverageWatt,
                MaximumWatt = domain.MaximumWatt,
                AverageCadence = domain.AverageCadence,
                MaximumCadence = domain.MaximumCadence,
                TrainingType = domain.TrainingType,
                Comment = domain.Comment
            };
        }

        public static CyclingSession MapToDomain(CyclingSessionDto dto, Member member)
        {
            if (dto == null) return null;

            return new CyclingSession(
                dto.CyclingSessionId,
                member,
                dto.Date,
                dto.Duration,
                dto.AverageWatt,
                dto.MaximumWatt,
                dto.AverageCadence,
                dto.MaximumCadence,
                dto.TrainingType,
                dto.Comment
            );
        }

    }
}
