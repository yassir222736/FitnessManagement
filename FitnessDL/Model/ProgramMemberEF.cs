using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FitnessDL.Model
{
    [Table("programmembers")] // Zorg dat dit overeenkomt met de tabelnaam in de database
    public class ProgramMemberEF
    {
        [Key]
        [Column("programCode")]
        public string ProgramCode { get; set; }

        [Column("member_id")]
        public int MemberId { get; set; }

        [ForeignKey(nameof(ProgramCode))]
        public ProgramEF Program { get; set; }

        [ForeignKey(nameof(MemberId))]
        public MemberEF Member { get; set; }
    }

}
