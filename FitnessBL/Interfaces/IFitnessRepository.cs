using FitnessBL.Model;
using System;
using System.Collections.Generic;

namespace FitnessBL.Interfaces
{
    public interface IFitnessRepository
    {
        // *** Members  ***
        IEnumerable<Member> GetAllMembers();
        Member? GetMemberById(int memberId);
        void AddMember(Member member);
        void UpdateMember(Member member);

        //// *** Fitness Programs ***
        IEnumerable<FitnessProgram> GetAllFitnessPrograms();
        FitnessProgram? GetFitnessProgramByCode(string programCode);
        void AddFitnessProgram(FitnessProgram program);
        void UpdateFitnessProgram(FitnessProgram program);
        public IEnumerable<FitnessProgram> GetProgramsByMemberId(int memberId);

        //// *** Equipment  ***
        IEnumerable<Equipment> GetAllEquipment();
        Equipment? GetEquipmentById(int equipmentId);
        void AddEquipment(Equipment equipment);
        void UpdateEquipment(Equipment equipment);
        void SetEquipmentInMaintenance(int equipmentId, bool inMaintenance);

        // *** Reservations  ***
        IEnumerable<Reservation> GetAllReservations();
        Reservation? GetReservationById(int reservationId);
        void AddReservation(Reservation reservation);
        void UpdateReservation(Reservation reservation);
        void DeleteReservation(int reservationId);
        // Controle of een reservering mogelijk is
        bool IsReservationPossible(int equipmentId, DateTime date, IEnumerable<TimeSlot> timeSlots);
        public IEnumerable<Reservation> GetReservationsByDateAndMember(DateTime date, int memberId);
        public IEnumerable<Reservation> GetReservationsByDateAndEquipment(DateTime date, int equipmentId);

        // *** Cycling Sessions ***
        IEnumerable<CyclingSession> GetAllCyclingSessions();
        CyclingSession? GetCyclingSessionById(int cyclingSessionId);
        void AddCyclingSession(CyclingSession cyclingSession);
        public IEnumerable<CyclingSession> GetCyclingSessionsByMemberId(int memberId);

        // *** Running Sessions ***
        IEnumerable<RunningSession> GetAllRunningSessions();
        RunningSession? GetRunningSessionById(int runningSessionId);
        public void AddRunningSession(RunningSession runningSession);
        public IEnumerable<RunningSession> GetRunningSessionsByMemberId(int memberId);

        // *** Running Session Details ***
        IEnumerable<RunningSessionDetail> GetRunningSessionDetailsBySessionId(int runningSessionId);
        void AddRunningSessionDetail(RunningSessionDetail detail);






        // Nieuwe methods voor reservations
        IEnumerable<Reservation> GetReservationsByMemberId(int memberId);

        // Nieuwe methods voor statistieken
        IEnumerable<CyclingSession> GetSessionsByMemberAndMonth(int memberId, int year, int month);
        IEnumerable<RunningSession> GetRunningSessionsByMemberAndMonth(int memberId, int year, int month);

        // Method voor trainingsimpact berekening
        Dictionary<string, int> GetSessionCountByTrainingType(int memberId, int year, int month);


        TimeSlot? GetTimeSlotById(int timeSlotId);
        public TimeSlot GetTimeSlotByStartTime(int startTime);

    }
}
