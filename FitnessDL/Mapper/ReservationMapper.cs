using FitnessBL.Model;
using FitnessDL.Model;

namespace FitnessDL.Mapper
{
    public static class ReservationMapper
    {
        public static Reservation MapToDomain(ReservationEF ef)
        {
            if (ef == null)
                throw new Exception("ReservationEF mag niet null zijn.");
            if (ef.Member == null)
                throw new Exception($"Member met ID {ef.MemberId} bestaat niet.");

            // Maak de domein 'Reservation'
            var domainReservation = new Reservation(
                ef.ReservationId,
                MemberMapper.MapToDomain(ef.Member),
                ef.Date,
                        isExisting: true 

            );

            // Status
            if (ef.Status == "Cancelled")
                domainReservation.Cancel();

            // Hier mappen we elk detailrecord (reservation_detail)
            if (ef.ReservationDetails != null)
            {
                foreach (var detailEF in ef.ReservationDetails)
                {
                    if (detailEF.Equipment == null)
                        throw new Exception($"Equipment {detailEF.EquipmentId} ontbreekt in detail {detailEF.ReservationDetailId}.");

                    if (detailEF.TimeSlot == null)
                        throw new Exception($"TimeSlot {detailEF.TimeSlotId} ontbreekt in detail {detailEF.ReservationDetailId}.");

                    // Domein maken van detail:
                    var domainEquipment = EquipmentMapper.MapToDomain(detailEF.Equipment);
                    var domainTimeSlot = TimeSlotMapper.MapToDomain(detailEF.TimeSlot);

                    // Toevoegen aan de domeinreservatie:
                    domainReservation.AddReservationDetail(domainTimeSlot, domainEquipment);
                }
            }

            return domainReservation;
        }
            


        public static ReservationEF MapToEF(Reservation domain)
        {
            if (domain == null)
                throw new Exception("Reservation mag niet null zijn.");

            // Hoofdrecord opbouwen
            var reservationEF = new ReservationEF
            {
                ReservationId = domain.ReservationId,
                MemberId = domain.Member.MemberId,
                Date = domain.Date,
                Status = domain.Status
            };

            // Nu de detailrecords
            foreach (var (timeSlot, equipment) in domain.ReservationDetails)
            {
                var detailEF = new ReservationDetailEF
                {
                    EquipmentId = equipment.EquipmentId,
                    TimeSlotId = timeSlot.TimeSlotId
                    // 'ReservationId' wordt automatisch gezet wanneer EF
                    // de relatie legt, of je vult het hier direct in.
                };

                reservationEF.ReservationDetails.Add(detailEF);
            }

            return reservationEF;
        }
    }
}

