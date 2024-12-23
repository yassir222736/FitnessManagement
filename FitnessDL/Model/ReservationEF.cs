using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FitnessDL.Model
{
    [Table("Reservation")]
    public class ReservationEF
    {
        [Key]
        [Column("reservation_id")]
        public int ReservationId { get; set; }

        [Column("member_id")]
        public int MemberId { get; set; }

        [ForeignKey(nameof(MemberId))]
        public MemberEF Member { get; set; }

        [Column("date")]
        public DateTime Date { get; set; }

        [Column("status")]
        public string Status { get; set; } = "Active";

        // Navigatieproperty naar de *detail-rijen*:
        public ICollection<ReservationDetailEF> ReservationDetails { get; set; }
            = new List<ReservationDetailEF>();
    }
}
