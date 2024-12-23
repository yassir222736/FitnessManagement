using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FitnessDL.Model
{
    public class MemberEF
    {

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]

        [Column("member_id")]
        public int MemberId { get; set; }

        [Column("first_name")]
        public string FirstName { get; set; }

        [Column("last_name")]
        public string LastName { get; set; }

        [Column("email")]
        public string Email { get; set; }

        [Column("address")]
        public string Address { get; set; }

        [Column("birthday")]
        public DateTime? Birthday { get; set; }

        [Column("interests")]
        public string? Interests { get; set; }

        [Column("membertype")]
        public string MemberType { get; set; }

        public ICollection<ReservationEF> Reservations { get; set; }
        public ICollection<RunningSessionMainEF> RunningSessions { get; set; }
    }

}
