using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace FitnessDL.Model
{
    [Table("runningsession_main")]
    public class RunningSessionMainEF
    {
        [Key]
        [Column("runningsession_id")]
        public int RunningSessionId { get; set; }

        [Column("date")]
        public DateTime Date { get; set; }

        [Column("member_id")]
        public int MemberId { get; set; }

        [ForeignKey(nameof(MemberId))]
        public MemberEF Member { get; set; }

        public ICollection<RunningSessionDetailEF> RunningSessionDetails { get; set; }
    }
}
