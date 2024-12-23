using FitnessBL.Exceptions;
using FitnessBL.Interfaces;
using FitnessBL.Model;
using FitnessDL.Mapper;
using FitnessDL.Model;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace FitnessDL.Repository
{
    public class FitnessRepository : IFitnessRepository
    {
        private readonly FitnessContext _context;

        public FitnessRepository(FitnessContext context)
        {
            _context = context;
        }

        // *** Members ***
        public IEnumerable<Member> GetAllMembers()
        {
            return _context.Members.Select(m => MemberMapper.MapToDomain(m)).ToList();
        }

        public Member? GetMemberById(int memberId)
        {
            var efMember = _context.Members.FirstOrDefault(m => m.MemberId == memberId);
            return efMember == null ? null : MemberMapper.MapToDomain(efMember);
        }

        public void AddMember(Member member)
        {
            var efMember = MemberMapper.MapToEF(member);
            _context.Members.Add(efMember);
            _context.SaveChanges();
            member.MemberId = efMember.MemberId;

        }

        public void UpdateMember(Member member)
        {
            var efMember = _context.Members.FirstOrDefault(m => m.MemberId == member.MemberId);
            if (efMember == null)
            {
                throw new Exception($"Member met ID {member.MemberId} niet gevonden.");
            }

            // Velden bijwerken
            efMember.FirstName = member.FirstName;
            efMember.LastName = member.LastName;
            efMember.Email = member.Email;
            efMember.Address = member.Address;
            efMember.Birthday = member.Birthday;
            efMember.MemberType = member.MemberType;
            efMember.Interests = member.Interests;

            _context.SaveChanges();
        }



        // *** Fitness Programs ***
        public IEnumerable<FitnessProgram> GetAllFitnessPrograms()
        {
            return _context.Programs.Select(p => FitnessProgramMapper.MapToDomain(p)).ToList();
        }

        public FitnessProgram? GetFitnessProgramByCode(string programCode)
        {
            var efProgram = _context.Programs.FirstOrDefault(fp => fp.ProgramCode == programCode);
            return efProgram == null ? null : FitnessProgramMapper.MapToDomain(efProgram);
        }

        public void AddFitnessProgram(FitnessProgram program)
        {
            var efProgram = FitnessProgramMapper.MapToEF(program);
            _context.Programs.Add(efProgram);
            _context.SaveChanges();
        }

        public void UpdateFitnessProgram(FitnessProgram program)
        {
            var existingProgram = _context.Programs
                .FirstOrDefault(p => p.ProgramCode == program.ProgramCode);

            if (existingProgram == null)
                throw new Exception($"Programma met code {program.ProgramCode} bestaat niet.");

            // Update de velden van het bestaande programma
            existingProgram.Name = program.Name;
            existingProgram.Target = program.Target;
            existingProgram.StartDate = program.StartDate;
            existingProgram.MaxMembers = program.MaxMembers;

            _context.SaveChanges();
        }
        public IEnumerable<FitnessProgram> GetProgramsByMemberId(int memberId)
        {
            return _context.ProgramMembers
                .Include(pm => pm.Program)
                .Where(pm => pm.MemberId == memberId)
                .Select(pm => FitnessProgramMapper.MapToDomain(pm.Program))
                .ToList();
        }



        // *** Equipment ***
        public IEnumerable<Equipment> GetAllEquipment()
        {
            return _context.Equipments.Select(e => EquipmentMapper.MapToDomain(e)).ToList();
        }

        public Equipment? GetEquipmentById(int equipmentId)
        {
            var efEquipment = _context.Equipments.FirstOrDefault(e => e.EquipmentId == equipmentId);
            return efEquipment == null ? null : EquipmentMapper.MapToDomain(efEquipment);
        }

        public void AddEquipment(Equipment equipment)
        {
            var efEquipment = EquipmentMapper.MapToEF(equipment);
            _context.Equipments.Add(efEquipment);
            _context.SaveChanges();
            equipment.EquipmentId = efEquipment.EquipmentId;
        }

        public void UpdateEquipment(Equipment equipment)
        {
            var efEquipment = EquipmentMapper.MapToEF(equipment);
            _context.Equipments.Update(efEquipment);
            _context.SaveChanges();
        }

        public void SetEquipmentInMaintenance(int equipmentId, bool inMaintenance)
        {
            var equipment = _context.Equipments.FirstOrDefault(e => e.EquipmentId == equipmentId);
            if (equipment == null)
                throw new Exception($"Equipment met ID {equipmentId} bestaat niet.");


            equipment.InMaintenance = inMaintenance;
            _context.SaveChanges();

            if (inMaintenance)
            {
                CancelFutureReservations(equipmentId);
            }
        }



        // *** Reservations ***
        // *** GET ALL ***
        public IEnumerable<Reservation> GetAllReservations()
        {
            return _context.Reservations
                .Include(r => r.Member)
                .Include(r => r.ReservationDetails)
                    .ThenInclude(rd => rd.Equipment)
                .Include(r => r.ReservationDetails)
                    .ThenInclude(rd => rd.TimeSlot)
                .Select(r => ReservationMapper.MapToDomain(r))
                .ToList();
        }

        // *** GET BY ID ***
        public Reservation? GetReservationById(int reservationId)
        {
            var efReservation = _context.Reservations
                .Include(r => r.Member)
                .Include(r => r.ReservationDetails)
                    .ThenInclude(rd => rd.Equipment)
                .Include(r => r.ReservationDetails)
                    .ThenInclude(rd => rd.TimeSlot)
                .FirstOrDefault(r => r.ReservationId == reservationId);

            return efReservation == null
                ? null
                : ReservationMapper.MapToDomain(efReservation);
        }

        // *** GET TIMESLOT BY STARTTIME ***
        public TimeSlot? GetTimeSlotByStartTime(int startTime)
        {
            var timeSlotEF = _context.TimeSlots
                .FirstOrDefault(t => t.StartTime == startTime);

            return timeSlotEF == null ? null : TimeSlotMapper.MapToDomain(timeSlotEF);
        }

        // *** ADD RESERVATION ***
        public void AddReservation(Reservation domainReservation)
        {
            // 1) Haal alle bestaande (actieve) reservaties van deze member, op dezelfde dag
            var sameDayReservations = _context.Reservations
                .Include(r => r.ReservationDetails)
                    .ThenInclude(rd => rd.TimeSlot)
                .Where(r => r.MemberId == domainReservation.Member.MemberId
                         && r.Date.Date == domainReservation.Date.Date
                         && r.Status == "Active")
                .ToList();

            // Verzamel ALLE timeslots uit de detailrecords die deze klant al in bezit heeft
            var allExistingSlots = sameDayReservations
                .SelectMany(r => r.ReservationDetails) // flatten
                .ToList();

            // 2) Check ‘max 4 timeslots per dag’
            int alreadyUsedSlots = allExistingSlots.Count;
            int newSlotsCount = domainReservation.ReservationDetails.Count;
            if (alreadyUsedSlots + newSlotsCount > 4)
            {
                throw new DomeinException("Maximaal 4 tijdsloten per dag toegestaan.");
            }

            // 3) Check ‘max 2 opeenvolgende slots per toestel’
            //    per toestel in de nieuwe reservatiedetails
            foreach (var groupByEquipment in domainReservation
                .ReservationDetails
                .GroupBy(d => d.Equipment.EquipmentId))
            {
                int equipmentId = groupByEquipment.Key;

                // alle bestaande timeslots voor *deze* equipment
                var existingTimesForEquipment = allExistingSlots
                    .Where(rd => rd.EquipmentId == equipmentId)
                    .Select(rd => rd.TimeSlot.StartTime)
                    .ToList();

                // de nieuwe timeslots voor deze equipment
                var newTimesForEquipment = groupByEquipment
                    .Select(d => d.TimeSlot.StartTime.Hour)
                    .ToList();

                // Combineer & sorteer
                existingTimesForEquipment.AddRange(newTimesForEquipment);
                existingTimesForEquipment.Sort();

                // Check of er 3 opeenvolgende uren in zitten
                for (int i = 0; i < existingTimesForEquipment.Count - 2; i++)
                {
                    int t1 = existingTimesForEquipment[i];
                    int t2 = existingTimesForEquipment[i + 1];
                    int t3 = existingTimesForEquipment[i + 2];

                    if (t2 == t1 + 1 && t3 == t2 + 1)
                    {
                        throw new DomeinException(
                            "Een specifiek toestel kan maximaal 2 opeenvolgende tijdsloten worden gereserveerd."
                        );
                    }
                }
            }

            // 4) Maak de hoofdreservering (ReservationEF)
            var reservationEF = new ReservationEF
            {
                MemberId = domainReservation.Member.MemberId,
                Date = domainReservation.Date,
                Status = domainReservation.Status,
            };

            // 5) Voor elke (TimeSlot, Equipment) in domain → 1 detailrecord
            foreach (var (timeSlot, equipment) in domainReservation.ReservationDetails)
            {
                var detailEF = new ReservationDetailEF
                {
                    EquipmentId = equipment.EquipmentId,
                    TimeSlotId = timeSlot.TimeSlotId
                };
                reservationEF.ReservationDetails.Add(detailEF);
            }

            // 6) Opslaan
            _context.Reservations.Add(reservationEF);
            _context.SaveChanges();

            // 7) PK doorgeven
            domainReservation.ReservationId = reservationEF.ReservationId;
        }

        // *** UPDATE RESERVATION ***
        public void UpdateReservation(Reservation domainReservation)
        {
            var existingReservationEF = _context.Reservations
                .Include(r => r.ReservationDetails)
                .FirstOrDefault(r => r.ReservationId == domainReservation.ReservationId);

            if (existingReservationEF == null)
                throw new DomeinException($"Reservatie met ID {domainReservation.ReservationId} bestaat niet.");

            // (Eventueel checks zoals in AddReservation)

            // Leeg de bestaande detailrecords
            existingReservationEF.ReservationDetails.Clear();

            // Pas de hoofdtabel aan
            existingReservationEF.MemberId = domainReservation.Member.MemberId;
            existingReservationEF.Date = domainReservation.Date;
            existingReservationEF.Status = domainReservation.Status;

            // Voeg de nieuwe details toe
            foreach (var (timeSlot, equipment) in domainReservation.ReservationDetails)
            {
                var detailEF = new ReservationDetailEF
                {
                    EquipmentId = equipment.EquipmentId,
                    TimeSlotId = timeSlot.TimeSlotId
                };
                existingReservationEF.ReservationDetails.Add(detailEF);
            }

            _context.SaveChanges();
        }

        // *** DELETE RESERVATION ***
        public void DeleteReservation(int reservationId)
        {
            var reservationEF = _context.Reservations
                .Include(r => r.ReservationDetails)
                .FirstOrDefault(r => r.ReservationId == reservationId);

            if (reservationEF != null)
            {
                // Als cascade delete niet geconfigureerd is, detailrecords expliciet verwijderen:
                _context.ReservationDetails.RemoveRange(reservationEF.ReservationDetails);

                _context.Reservations.Remove(reservationEF);
                _context.SaveChanges();
            }
        }

        // *** IS RESERVATION POSSIBLE? (Simpel voorbeeld) ***
        public bool IsReservationPossible(int equipmentId, DateTime date, IEnumerable<TimeSlot> newTimeSlots)
        {
            // alle detailrecords voor 'equipmentId' op 'date'
            var existingDetails = _context.Reservations
                .Include(r => r.ReservationDetails)
                .Where(r => r.Date.Date == date.Date && r.Status == "Active")
                .SelectMany(r => r.ReservationDetails)
                .Where(rd => rd.EquipmentId == equipmentId)
                .ToList();

            // Check of er een overlap is
            foreach (var ts in newTimeSlots)
            {
                int stHour = ts.StartTime.Hour;
                if (existingDetails.Any(ed => ed.TimeSlot.StartTime == stHour))
                {
                    // Reeds bezet
                    return false;
                }
            }

            return true;
        }

        // *** GET BY DATE + MEMBER ***
        public IEnumerable<Reservation> GetReservationsByDateAndMember(DateTime date, int memberId)
        {
            return _context.Reservations
                .Include(r => r.Member)
                .Include(r => r.ReservationDetails).ThenInclude(rd => rd.Equipment)
                .Include(r => r.ReservationDetails).ThenInclude(rd => rd.TimeSlot)
                .Where(r => r.MemberId == memberId
                         && r.Date.Date == date.Date
                         && r.Status == "Active")
                .Select(r => ReservationMapper.MapToDomain(r))
                .ToList();
        }

        // *** GET BY DATE + EQUIPMENT ***
        public IEnumerable<Reservation> GetReservationsByDateAndEquipment(DateTime date, int equipmentId)
        {
            return _context.Reservations
                .Include(r => r.Member)
                .Include(r => r.ReservationDetails).ThenInclude(rd => rd.Equipment)
                .Include(r => r.ReservationDetails).ThenInclude(rd => rd.TimeSlot)
                .Where(r => r.Date.Date == date.Date
                         && r.Status == "Active"
                         && r.ReservationDetails.Any(rd => rd.EquipmentId == equipmentId))
                .Select(r => ReservationMapper.MapToDomain(r))
                .ToList();
        }

        // *** CANCEL FUTURE RESERVATIONS (bv. bij toestel in onderhoud) ***
        private void CancelFutureReservations(int equipmentId)
        {
            var today = DateTime.Now.Date;

            var reservations = _context.Reservations
                .Include(r => r.ReservationDetails)
                .Where(r => r.Date.Date > today
                         && r.ReservationDetails.Any(rd => rd.EquipmentId == equipmentId))
                .ToList();

            foreach (var reservation in reservations)
            {
                reservation.Status = "Cancelled";
            }

            _context.SaveChanges();
        }






        // *** Cycling Sessions ***
        public IEnumerable<CyclingSession> GetAllCyclingSessions()
        {
            return _context.CyclingSessions
                .Include(cs => cs.Member)
                .Select(cs => CyclingSessionMapper.MapToDomain(cs, _context))
                .ToList();
        }

        public CyclingSession? GetCyclingSessionById(int cyclingSessionId)
        {
            var efSession = _context.CyclingSessions
                .Include(cs => cs.Member)  
                .FirstOrDefault(cs => cs.CyclingSessionId == cyclingSessionId);

            return efSession == null ? null : CyclingSessionMapper.MapToDomain(efSession, _context);
        }

        public void AddCyclingSession(CyclingSession cyclingSession)
        {
            var efSession = CyclingSessionMapper.MapToEF(cyclingSession, _context);
            _context.CyclingSessions.Add(efSession);
            _context.SaveChanges();
        }

        // In je Repository
        public IEnumerable<CyclingSession> GetCyclingSessionsByMemberId(int memberId)
        {
            return _context.CyclingSessions
                .Include(cs => cs.Member)  
                .Where(cs => cs.MemberId == memberId)
                .ToList()  
                .Select(cs => CyclingSessionMapper.MapToDomain(cs, _context));
        }
        // *** Running Sessions ***
        public IEnumerable<RunningSession> GetAllRunningSessions()
        {
            return _context.RunningSessionsMain
                .Include(rs => rs.Member)
                .Include(rs => rs.RunningSessionDetails)
                .Select(rs => RunningSessionMapper.MapToDomain(rs, _context))
                .ToList();
        }

        public RunningSession? GetRunningSessionById(int runningSessionId)
        {
            var efSession = _context.RunningSessionsMain
                .Include(rs => rs.Member) 
                .Include(rs => rs.RunningSessionDetails) 
                .FirstOrDefault(rs => rs.RunningSessionId == runningSessionId);

            return efSession == null ? null : RunningSessionMapper.MapToDomain(efSession, _context);
        }

        public void AddRunningSession(RunningSession runningSession)
        {
            var efSession = RunningSessionMapper.MapToEF(runningSession, _context);
            _context.RunningSessionsMain.Add(efSession);
            _context.SaveChanges();
        }

        public IEnumerable<RunningSessionDetail> GetRunningSessionDetailsBySessionId(int runningSessionId)
        {
            var runningSessionEF = _context.RunningSessionsMain
                .Include(rs => rs.RunningSessionDetails)
                .FirstOrDefault(rs => rs.RunningSessionId == runningSessionId);

            if (runningSessionEF == null)
                throw new Exception($"RunningSession met ID {runningSessionId} bestaat niet.");

            var runningSession = RunningSessionMapper.MapToDomain(runningSessionEF, _context);

            // Map elk detail
            return runningSessionEF.RunningSessionDetails
                .Select(rsd => RunningSessionDetailMapper.MapToDomain(rsd, runningSession))
                .ToList();
        }


        public void AddRunningSessionDetail(RunningSessionDetail detail)
        {
            var efDetail = RunningSessionDetailMapper.MapToEF(detail); 
            _context.RunningSessionsDetails.Add(efDetail);
            _context.SaveChanges();
        }
        public IEnumerable<RunningSession> GetRunningSessionsByMemberId(int memberId)
        {
            return _context.RunningSessionsMain
                .Include(rs => rs.Member)  
                .Include(rs => rs.RunningSessionDetails)
                .Where(rs => rs.MemberId == memberId)
                .ToList()  
                .Select(rs => RunningSessionMapper.MapToDomain(rs, _context));
        }


        public IEnumerable<Reservation> GetReservationsByMemberId(int memberId)
        {
            return _context.Reservations
                .Include(r => r.Member)
                .Include(r => r.ReservationDetails)
                    .ThenInclude(rd => rd.Equipment)
                .Include(r => r.ReservationDetails)
                    .ThenInclude(rd => rd.TimeSlot)
                .Where(r => r.MemberId == memberId)
                .Select(r => ReservationMapper.MapToDomain(r))
                .ToList();
        }

        public IEnumerable<CyclingSession> GetSessionsByMemberAndMonth(int memberId, int year, int month)
        {
            var sessions = _context.CyclingSessions
                .Include(cs => cs.Member)  
                .Where(cs => cs.MemberId == memberId &&
                            cs.Date.Year == year &&
                            cs.Date.Month == month)
                .ToList() 
                .Select(cs => CyclingSessionMapper.MapToDomain(cs, _context));

            return sessions ?? Enumerable.Empty<CyclingSession>();
        }

        public IEnumerable<RunningSession> GetRunningSessionsByMemberAndMonth(int memberId, int year, int month)
        {
            return _context.RunningSessionsMain
                .Include(rs => rs.RunningSessionDetails)
                .Where(rs => rs.MemberId == memberId &&
                            rs.Date.Year == year &&
                            rs.Date.Month == month)
                .Select(rs => RunningSessionMapper.MapToDomain(rs, _context))
                .ToList();
        }

        public Dictionary<string, int> GetSessionCountByTrainingType(int memberId, int year, int month)
        {
            var cyclingSessions = _context.CyclingSessions
                .Where(cs => cs.MemberId == memberId &&
                            cs.Date.Year == year &&
                            cs.Date.Month == month)
                .GroupBy(cs => cs.TrainingType)
                .ToDictionary(g => g.Key, g => g.Count());

            return cyclingSessions;
        }

        public TimeSlot? GetTimeSlotById(int timeSlotId)
        {
            var efTimeSlot = _context.TimeSlots
                .FirstOrDefault(t => t.TimeSlotId == timeSlotId);

            return efTimeSlot == null ? null : TimeSlotMapper.MapToDomain(efTimeSlot);
        }



    }
}
