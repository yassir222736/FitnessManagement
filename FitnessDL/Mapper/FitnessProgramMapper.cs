using System;
using FitnessBL.Model; // Verwijst naar de businesslaag
using FitnessDL.Model; // Verwijst naar de datalaag

namespace FitnessDL.Mapper
{
    public static class FitnessProgramMapper
    {
        public static FitnessProgram MapToDomain(ProgramEF ef)
        {

            return new FitnessProgram(
                ef.ProgramCode,
                ef.Name,
                ef.Target,
                ef.StartDate,
                ef.MaxMembers
            );
        }

        public static ProgramEF MapToEF(FitnessProgram domain)
        {

            return new ProgramEF
            {
                ProgramCode = domain.ProgramCode,
                Name = domain.Name,
                Target = domain.Target,
                StartDate = domain.StartDate,
                MaxMembers = domain.MaxMembers
            };
        }
    }
}
