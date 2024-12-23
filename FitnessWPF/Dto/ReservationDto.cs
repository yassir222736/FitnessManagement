using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FitnessWPF.Dto
{
    public class ReservationDto
    {
        public int ReservationId { get; set; }
        public int MemberId { get; set; }
        public DateTime Date { get; set; }
        public string Status { get; set; }
        public List<ReservationDetailDto> Details { get; set; } = new List<ReservationDetailDto>();
    }

}
