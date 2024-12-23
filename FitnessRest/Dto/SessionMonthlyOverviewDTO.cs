namespace FitnessRest.Dto
{
    public class SessionMonthlyOverviewDTO
    {
        public int Month { get; set; }
        public int Year { get; set; }
        public int TotalSessions { get; set; }
        public Dictionary<string, int> SessionsByType { get; set; }
        public int RunningSessionCount { get; set; }  // Nieuw veld


    }
}
