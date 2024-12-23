namespace FitnessRest.Dto
{
    public class MemberUpdateDto
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string Address { get; set; }
        public string MemberType { get; set; }
        public string? Interests { get; set; }
    }
}
