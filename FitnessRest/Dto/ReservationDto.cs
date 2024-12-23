namespace FitnessRest.Dto
{
    public class ReservationDto
    {
        public int ReservationId { get; set; }
        public int MemberId { get; set; }
        public int EquipmentId { get; set; } //string url met id en naam apparatuur
        public DateTime Date { get; set; }
        public int TimeSlotId { get; set; }//de string met uur bijv 9-10
        public string Status { get; set; } = "Active";

    }
}
