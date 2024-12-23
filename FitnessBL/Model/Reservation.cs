using FitnessBL.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;

namespace FitnessBL.Model
{
    public class Reservation
    {
        // Vervang de single 'Equipment' en de aparte '_timeSlots'-lijst
        // door een lijst van (TimeSlot, Equipment)-tuples:
        private readonly List<(TimeSlot TimeSlot, Equipment Equipment)> _reservationDetails
            = new List<(TimeSlot, Equipment)>();

        // Publieke property om de (TimeSlot, Equipment)-tuples "read-only" te benaderen
        public IReadOnlyCollection<(TimeSlot TimeSlot, Equipment Equipment)> ReservationDetails
            => _reservationDetails.AsReadOnly();

        // Enkele basiseigenschappen
        public int ReservationId { get; set; }
        public DateTime Date { get; private set; }
        public Member Member { get; private set; }
        public string Status { get; private set; } = "Active";

        // === Constructors ===
        public Reservation(int reservationId, Member member, DateTime date, bool isExisting = false)
        {
            if (member == null)
                throw new DomeinException("Member mag niet null zijn.");

            // Validaties alleen voor nieuwe reservaties
            if (!isExisting)
            {
                if (date < DateTime.Now.Date)
                    throw new DomeinException("Reservaties kunnen alleen in de toekomst worden gemaakt.");
                if ((date - DateTime.Now.Date).TotalDays > 7)
                    throw new DomeinException("Reservaties kunnen slechts maximaal 1 week vooruit worden gemaakt.");
            }

            ReservationId = reservationId;
            Member = member;
            Date = date.Date;
        }


        public Reservation(Member member, DateTime date)
            : this(0, member, date) // Eventueel doorverwijzen naar de andere constructor
        {
        }

        public void AddReservationDetail(TimeSlot timeSlot, Equipment equipment)
        {
            if (timeSlot == null)
                throw new DomeinException("Tijdslot mag niet null zijn.");
            if (equipment == null)
                throw new DomeinException("Equipment mag niet null zijn.");

            // 1) Maximale tijdsloten per dag?
            //    We gaan er vanuit dat *elke* detailregel op dezelfde dag moet vallen als 'Date'.
            //if (timeSlot.StartTime.Date != Date.Date)
            //    throw new DomeinException("Het tijdslot valt niet op dezelfde dag als de reservering.");

            // 2) Controleer totaal aantal tijdsloten (ongeacht welk toestel):
            //    Stel, je wilt max. 4 detailregels (bijv. 4 tijdsloten)
            if (_reservationDetails.Count >= 4)
                throw new DomeinException("Maximaal 4 tijdsloten per dag toegestaan.");

            // 3) Controleer de "2 opeenvolgende tijdsloten" regel
            //    — Hier gaan we ervan uit dat die geldt per specifiek toestel.
            //    We zoeken alle detailregels die dezelfde 'Equipment' hebben.
            var sameEquipmentDetails = _reservationDetails
                .Where(d => d.Equipment.EquipmentId == equipment.EquipmentId)
                .Select(d => d.TimeSlot)
                .ToList();

            // Voeg de nieuwe timeslot even "virtueel" toe
            sameEquipmentDetails.Add(timeSlot);

            // Sorteren op starttijd
            sameEquipmentDetails = sameEquipmentDetails
                .OrderBy(ts => ts.StartTime)
                .ToList();

            // Nu tellen we hoeveel opeenvolgende hours we hebben voor *dit* toestel
            int consecutiveCount = 1;
            for (int i = 1; i < sameEquipmentDetails.Count; i++)
            {
                var prevHour = sameEquipmentDetails[i - 1].StartTime.Hour;
                var currHour = sameEquipmentDetails[i].StartTime.Hour;

                if (currHour == prevHour + 1)
                {
                    consecutiveCount++;
                    if (consecutiveCount > 2)
                    {
                        throw new DomeinException(
                            "Een specifiek toestel kan maximaal 2 opeenvolgende tijdsloten worden gereserveerd."
                        );
                    }
                }
                else
                {
                    // Reset bij niet-aansluitende tijdslot
                    consecutiveCount = 1;
                }
            }

            // Als alle checks geslaagd zijn, voeg de detailregel toe
            _reservationDetails.Add((timeSlot, equipment));
        }

        // Annuleren van de reservatie
        public void Cancel()
        {
            if (Status == "Cancelled")
                throw new DomeinException("De reservering is al geannuleerd.");
            Status = "Cancelled";
        }

        public bool HasConflictingTimeSlot(TimeSlot newTimeSlot)
        {
            return ReservationDetails.Any(detail =>
                detail.TimeSlot.StartTime == newTimeSlot.StartTime);
        }
    }
}
