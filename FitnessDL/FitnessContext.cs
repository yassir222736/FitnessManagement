using FitnessDL.Model;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FitnessDL
{
    public class FitnessContext : DbContext
    {
        public FitnessContext(DbContextOptions<FitnessContext> options)
             : base(options)
        {
        }

        public DbSet<MemberEF> Members { get; set; }
        public DbSet<ReservationEF> Reservations { get; set; }
        public DbSet<EquipmentEF> Equipments { get; set; }
        public DbSet<TimeSlotEF> TimeSlots { get; set; }
        public DbSet<ProgramEF> Programs { get; set; }
        public DbSet<RunningSessionMainEF> RunningSessionsMain { get; set; }
        public DbSet<RunningSessionDetailEF> RunningSessionsDetails { get; set; }
        public DbSet<CyclingSessionEF> CyclingSessions { get; set; }
        public DbSet<ProgramMemberEF> ProgramMembers { get; set; }
        public DbSet<ReservationDetailEF> ReservationDetails { get; set; }

        //onconfiguring
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(@"Data Source=LENOVOYSR\SQLEXPRESS;Initial Catalog=fitnessdbtest;Integrated Security=True;Encrypt=True;Trust Server Certificate=True;");

        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

        }

    }
}
