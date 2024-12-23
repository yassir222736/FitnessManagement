namespace FitnessRest.Dto
{
    public class UpdateFitnessProgramDto
    {
        public string Name { get; set; }
        public string Target { get; set; }
        public DateTime StartDate { get; set; }
        public int MaxMembers { get; set; }

    }
}
