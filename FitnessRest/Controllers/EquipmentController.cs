using FitnessBL.Exceptions;
using FitnessBL.Model;
using FitnessBL.Services;
using FitnessRest.Dto;
using Microsoft.AspNetCore.Mvc;

namespace FitnessRest.Controllers
{
    [ApiController]
    [Route("api/fitness/equipment")]
    public class EquipmentController : ControllerBase
    {
        private readonly FitnessService _fitnessService;

        public EquipmentController(FitnessService fitnessService)
        {
            _fitnessService = fitnessService;
        }

        [HttpPost]
        public IActionResult AddEquipment([FromBody] CreateEquipmentDto dto)
        {
            try
            {
                var equipment = new Equipment(dto.DeviceType);
                _fitnessService.AddEquipment(equipment);

                return CreatedAtAction(
                    nameof(GetEquipmentById),
                    new { id = equipment.EquipmentId },
                    new EquipmentDto
                    {
                        EquipmentId = equipment.EquipmentId,
                        DeviceType = equipment.DeviceType,
                        InMaintenance = equipment.InMaintenance
                    });
            }
            catch (DomeinException ex)
            {
                return BadRequest(new { Message = ex.Message });
            }
        }

        [HttpGet("{id}")]
        public IActionResult GetEquipmentById(int id)
        {
            try
            {
                var equipment = _fitnessService.GetEquipmentById(id);
                if (equipment == null)
                    return NotFound($"Toestel met ID {id} niet gevonden.");

                return Ok(new EquipmentDto
                {
                    EquipmentId = equipment.EquipmentId,
                    DeviceType = equipment.DeviceType,
                    InMaintenance = equipment.InMaintenance
                });
            }
            catch (DomeinException ex)
            {
                return BadRequest(new { Message = ex.Message });
            }
        }

        [HttpPut("{id}/maintenance")]
        public IActionResult SetEquipmentMaintenance(int id, [FromBody] MaintenanceUpdateDto dto)
        {
            try
            {
                // Controleer eerst of het toestel bestaat
                var equipment = _fitnessService.GetEquipmentById(id);
                if (equipment == null)
                    return NotFound($"Toestel met ID {id} niet gevonden.");

                _fitnessService.SetEquipmentInMaintenance(id, dto.InMaintenance);
                return NoContent();
            }
            catch (DomeinException ex)
            {
                return BadRequest(new { Message = ex.Message });
            }
        }

        // Optionele endpoint om alle apparatuur op te halen
        [HttpGet]
        public IActionResult GetAllEquipment()
        {
            try
            {
                var equipment = _fitnessService.GetAllEquipment();
                var equipmentDtos = equipment.Select(e => new EquipmentDto
                {
                    EquipmentId = e.EquipmentId,
                    DeviceType = e.DeviceType,
                    InMaintenance = e.InMaintenance
                });

                return Ok(equipmentDtos);
            }
            catch (DomeinException ex)
            {
                return BadRequest(new { Message = ex.Message });
            }
        }
    }
}