using FitnessBL.Exceptions;
using FitnessBL.Model;
using FitnessBL.Services;
using FitnessRest.Dto;
using FitnessRest.Mapper;
using Microsoft.AspNetCore.Mvc;

namespace FitnessRest.Controllers
{
    [ApiController]
    [Route("api/fitness/members")]
    public class MemberController : ControllerBase
    {
        private readonly FitnessService _fitnessService;

        public MemberController(FitnessService fitnessService)
        {
            _fitnessService = fitnessService;
        }
        [HttpGet]
        public IActionResult GetAllMembers()
        {
            try
            {
                var members = _fitnessService.GetAllMembers();
                return Ok(members.Select(m => new MemberDetailDto
                {
                    MemberId = m.MemberId,
                    FirstName = m.FirstName,
                    LastName = m.LastName,
                    Email = m.Email,
                    MemberType = m.MemberType
                }));
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "Fout bij het ophalen van leden.", Detail = ex.Message });
            }
        }


        [HttpPost]
        public IActionResult AddMember([FromBody] CreateMemberDto dto)
        {
            try
            {
                var member = CreateMemberMapper.MapToDomain(dto);
                _fitnessService.AddMember(member);
                return CreatedAtAction(nameof(GetMemberById), new { id = member.MemberId }, null);
            }
            catch (DomeinException ex)
            {
                return BadRequest(new { Message = ex.Message });
            }
        }

        [HttpGet("{id}")]
        public IActionResult GetMemberById(int id)
        {
            try
            {
                var member = _fitnessService.GetMemberById(id);
                if (member == null)
                {
                    return NotFound($"Member met ID {id} niet gevonden.");
                }

                var reservations = _fitnessService.GetReservationsByMemberId(id) ?? Enumerable.Empty<Reservation>();
                var programs = _fitnessService.GetProgramsByMemberId(id) ?? Enumerable.Empty<FitnessProgram>();
                var cyclingSessions = _fitnessService.GetCyclingSessionsByMemberId(id) ?? Enumerable.Empty<CyclingSession>();
                var runningSessions = _fitnessService.GetRunningSessionsByMemberId(id) ?? Enumerable.Empty<RunningSession>();

                var memberDetailDto = MemberDetailMapper.MapToDto(
                    member,
                    reservations,
                    programs,
                    cyclingSessions,
                    runningSessions);

                return Ok(memberDetailDto);
            }
            catch (DomeinException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Er is een onverwachte fout opgetreden: {ex.Message}");
            }
        }

        [HttpGet("{memberId}/statistics")]
        public ActionResult<SessionStatisticsDTO> GetMemberStatistics(int memberId)
        {
            try
            {
                var cyclingSessions = _fitnessService.GetCyclingSessionsByMemberId(memberId);
                var runningSessions = _fitnessService.GetRunningSessionsByMemberId(memberId);

                return Ok(new SessionStatisticsDTO
                {
                    TotalSessions = cyclingSessions.Count() + runningSessions.Count(),
                    TotalDuration = cyclingSessions.Sum(s => s.Duration) + runningSessions.Sum(s => s.Duration),
                    LongestSession = Math.Max(
                        cyclingSessions.Any() ? cyclingSessions.Max(s => s.Duration) : 0,
                        runningSessions.Any() ? runningSessions.Max(s => s.Duration) : 0
                    ),
                    ShortestSession = Math.Min(
                        cyclingSessions.Any() ? cyclingSessions.Min(s => s.Duration) : int.MaxValue,
                        runningSessions.Any() ? runningSessions.Min(s => s.Duration) : int.MaxValue
                    ),
                    AverageSessionDuration = (cyclingSessions.Any() || runningSessions.Any()) ?
                        (cyclingSessions.Sum(s => s.Duration) + runningSessions.Sum(s => s.Duration)) /
                        (cyclingSessions.Count() + runningSessions.Count()) : 0
                });
            }
            catch (DomeinException ex)
            {
                return NotFound(ex.Message);
            }
        }

        [HttpGet("{memberId}/monthly-overview/{year}")]
        public ActionResult<IEnumerable<SessionMonthlyOverviewDTO>> GetMonthlyOverview(int memberId, int year)
        {
            try
            {
                var result = new List<SessionMonthlyOverviewDTO>();

                // Check eerst of de member bestaat
                var member = _fitnessService.GetMemberById(memberId);
                if (member == null)
                {
                    return NotFound($"Lid met ID {memberId} niet gevonden.");
                }

                for (int month = 1; month <= 12; month++)
                {
                    try
                    {
                        var cyclingSessions = _fitnessService.GetSessionsByMemberAndMonth(memberId, year, month);
                        var runningSessions = _fitnessService.GetRunningSessionsByMemberAndMonth(memberId, year, month);

                        result.Add(new SessionMonthlyOverviewDTO
                        {
                            Month = month,
                            Year = year,
                            TotalSessions = (cyclingSessions?.Count() ?? 0) + (runningSessions?.Count() ?? 0),
                            RunningSessionCount = runningSessions?.Count() ?? 0,
                            SessionsByType = cyclingSessions?.GroupBy(s => s.TrainingType)
                                                           .ToDictionary(g => g.Key, g => g.Count())
                                           ?? new Dictionary<string, int>()
                        });
                    }
                    catch (DomeinException)
                    {
                        // Als er geen sessies zijn voor deze maand, voeg een leeg overzicht toe
                        result.Add(new SessionMonthlyOverviewDTO
                        {
                            Month = month,
                            Year = year,
                            TotalSessions = 0,
                            RunningSessionCount = 0,
                            SessionsByType = new Dictionary<string, int>()
                        });
                    }
                }

                return Ok(result);
            }
            catch (DomeinException ex)
            {
                return NotFound(ex.Message);
            }
        }

        [HttpPut("{id}")]
        public IActionResult UpdateMember(int id, [FromBody] MemberUpdateDto memberDto)
        {
            try
            {
                // First get the existing member
                var member = _fitnessService.GetMemberById(id);
                if (member == null)
                {
                    return NotFound($"Lid met ID {id} niet gevonden.");
                }

                // Update the member's details using the existing UpdateMemberDetails method
                member.UpdateMemberDetails(
                    memberDto.FirstName,
                    memberDto.LastName,
                    memberDto.Email,
                    memberDto.Address,
                    memberDto.MemberType,
                    memberDto.Interests
                );

                // Save the changes
                _fitnessService.UpdateMember(member);

                // Return 204 No Content for successful update
                return NoContent();
            }
            catch (DomeinException ex)
            {
                return BadRequest(new { Message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "Er is een onverwachte fout opgetreden.", Detail = ex.Message });
            }
        }
    }
}