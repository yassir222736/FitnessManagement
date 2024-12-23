namespace FitnessRest.Dto
{
    public class CreateReservationDto
    {
        public int MemberId { get; set; }
        public DateTime Date { get; set; }

        // Vervang de enkele EquipmentId/StartTime door een hele lijst detailrecords
        public List<ReservationDetailDto> Details { get; set; } = new List<ReservationDetailDto>();
    }

}
