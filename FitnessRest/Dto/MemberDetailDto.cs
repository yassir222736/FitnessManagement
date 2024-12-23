namespace FitnessRest.Dto
{
    public class MemberDetailDto
    {
        public int MemberId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string Address { get; set; }
        public DateTime Birthday { get; set; }
        public string MemberType { get; set; }
        public string? Interests { get; set; }
        public List<ReservationDto> Reservations { get; set; }
        public List<FitnessProgramDto> Programs { get; set; }
        public List<CyclingSessionDto> CyclingSessions { get; set; }
        public List<RunningSessionDto> RunningSessions { get; set; }

    }
}
