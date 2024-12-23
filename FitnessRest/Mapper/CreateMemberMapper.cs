using FitnessBL.Model;
using FitnessRest.Dto;

namespace FitnessRest.Mapper
{
    public static class CreateMemberMapper
    {
        public static Member MapToDomain(CreateMemberDto dto)
        {
            if (dto == null) throw new ArgumentNullException(nameof(dto));

            return new Member(
                dto.FirstName,
                dto.LastName,
                dto.Email,
                dto.Address,
                dto.Birthday,
                dto.MemberType,
                dto.Interests
            );
        }


    }
}
