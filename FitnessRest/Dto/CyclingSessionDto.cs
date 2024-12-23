namespace FitnessRest.Dto
{
    public class CyclingSessionDto
    {
        public int CyclingSessionId { get; set; }
        public int MemberId { get; set; }
        public DateTime Date { get; set; }
        public int Duration { get; set; }
        public int AverageWatt { get; set; }
        public int MaximumWatt { get; set; }
        public int AverageCadence { get; set; }
        public int MaximumCadence { get; set; }
        public string TrainingType { get; set; }
        public string? Comment { get; set; }

    }
}
