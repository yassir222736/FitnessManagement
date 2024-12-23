using FitnessBL.Exceptions;
using FitnessBL.Model;
using FitnessBL.Services;
using FitnessBL.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;
using FitnessRest.Controllers;

namespace FitnessRest.Tests.Controllers
{
    public class SessionControllerTests
    {
        private readonly Mock<IFitnessRepository> _mockRepository;
        private readonly FitnessService _fitnessService;
        private readonly SessionController _controller;

        public SessionControllerTests()
        {
            _mockRepository = new Mock<IFitnessRepository>();
            _fitnessService = new FitnessService(_mockRepository.Object);
            _controller = new SessionController(_fitnessService);
        }

        [Fact]
        public void GetSessionDetails_ExistingCyclingSession_ReturnsOkResult()
        {
            // Arrange
            var member = new Member(1, "John", "Doe", "john@test.com", "Address", DateTime.Now, "Gold");
            var session = new CyclingSession(1, member, DateTime.Now, 60, 180, 200, 80, 100, "endurance");
            _mockRepository.Setup(r => r.GetCyclingSessionById(1)).Returns(session);

            // Act
            var result = _controller.GetSessionDetails(1);

            // Assert
            Assert.IsType<OkObjectResult>(result);
        }

        [Fact]
        public void GetSessionDetails_ExistingRunningSession_ReturnsOkResult()
        {
            // Arrange
            var member = new Member(1, "John", "Doe", "john@test.com", "Address", DateTime.Now, "Gold");
            var runningSession = new RunningSession(1, member, DateTime.Now, 10.5, 60);
            var interval = new RunningSessionDetail(1, runningSession, 12.0, 30);
            runningSession.AddInterval(interval);

            _mockRepository.Setup(r => r.GetCyclingSessionById(1)).Returns((CyclingSession)null);
            _mockRepository.Setup(r => r.GetRunningSessionById(1)).Returns(runningSession);

            // Act
            var result = _controller.GetSessionDetails(1);

            // Assert
            Assert.IsType<OkObjectResult>(result);
        }

        [Fact]
        public void GetSessionDetails_NonExisting_ReturnsBadRequest()
        {
            // Arrange
            _mockRepository.Setup(r => r.GetCyclingSessionById(999))
                .Throws(new DomeinException("Session not found"));
            _mockRepository.Setup(r => r.GetRunningSessionById(999))
                .Throws(new DomeinException("Session not found"));

            // Act
            var result = _controller.GetSessionDetails(999);

            // Assert
            Assert.IsType<BadRequestObjectResult>(result);
        }

        [Fact]
        public void GetSessionDetails_ThrowsDomeinException_ReturnsBadRequest()
        {
            // Arrange
            _mockRepository.Setup(r => r.GetCyclingSessionById(1))
                .Throws(new DomeinException("Session error"));

            // Act
            var result = _controller.GetSessionDetails(1);

            // Assert
            Assert.IsType<BadRequestObjectResult>(result);
        }

        [Fact]
        public void GetTrainingImpact_ExistingSession_ReturnsOkResult()
        {
            // Arrange
            var member = new Member(1, "John", "Doe", "john@test.com", "Address", DateTime.Now, "Gold");
            var session = new CyclingSession(1, member, DateTime.Now, 60, 180, 200, 80, 100, "endurance");
            _mockRepository.Setup(r => r.GetCyclingSessionById(1)).Returns(session);

            // Act
            var result = _controller.GetTrainingImpactEndpoint(1);

            // Assert
            Assert.IsType<OkObjectResult>(result);
        }

        [Fact]
        public void GetTrainingImpact_NonExistingSession_ReturnsNotFound()
        {
            // Arrange
            _mockRepository.Setup(r => r.GetCyclingSessionById(999))
                .Throws(new DomeinException("Session not found"));

            // Act
            var result = _controller.GetTrainingImpactEndpoint(999);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }
    }
}