namespace FitnessRest.Dto
{
    public class SessionStatisticsDTO
    {
        public int TotalSessions { get; set; }
        public int TotalDuration { get; set; }
        public int LongestSession { get; set; }
        public int ShortestSession { get; set; }
        public double AverageSessionDuration { get; set; }

    }
}
