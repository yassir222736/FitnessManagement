using FitnessBL.Exceptions;
using FitnessBL.Model;
using FitnessBL.Services;
using FitnessRest.Dto;
using FitnessRest.Mapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace FitnessRest.Controllers
{
    [ApiController]
    [Route("api/fitness/reservations")]
    public class ReservationsController : ControllerBase
    {
        private readonly FitnessService _fitnessService;

        public ReservationsController(FitnessService fitnessService)
        {
            _fitnessService = fitnessService;
        }

        [HttpGet("{id}")]
        public IActionResult GetReservationById(int id)
        {
            try
            {
                var reservation = _fitnessService.GetReservationById(id);

                // Als de reservatie geannuleerd is, return NotFound
                if (reservation.Status == "Cancelled")
                {
                    return NotFound(new
                    {
                        Message = $"Reservatie #{id} is geannuleerd omdat het gereserveerde toestel momenteel niet beschikbaar is.",
                        Reason = "Equipment Maintenance",
                        ReservationId = id
                    });
                }

                var reservationDto = ReservationMapper.MapToDto(reservation);
                return Ok(reservationDto);
            }
            catch (DomeinException ex)
            {
                return NotFound(new { Message = ex.Message });
            }
        }
        [HttpPost]
        public IActionResult AddReservation([FromBody] CreateReservationDto dto)
        {
            try
            {
                // 1) Check of member bestaat
                var member = _fitnessService.GetMemberById(dto.MemberId);
                if (member == null)
                    return NotFound($"Member met ID {dto.MemberId} niet gevonden.");

                // 2) Maak de domein-reservatie (zonder details)
                var reservation = CreateReservationMapper.MapToDomain(dto, member);

                // Check for existing reservations at the same time
                var existingReservations = _fitnessService.GetReservationsByDateAndMember(dto.Date, dto.MemberId);

                // 3) Voor elk detail in dto.Details:
                foreach (var detail in dto.Details)
                {
                    var equipment = _fitnessService.GetEquipmentById(detail.EquipmentId);
                    if (equipment == null)
                        return NotFound($"Equipment met ID {detail.EquipmentId} niet gevonden.");

                    if (equipment.InMaintenance)
                    {
                        return BadRequest($"Het toestel '{equipment.DeviceType}' (ID={detail.EquipmentId}) "
                                          + "is momenteel in onderhoud en kan niet gereserveerd worden.");
                    }

                    var timeSlot = _fitnessService.GetTimeSlotByStartTime(detail.StartTime);
                    if (timeSlot == null)
                        return BadRequest($"Geen geldig tijdslot voor {detail.StartTime}:00");

                    // Check if time slot is already reserved
                    if (existingReservations.Any(r => r.ReservationDetails.Any(rd => rd.TimeSlot.StartTime == timeSlot.StartTime)))
                    {
                        return BadRequest($"Er is al een reservering op {detail.StartTime}:00 uur.");
                    }

                    // Voeg detailregel toe aan de domeinreservatie
                    reservation.AddReservationDetail(timeSlot, equipment);
                }

                // 4) Sla de reservatie op in de database
                _fitnessService.AddReservation(reservation);

                // 5) Return result
                return CreatedAtAction(
                    nameof(GetReservationById),
                    new { id = reservation.ReservationId },
                    new
                    {
                        Message = "Reservatie succesvol aangemaakt.",
                        ReservationId = reservation.ReservationId
                    }
                );
            }
            catch (DomeinException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("{id}")]
        public IActionResult UpdateReservation(int id, [FromBody] UpdateReservationDto dto)
        {
            try
            {
                var existingReservation = _fitnessService.GetReservationById(id);
                if (existingReservation == null)
                    return NotFound($"Reservatie met ID {id} niet gevonden.");

                // Check for existing reservations at the same time, excluding current reservation
                var existingReservations = _fitnessService.GetReservationsByDateAndMember(dto.Date, existingReservation.Member.MemberId)
                    .Where(r => r.ReservationId != id)
                    .ToList();

                // Maak een nieuwe Reservation met ID = existingReservation.ReservationId
                var updatedReservation = new Reservation(
                    existingReservation.ReservationId,
                    existingReservation.Member,
                    dto.Date
                );

                // Loop over de nieuwe details en voeg toe
                foreach (var detail in dto.Details)
                {
                    var equipment = _fitnessService.GetEquipmentById(detail.EquipmentId);
                    if (equipment == null)
                        return NotFound($"Toestel met ID {detail.EquipmentId} niet gevonden.");

                    if (equipment.InMaintenance)
                        return BadRequest($"Toestel '{equipment.DeviceType}' (ID={detail.EquipmentId}) is in onderhoud.");

                    var timeSlot = _fitnessService.GetTimeSlotByStartTime(detail.StartTime);
                    if (timeSlot == null)
                        return BadRequest($"Geen geldig tijdslot voor {detail.StartTime}:00");

                    // Check if time slot is already reserved
                    if (existingReservations.Any(r => r.ReservationDetails.Any(rd => rd.TimeSlot.StartTime == timeSlot.StartTime)))
                    {
                        return BadRequest($"Er is al een reservering op {detail.StartTime}:00 uur.");
                    }

                    updatedReservation.AddReservationDetail(timeSlot, equipment);
                }

                // Update
                _fitnessService.UpdateReservation(updatedReservation);

                return NoContent();
            }
            catch (DomeinException ex)
            {
                return BadRequest(new { Message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    Message = "Er is een onverwachte fout opgetreden.",
                    Detail = ex.Message
                });
            }
        }


        [HttpDelete("{id}")]
        public IActionResult DeleteReservation(int id)
        {
            try
            {
                // Check eerst of de reservatie bestaat
                var reservation = _fitnessService.GetReservationById(id);
                if (reservation == null)
                    return NotFound($"Reservatie met ID {id} niet gevonden.");

                _fitnessService.DeleteReservation(id);
                return NoContent(); // 204 No Content is de standaard response voor succesvolle DELETE
            }
            catch (DomeinException ex)
            {
                return BadRequest(new { Message = ex.Message });
            }
        }
    }
}

    