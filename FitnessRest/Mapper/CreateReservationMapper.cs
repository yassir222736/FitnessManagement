using FitnessBL.Model;
using FitnessRest.Dto;

namespace FitnessRest.Mapper
{
    public class CreateReservationMapper
    {
        public static Reservation MapToDomain(CreateReservationDto dto, Member member)
        {
            if (dto == null) return null;
            return new Reservation(member, dto.Date);
        }

    }
}
