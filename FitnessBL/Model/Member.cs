using FitnessBL.Exceptions;

namespace FitnessBL.Model
{
    public class Member
    {
        private string _firstName;
        private string _lastName;
        private string _email;
        private string _address;
        private string _memberType;

        public int MemberId { get; set; }

        public string FirstName
        {
            get => _firstName;
            private set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new DomeinException("Voornaam mag niet leeg zijn.");
                _firstName = value;
            }
        }

        public string LastName
        {
            get => _lastName;
            private set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new DomeinException("Achternaam mag niet leeg zijn.");
                _lastName = value;
            }
        }

        public string Email
        {
            get => _email;
            private set
            {
                if (string.IsNullOrWhiteSpace(value) || !value.Contains("@"))
                    throw new DomeinException("Ongeldig e-mailadres.");
                _email = value;
            }
        }

        public string Address
        {
            get => _address;
            private set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new DomeinException("Adres mag niet leeg zijn.");
                _address = value;
            }
        }

        public DateTime Birthday { get; private set; }

        public string MemberType
        {
            get => _memberType;
            private set
            {
                if (string.IsNullOrWhiteSpace(value) || !(value == "Bronze" || value == "Silver" || value == "Gold"))
                    throw new DomeinException("MemberType moet 'Bronze', 'Silver' of 'Gold' zijn.");
                _memberType = value;
            }
        }

        public string? Interests { get; private set; }

        public Member(int memberId, string firstName, string lastName, string email, string address, DateTime birthday, string memberType, string? interests = null)
        {
            MemberId = memberId;
            FirstName = firstName;
            LastName = lastName;
            Email = email;
            Address = address;
            Birthday = birthday;
            MemberType = memberType;
            Interests = interests;
        }
        public Member(string firstName, string lastName, string email, string address, DateTime birthday, string memberType, string? interests = null)
        {
            FirstName = firstName;
            LastName = lastName;
            Email = email;
            Address = address;
            Birthday = birthday;
            MemberType = memberType;
            Interests = interests;
        }


        public void UpdateMemberDetails(string firstName, string lastName, string email, string address, string memberType, string? interests = null)
        {
            FirstName = firstName;
            LastName = lastName;
            Email = email;
            Address = address;
            MemberType = memberType;
            Interests = interests;
        }
    }

}
