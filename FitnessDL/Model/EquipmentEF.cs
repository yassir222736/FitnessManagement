using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace FitnessDL.Model
{
    [Table("Equipment")] // Tabelnaam in de database

    public class EquipmentEF
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("equipment_id")]
        public int EquipmentId { get; set; }

        [Column("device_type")]

        public string DeviceType { get; set; }

        [Column("InMaintenance")]

        public bool InMaintenance { get; set; }

        public ICollection<ReservationDetailEF> ReservationDetails { get; set; } = new List<ReservationDetailEF>();
    }

}