using FitnessBL.Model;
using FitnessRest.Dto;

namespace FitnessRest.Mapper
{
    public class FitnessProgramMapper
    {
        public static FitnessProgramDto MapToDto(FitnessProgram domain)
        {
            if (domain == null) return null;

            return new FitnessProgramDto
            {
                ProgramCode = domain.ProgramCode,
                Name = domain.Name,
                Target = domain.Target,
                StartDate = domain.StartDate,
                MaxMembers = domain.MaxMembers
            };
        }

        public static FitnessProgram MapToDomain(FitnessProgramDto dto)
        {
            if (dto == null) return null;

            return new FitnessProgram(
                dto.ProgramCode,
                dto.Name,
                dto.Target,
                dto.StartDate,
                dto.MaxMembers
            );
        }

    }
}
