using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FitnessDL.Model
{
    [Table("Reservation_Detail")] // Of hoe je tabel heet in de DB
    public class ReservationDetailEF
    {
        [Key]
        [Column("reservation_detail_id")]
        public int ReservationDetailId { get; set; }

        [Column("reservation_id")]
        public int ReservationId { get; set; }

        // Koppeling naar de 'hoofdtabel' ReservationEF
        [ForeignKey(nameof(ReservationId))]
        public ReservationEF Reservation { get; set; }

        [Column("equipment_id")]
        public int EquipmentId { get; set; }

        [ForeignKey(nameof(EquipmentId))]
        public EquipmentEF Equipment { get; set; }

        [Column("time_slot_id")]
        public int TimeSlotId { get; set; }

        [ForeignKey(nameof(TimeSlotId))]
        public TimeSlotEF TimeSlot { get; set; }
    }
}
