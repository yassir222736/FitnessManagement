using FitnessBL.Exceptions;
using FitnessBL.Interfaces;
using FitnessBL.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FitnessBL.Services
{
    public class FitnessService
    {
        private readonly IFitnessRepository _fitnessRepository;

        public FitnessService(IFitnessRepository fitnessRepository)
        {
            _fitnessRepository = fitnessRepository;
        }

        // *** Member Functionalities ***
        public IEnumerable<Member> GetAllMembers()
        {
            var members = _fitnessRepository.GetAllMembers();
            if (members == null) throw new DomeinException("Geen leden gevonden.");
            return members;
        }

        public Member GetMemberById(int memberId)
        {
            var member = _fitnessRepository.GetMemberById(memberId);
            if (member == null) throw new DomeinException($"Lid met ID {memberId} niet gevonden.");
            return member;
        }

        public void AddMember(Member member)
        {
            if (member == null) throw new DomeinException("Het lid mag niet null zijn.");
            _fitnessRepository.AddMember(member);
        }

        public void UpdateMember(Member member)
        {
            if (member == null) throw new DomeinException("Het lid mag niet null zijn.");
            _fitnessRepository.UpdateMember(member);
        }

        // *** Fitness Program Functionalities ***
        public IEnumerable<FitnessProgram> GetAllFitnessPrograms()
        {
            var programs = _fitnessRepository.GetAllFitnessPrograms();
            if (programs == null) throw new DomeinException("Geen programma's gevonden.");
            return programs;
        }

        public FitnessProgram GetFitnessProgramByCode(string programCode)
        {
            if (string.IsNullOrWhiteSpace(programCode))
                throw new DomeinException("Programmacode mag niet leeg zijn.");

            var program = _fitnessRepository.GetFitnessProgramByCode(programCode);
            if (program == null) throw new DomeinException($"Programma met code {programCode} niet gevonden.");
            return program;
        }

        public void AddFitnessProgram(FitnessProgram program)
        {
            if (program == null) throw new DomeinException("Het programma mag niet null zijn.");
            _fitnessRepository.AddFitnessProgram(program);
        }

        public void UpdateFitnessProgram(FitnessProgram program)
        {
            if (program == null) throw new DomeinException("Het programma mag niet null zijn.");
            _fitnessRepository.UpdateFitnessProgram(program);
        }
        public IEnumerable<FitnessProgram> GetProgramsByMemberId(int memberId)
        {
            return _fitnessRepository.GetProgramsByMemberId(memberId);
        }


        // *** Equipment Functionalities ***
        public IEnumerable<Equipment> GetAllEquipment()
        {
            var equipment = _fitnessRepository.GetAllEquipment();
            if (equipment == null) throw new DomeinException("Geen toestellen gevonden.");
            return equipment;
        }

        public Equipment GetEquipmentById(int equipmentId)
        {
            var equipment = _fitnessRepository.GetEquipmentById(equipmentId);
            if (equipment == null) throw new DomeinException($"Toestel met ID {equipmentId} niet gevonden.");
            return equipment;
        }

        public void AddEquipment(Equipment equipment)
        {
            if (equipment == null) throw new DomeinException("Het toestel mag niet null zijn.");
            _fitnessRepository.AddEquipment(equipment);
        }

        public void UpdateEquipment(Equipment equipment)
        {
            if (equipment == null) throw new DomeinException("Het toestel mag niet null zijn.");
            _fitnessRepository.UpdateEquipment(equipment);
        }

        public void SetEquipmentInMaintenance(int equipmentId, bool inMaintenance)
        {
            var equipment = _fitnessRepository.GetEquipmentById(equipmentId);
            if (equipment == null) throw new DomeinException($"Toestel met ID {equipmentId} niet gevonden.");
            _fitnessRepository.SetEquipmentInMaintenance(equipmentId, inMaintenance);
        }

        // *** Reservations Functionalities ***
        public void AddReservation(Reservation reservation)
        {
            if (reservation == null) throw new DomeinException("De reservatie mag niet null zijn.");
            _fitnessRepository.AddReservation(reservation);
        }

        public void UpdateReservation(Reservation reservation)
        {
            if (reservation == null) throw new DomeinException("De reservatie mag niet null zijn.");
            _fitnessRepository.UpdateReservation(reservation);
        }
        public void CancelReservation(int reservationId)
        {
            var reservation = _fitnessRepository.GetReservationById(reservationId);
            if (reservation == null)
                throw new DomeinException($"Reservatie met ID {reservationId} niet gevonden.");

            reservation.Cancel();
            _fitnessRepository.UpdateReservation(reservation);
        }


        public void DeleteReservation(int reservationId)
        {
            var reservation = _fitnessRepository.GetReservationById(reservationId);
            if (reservation == null) throw new DomeinException($"Reservatie met ID {reservationId} niet gevonden.");
            _fitnessRepository.DeleteReservation(reservationId);
        }

        public IEnumerable<Reservation> GetAllReservations()
        {
            var reservations = _fitnessRepository.GetAllReservations();
            if (reservations == null) throw new DomeinException("Geen reservaties gevonden.");
            return reservations;
        }

        public Reservation GetReservationById(int reservationId)
        {
            var reservation = _fitnessRepository.GetReservationById(reservationId);
            if (reservation == null) throw new DomeinException($"Reservatie met ID {reservationId} niet gevonden.");
            return reservation;
        }
        public IEnumerable<Reservation> GetReservationsByMemberId(int memberId)
        {
            // Deze method moet je nog toevoegen aan je repository interface
            return _fitnessRepository.GetReservationsByMemberId(memberId);
        }

        public RunningSession GetRunningSessionById(int runningSessionId)
        {
            var session = _fitnessRepository.GetRunningSessionById(runningSessionId);
            if (session == null) throw new DomeinException($"Loopsessie met ID {runningSessionId} niet gevonden.");
            return session;
        }










        // *** Cycling Sessions Functionalities ***
        public IEnumerable<CyclingSession> GetCyclingSessionsByMemberId(int memberId)
        {
            var sessions = _fitnessRepository.GetCyclingSessionsByMemberId(memberId);
            if (sessions == null) throw new DomeinException($"Geen fietssessies gevonden voor lid met ID {memberId}.");
            return sessions;
        }

        public IEnumerable<RunningSession> GetRunningSessionsByMemberId(int memberId)
        {
            try
            {
                return _fitnessRepository.GetRunningSessionsByMemberId(memberId) ?? Enumerable.Empty<RunningSession>();
            }
            catch (Exception ex)
            {
                throw new DomeinException($"Fout bij ophalen van loopsessies: {ex.Message}");
            }
        }

        public IEnumerable<CyclingSession> GetSessionsByMemberAndMonth(int memberId, int year, int month)
        {
            var sessions = _fitnessRepository.GetSessionsByMemberAndMonth(memberId, year, month);
            return sessions ?? Enumerable.Empty<CyclingSession>();
        }

        public IEnumerable<RunningSession> GetRunningSessionsByMemberAndMonth(int memberId, int year, int month)
        {
            var sessions = _fitnessRepository.GetRunningSessionsByMemberAndMonth(memberId, year, month);
            if (sessions == null) throw new DomeinException($"Geen loopsessies gevonden voor lid met ID {memberId} in {month}/{year}.");
            return sessions;
        }

        public Dictionary<string, int> GetSessionCountByTrainingType(int memberId, int year, int month)
        {
            return _fitnessRepository.GetSessionCountByTrainingType(memberId, year, month);
        }

        public CyclingSession? GetCyclingSessionById(int sessionId)
        {
            return _fitnessRepository.GetCyclingSessionById(sessionId);
        }



        // Voeg deze method toe bij de andere methods
        public TimeSlot? GetTimeSlotById(int timeSlotId)
        {
            var timeSlot = _fitnessRepository.GetTimeSlotById(timeSlotId);
            if (timeSlot == null)
                throw new DomeinException($"Tijdslot met ID {timeSlotId} niet gevonden.");
            return timeSlot;
        }

        public TimeSlot GetTimeSlotByStartTime(int startTime)
        {
            var timeSlot = _fitnessRepository.GetTimeSlotByStartTime(startTime);
            if (timeSlot == null)
                throw new DomeinException($"Tijdslot met starttijd {startTime} niet gevonden.");
            return timeSlot;

        }


        public IEnumerable<Reservation> GetReservationsByDateAndMember(DateTime date, int memberId)
        {
            return _fitnessRepository.GetReservationsByDateAndMember(date, memberId);
        }
    }
}
