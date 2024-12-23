namespace FitnessRest.Dto
{
    public class UpdateReservationDto
    {
        public DateTime Date { get; set; }
        public List<ReservationDetailDto> Details { get; set; }
            = new List<ReservationDetailDto>();
    }
}
