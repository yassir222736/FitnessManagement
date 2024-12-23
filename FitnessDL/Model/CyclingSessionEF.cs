using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace FitnessDL.Model
{
    [Table("cyclingsession")] // Tabelnaam in de database
    public class CyclingSessionEF
    {
        [Key]
        [Column("cyclingsession_id")]
        public int CyclingSessionId { get; set; }

        [Column("date")]
        public DateTime Date { get; set; }

        [Column("duration")]
        public int Duration { get; set; } 

        [Column("avg_watt")]
        public int AvgWatt { get; set; } 

        [Column("max_watt")]
        public int MaxWatt { get; set; } 

        [Column("avg_cadence")]
        public int AvgCadence { get; set; } 

        [Column("max_cadence")]
        public int MaxCadence { get; set; }

        [Column("trainingtype")]
        public string TrainingType { get; set; }

        [Column("comment")]
        public string? Comment { get; set; }

        [Column("member_id")]
        public int MemberId { get; set; }

        [ForeignKey(nameof(MemberId))]
        public MemberEF Member { get; set; }

    }

}