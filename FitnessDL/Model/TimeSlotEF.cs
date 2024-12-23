using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace FitnessDL.Model
{
    [Table("time_slot")]
    public class TimeSlotEF
    {
        [Key]
        [Column("time_slot_id")]
        public int TimeSlotId { get; set; }

        [Column("start_time")]
        public int StartTime { get; set; }

        [Column("end_time")]
        public int EndTime { get; set; }

        [Column("part_of_day")]
        public string PartOfDay { get; set; }

        public ICollection<ReservationDetailEF> ReservationDetails { get; set; }
    }
}