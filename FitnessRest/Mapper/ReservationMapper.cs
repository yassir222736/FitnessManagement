using FitnessBL.Model;
using FitnessRest.Dto;

namespace FitnessRest.Mapper
{
    public class ReservationMapper
    {
        public static ReservationDto MapToDto(Reservation domain)
        {
            if (domain == null) return null;

            var firstDetail = domain.ReservationDetails.FirstOrDefault();

            return new ReservationDto
            {
                ReservationId = domain.ReservationId,
                MemberId = domain.Member.MemberId,
                EquipmentId = firstDetail.Equipment?.EquipmentId ?? 0,
                TimeSlotId = firstDetail.TimeSlot?.TimeSlotId ?? 0,
                Date = domain.Date,
                Status = domain.Status
            };
        }

        public static Reservation MapToDomain(ReservationDto dto, Member member, Equipment equipment, TimeSlot timeSlot)
        {
            if (dto == null) return null;

            var reservation = dto.ReservationId != 0
                ? new Reservation(dto.ReservationId, member, dto.Date)
                : new Reservation(member, dto.Date);

            reservation.AddReservationDetail(timeSlot, equipment);
            return reservation;
        }



    }
}
