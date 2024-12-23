using System;
using FitnessBL.Model; // Verwijst naar de businesslaag
using FitnessDL.Model; // Verwijst naar de datalaag

namespace FitnessDL.Mapper
{
    public static class MemberMapper
    {
        public static Member MapToDomain(MemberEF ef)
        {
            if (ef == null)
                throw new ArgumentNullException(nameof(ef), "Het MemberEF object mag niet null zijn.");

            return new Member(
                ef.MemberId,
                ef.FirstName,
                ef.LastName,
                ef.Email,
                ef.Address,
                ef.Birthday ?? throw new Exception("Verjaardag mag niet null zijn."),
                ef.MemberType,
                ef.Interests
            );
        }

        public static MemberEF MapToEF(Member domain)
        {
            if (domain == null)
                throw new ArgumentNullException(nameof(domain), "Het Member object mag niet null zijn.");

            return new MemberEF
            {
                MemberId = domain.MemberId,
                FirstName = domain.FirstName,
                LastName = domain.LastName,
                Email = domain.Email,
                Address = domain.Address,
                Birthday = domain.Birthday,
                MemberType = domain.MemberType,
                Interests = domain.Interests
            };
        }
    }
}
