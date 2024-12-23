using FitnessBL.Exceptions;
using FitnessBL.Model;
using FitnessBL.Services;
using FitnessRest.Dto;
using FitnessRest.Mapper;
using Microsoft.AspNetCore.Mvc;

namespace FitnessRest.Controllers
{
    [ApiController]
    [Route("api/fitness/programs")]
    public class ProgramController : ControllerBase
    {
        private readonly FitnessService _fitnessService;

        public ProgramController(FitnessService fitnessService)
        {
            _fitnessService = fitnessService;
        }

        [HttpPost]
        public IActionResult AddProgram([FromBody] FitnessProgramDto programDto)
        {
            try
            {
                var program = FitnessProgramMapper.MapToDomain(programDto);
                _fitnessService.AddFitnessProgram(program);

                return CreatedAtAction(
                    nameof(GetProgramByCode),
                    new { code = program.ProgramCode },
                    FitnessProgramMapper.MapToDto(program)
                );
            }
            catch (DomeinException ex)
            {
                return BadRequest(new { Message = ex.Message });
            }
        }

        [HttpGet("{code}")]
        public IActionResult GetProgramByCode(string code)
        {
            try
            {
                var program = _fitnessService.GetFitnessProgramByCode(code);
                if (program == null)
                {
                    return NotFound($"Programma met code {code} niet gevonden.");
                }
                var programDto = FitnessProgramMapper.MapToDto(program);
                return Ok(programDto);
            }
            catch (DomeinException ex)
            {
                return NotFound(new { Message = ex.Message });
            }
        }

        [HttpPut("{code}")]
        public IActionResult UpdateProgram(string code, [FromBody] UpdateFitnessProgramDto programDto)
        {
            try
            {
                var existingProgram = _fitnessService.GetFitnessProgramByCode(code);
                if (existingProgram == null)
                {
                    return NotFound($"Programma met code {code} niet gevonden.");
                }

                existingProgram.UpdateProgramDetails(
                    programDto.Name,
                    programDto.Target,
                    programDto.StartDate,
                    programDto.MaxMembers
                );

                _fitnessService.UpdateFitnessProgram(existingProgram);
                return NoContent();
            }
            catch (DomeinException ex)
            {
                return BadRequest(new { Message = ex.Message });
            }
        }

        // Optioneel: Endpoint om alle programma's op te halen
        [HttpGet]
        public IActionResult GetAllPrograms()
        {
            try
            {
                var programs = _fitnessService.GetAllFitnessPrograms();
                var programDtos = programs.Select(FitnessProgramMapper.MapToDto);
                return Ok(programDtos);
            }
            catch (DomeinException ex)
            {
                return BadRequest(new { Message = ex.Message });
            }
        }
    }
}