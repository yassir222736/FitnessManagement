using FitnessBL.Model;
using FitnessRest.Dto;

namespace FitnessRest.Mapper
{
    public static class MemberDetailMapper
    {
        public static MemberDetailDto MapToDto(
            Member member,
            IEnumerable<Reservation> reservations,
            IEnumerable<FitnessProgram> programs,
            IEnumerable<CyclingSession> cyclingSessions,
            IEnumerable<RunningSession> runningSessions)
        {
            return new MemberDetailDto
            {
                MemberId = member.MemberId,
                FirstName = member.FirstName,
                LastName = member.LastName,
                Email = member.Email,
                Address = member.Address,
                Birthday = member.Birthday,
                MemberType = member.MemberType,
                Interests = member.Interests,
                Reservations = reservations?.Select(MapReservationToDto).ToList() ?? new(),
                Programs = programs?.Select(MapProgramToDto).ToList() ?? new(),
                CyclingSessions = cyclingSessions?.Select(MapCyclingSessionToDto).ToList() ?? new(),
                RunningSessions = runningSessions?.Select(MapRunningSessionToDto).ToList() ?? new()
            };
        }

        private static ReservationDto MapReservationToDto(Reservation reservation)
        {
            if (reservation == null) return null;

            var firstDetail = reservation.ReservationDetails.FirstOrDefault();

            return new ReservationDto
            {
                ReservationId = reservation.ReservationId,
                MemberId = reservation.Member.MemberId,
                EquipmentId = firstDetail.Equipment?.EquipmentId ?? 0,
                TimeSlotId = firstDetail.TimeSlot?.TimeSlotId ?? 0,
                Date = reservation.Date,
                Status = reservation.Status
            };
        }


        private static FitnessProgramDto MapProgramToDto(FitnessProgram program)
        {
            return new FitnessProgramDto
            {
                ProgramCode = program.ProgramCode,
                Name = program.Name,
                Target = program.Target,
                StartDate = program.StartDate,
                MaxMembers = program.MaxMembers
            };
        }

        private static CyclingSessionDto MapCyclingSessionToDto(CyclingSession session)
        {
            return new CyclingSessionDto
            {
                CyclingSessionId = session.CyclingSessionId,
                MemberId = session.Member.MemberId,
                Date = session.Date,
                Duration = session.Duration,
                AverageWatt = session.AverageWatt,
                MaximumWatt = session.MaximumWatt,
                AverageCadence = session.AverageCadence,
                MaximumCadence = session.MaximumCadence,
                TrainingType = session.TrainingType,
                Comment = session.Comment
            };
        }

        private static RunningSessionDto MapRunningSessionToDto(RunningSession session)
        {
            return new RunningSessionDto
            {
                RunningSessionId = session.RunningSessionId,
                MemberId = session.Member.MemberId,
                Date = session.Date,
                AverageSpeed = session.AverageSpeed,
                Duration = session.Duration,
                Intervals = session.Intervals.Select(i => new RunningSessionDetailDto
                {
                    RunningSessionDetailId = i.RunningSessionDetailId,
                    Speed = i.Speed,
                    IntervalTime = i.IntervalTime
                }).ToList()
            };
        }
    }
}