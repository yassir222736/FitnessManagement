namespace FitnessRest.Dto
{
    public class RunningSessionDto
    {
        public int RunningSessionId { get; set; }
        public int MemberId { get; set; }
        public DateTime Date { get; set; }
        public double AverageSpeed { get; set; }
        public int Duration { get; set; }
        public List<RunningSessionDetailDto> Intervals { get; set; } = new();

    }
}
