using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace FitnessDL.Model
{
    [Table("runningsession_detail")] 

    public class RunningSessionDetailEF
    {
        [Key]
        [Column("seq_nr")]
        public int SeqNr { get; set; }

        [Column("runningsession_id")]
        public int RunningSessionId { get; set; }

        [Column("interval_time")]
        public int IntervalTime { get; set; }

        [Column("interval_speed")]
        public double IntervalSpeed { get; set; }
        [ForeignKey(nameof(RunningSessionId))] // Verwijst expliciet naar de foreign key kolom

        public RunningSessionMainEF RunningSessionMain { get; set; }

    }

}