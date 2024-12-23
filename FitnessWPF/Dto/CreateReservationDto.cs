using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FitnessWPF.Dto
{
    public class CreateReservationDto
    {
        public int MemberId { get; set; }
        public DateTime Date { get; set; }
        public List<ReservationDetailDto> Details { get; set; } = new List<ReservationDetailDto>();
    }

}
