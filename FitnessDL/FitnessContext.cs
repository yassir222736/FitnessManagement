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

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                // Connection string wordt geconfigureerd via appsettings.json in Program.cs
            }
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

        }

    }
}
