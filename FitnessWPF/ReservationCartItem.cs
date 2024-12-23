using FitnessWPF.Dto;
using System;

namespace FitnessWPF
{
    internal class ReservationCartItem
    {
        public MemberDetailDto Member { get; set; }
        public EquipmentDto Equipment { get; set; }
        public DateTime Date { get; set; }
        public TimeSlotDto TimeSlot { get; set; }
    }
}