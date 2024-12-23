using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FitnessDL.Model
{
    [Table("program")] // Zorg ervoor dat de tabelnaam overeenkomt met de database
    public class ProgramEF
    {
        [Key]
        [Column("programCode")]
        public string ProgramCode { get; set; }

        [Column("name")]
        public string Name { get; set; }

        [Column("target")]
        public string Target { get; set; }

        [Column("startdate")]
        public DateTime StartDate { get; set; }

        [Column("max_members")]
        public int MaxMembers { get; set; }


    }

}
