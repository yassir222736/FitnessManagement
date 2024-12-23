using FitnessBL.Exceptions;
using FitnessBL.Model;
using FitnessBL.Services;
using Microsoft.AspNetCore.Mvc;

namespace FitnessRest.Controllers
{
    [ApiController]
    [Route("api/fitness/sessions")]
    public class SessionController : ControllerBase
    {
        private readonly FitnessService _fitnessService;

        public SessionController(FitnessService fitnessService)
        {
            _fitnessService = fitnessService;
        }

        [HttpGet("{sessionId}/details")]
        public IActionResult GetSessionDetails(int sessionId)
        {
            try
            {
                // Try cycling session first
                var cyclingSession = _fitnessService.GetCyclingSessionById(sessionId);
                if (cyclingSession != null)
                {
                    var impact = GetTrainingImpact(cyclingSession);
                    return Ok(new
                    {
                        Type = "Cycling",
                        SessionId = cyclingSession.CyclingSessionId,
                        Member = new
                        {
                            cyclingSession.Member.MemberId,
                            cyclingSession.Member.FirstName,
                            cyclingSession.Member.LastName
                        },
                        Date = cyclingSession.Date,
                        Duration = cyclingSession.Duration,
                        AverageWatt = cyclingSession.AverageWatt,
                        MaximumWatt = cyclingSession.MaximumWatt,
                        AverageCadence = cyclingSession.AverageCadence,
                        MaximumCadence = cyclingSession.MaximumCadence,
                        TrainingType = cyclingSession.TrainingType,
                        Comment = cyclingSession.Comment,
                        Impact = impact,
                        Statistics = new
                        {
                            IntensityLevel = cyclingSession.AverageWatt > 200 ? "High" :
                                           cyclingSession.AverageWatt > 150 ? "Medium" : "Low",
                            EfficiencyScore = (double)cyclingSession.AverageWatt / cyclingSession.MaximumWatt * 100,
                            CadenceVariability = cyclingSession.MaximumCadence - cyclingSession.AverageCadence
                        }
                    });
                }

                // If not cycling, try running session
                var runningSession = _fitnessService.GetRunningSessionById(sessionId);
                if (runningSession != null)
                {
                    return Ok(new
                    {
                        Type = "Running",
                        SessionId = runningSession.RunningSessionId,
                        Member = new
                        {
                            runningSession.Member.MemberId,
                            runningSession.Member.FirstName,
                            runningSession.Member.LastName
                        },
                        Date = runningSession.Date,
                        Duration = runningSession.Duration,
                        AverageSpeed = runningSession.AverageSpeed,
                        TotalDistance = runningSession.AverageSpeed * (runningSession.Duration / 60.0), // in km
                        Intervals = runningSession.Intervals.Select(i => new
                        {
                            Duration = i.IntervalTime,
                            Speed = i.Speed,
                            Distance = i.Speed * (i.IntervalTime / 60.0) // in km
                        }).ToList(),
                        Statistics = new
                        {
                            TotalIntervals = runningSession.Intervals.Count,
                            MaxSpeed = runningSession.Intervals.Max(i => i.Speed),
                            MinSpeed = runningSession.Intervals.Min(i => i.Speed),
                            SpeedVariability = runningSession.Intervals.Max(i => i.Speed) - runningSession.Intervals.Min(i => i.Speed)
                        }
                    });
                }

                return NotFound($"Geen trainingsessie gevonden met ID {sessionId}");
            }
            catch (DomeinException ex)
            {
                return BadRequest(new { Message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    Message = "Er is een onverwachte fout opgetreden bij het ophalen van de sessiedetails.",
                    Detail = ex.Message
                });
            }
        }

        [HttpGet("{sessionId}/training-impact")]
        public IActionResult GetTrainingImpactEndpoint(int sessionId)
        {
            try
            {
                var session = _fitnessService.GetCyclingSessionById(sessionId);
                if (session == null)
                    return NotFound($"Sessie met ID {sessionId} niet gevonden.");

                string impact = GetTrainingImpact(session);
                return Ok(impact);
            }
            catch (DomeinException ex)
            {
                return NotFound(new { Message = ex.Message });
            }
        }

        private string GetTrainingImpact(CyclingSession session)
        {
            if (session.AverageWatt < 150)
                return session.Duration <= 90 ? "low" : "medium";
            if (session.AverageWatt <= 200)
                return "medium";
            return "high";
        }
    }
}