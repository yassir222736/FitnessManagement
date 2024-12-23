using FitnessBL.Exceptions;
using FitnessBL.Model;
using FitnessBL.Services;
using FitnessBL.Interfaces;
using FitnessRest.Dto;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;
using FitnessRest.Controllers;

namespace FitnessRest.Tests.Controllers
{
    public class MemberControllerTests
    {
        private readonly Mock<IFitnessRepository> _mockRepository;
        private readonly FitnessService _fitnessService;
        private readonly MemberController _controller;

        public MemberControllerTests()
        {
            _mockRepository = new Mock<IFitnessRepository>();
            _fitnessService = new FitnessService(_mockRepository.Object);
            _controller = new MemberController(_fitnessService);
        }

        [Fact]
        public void AddMember_ValidMember_ReturnsCreatedAtAction()
        {
            // Arrange
            var createDto = new CreateMemberDto
            {
                FirstName = "John",
                LastName = "Doe",
                Email = "john@example.com",
                Address = "Test Street",
                Birthday = new DateTime(1990, 1, 1),
                MemberType = "Gold"
            };
            _mockRepository.Setup(r => r.AddMember(It.IsAny<Member>()))
                .Callback<Member>(m => m.MemberId = 1);

            // Act
            var result = _controller.AddMember(createDto);

            // Assert
            Assert.IsType<CreatedAtActionResult>(result);
        }

        [Fact]
        public void AddMember_InvalidMember_ReturnsBadRequest()
        {
            // Arrange
            var createDto = new CreateMemberDto();
            _mockRepository.Setup(r => r.AddMember(It.IsAny<Member>()))
                .Throws(new DomeinException("Invalid member"));

            // Act
            var result = _controller.AddMember(createDto);

            // Assert
            Assert.IsType<BadRequestObjectResult>(result);
        }

        [Fact]
        public void GetMemberById_ExistingMember_ReturnsOkResult()
        {
            // Arrange
            var member = new Member(1, "John", "Doe", "john@example.com", "Test Street",
                new DateTime(1990, 1, 1), "Gold");
            _mockRepository.Setup(r => r.GetMemberById(1)).Returns(member);
            _mockRepository.Setup(r => r.GetReservationsByMemberId(1)).Returns(new List<Reservation>());
            _mockRepository.Setup(r => r.GetProgramsByMemberId(1)).Returns(new List<FitnessProgram>());
            _mockRepository.Setup(r => r.GetCyclingSessionsByMemberId(1)).Returns(new List<CyclingSession>());
            _mockRepository.Setup(r => r.GetRunningSessionsByMemberId(1)).Returns(new List<RunningSession>());

            // Act
            var result = _controller.GetMemberById(1);

            // Assert
            Assert.IsType<OkObjectResult>(result);
        }

        [Fact]
        public void GetMemberById_NonExistingMember_ReturnsBadRequest()
        {
            // Arrange
            _mockRepository.Setup(r => r.GetMemberById(999))
                .Throws(new DomeinException("Member not found"));

            // Act
            var result = _controller.GetMemberById(999);

            // Assert
            Assert.IsType<BadRequestObjectResult>(result);
        }


        [Fact]
        public void GetMemberStatistics_ExistingMember_ReturnsOkResult()
        {
            // Arrange
            var cyclingSessions = new List<CyclingSession>();
            var runningSessions = new List<RunningSession>();
            _mockRepository.Setup(r => r.GetCyclingSessionsByMemberId(1)).Returns(cyclingSessions);
            _mockRepository.Setup(r => r.GetRunningSessionsByMemberId(1)).Returns(runningSessions);

            // Act
            var result = _controller.GetMemberStatistics(1);

            // Assert
            Assert.IsType<OkObjectResult>(result.Result);
        }

        [Fact]
        public void GetMemberStatistics_ThrowsDomeinException_ReturnsNotFound()
        {
            // Arrange
            _mockRepository.Setup(r => r.GetCyclingSessionsByMemberId(999))
                .Throws(new DomeinException("Member not found"));

            // Act
            var result = _controller.GetMemberStatistics(999);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result.Result);
        }

        [Fact]
        public void GetMonthlyOverview_ExistingMember_ReturnsOkResult()
        {
            // Arrange
            var member = new Member(1, "John", "Doe", "john@example.com", "Test Street",
                new DateTime(1990, 1, 1), "Gold");
            _mockRepository.Setup(r => r.GetMemberById(1)).Returns(member);
            _mockRepository.Setup(r => r.GetSessionsByMemberAndMonth(1, 2024, It.IsAny<int>()))
                .Returns(new List<CyclingSession>());
            _mockRepository.Setup(r => r.GetRunningSessionsByMemberAndMonth(1, 2024, It.IsAny<int>()))
                .Returns(new List<RunningSession>());

            // Act
            var result = _controller.GetMonthlyOverview(1, 2024);

            // Assert
            Assert.IsType<OkObjectResult>(result.Result);
        }

        [Fact]
        public void GetMonthlyOverview_NonExistingMember_ReturnsNotFound()
        {
            // Arrange
            _mockRepository.Setup(r => r.GetMemberById(999)).Returns((Member)null);

            // Act
            var result = _controller.GetMonthlyOverview(999, 2024);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result.Result);
        }

        [Fact]
        public void UpdateMember_ValidUpdate_ReturnsNoContent()
        {
            // Arrange
            var member = new Member(1, "John", "Doe", "john@example.com", "Test Street",
                new DateTime(1990, 1, 1), "Gold");
            var updateDto = new MemberUpdateDto
            {
                FirstName = "John",
                LastName = "Doe",
                Email = "john@example.com",
                Address = "New Street",
                MemberType = "Gold"
            };
            _mockRepository.Setup(r => r.GetMemberById(1)).Returns(member);

            // Act
            var result = _controller.UpdateMember(1, updateDto);

            // Assert
            Assert.IsType<NoContentResult>(result);
        }

        [Fact]
        public void UpdateMember_NonExistingMember_ReturnsBadRequest()
        {
            // Arrange
            var updateDto = new MemberUpdateDto();
            _mockRepository.Setup(r => r.GetMemberById(999))
                .Throws(new DomeinException("Member not found"));

            // Act
            var result = _controller.UpdateMember(999, updateDto);

            // Assert
            Assert.IsType<BadRequestObjectResult>(result);
        }

        [Fact]
        public void UpdateMember_InvalidUpdate_ReturnsBadRequest()
        {
            // Arrange
            var member = new Member(1, "John", "Doe", "john@example.com", "Test Street",
                new DateTime(1990, 1, 1), "Gold");
            var updateDto = new MemberUpdateDto(); // Invalid DTO
            _mockRepository.Setup(r => r.GetMemberById(1)).Returns(member);
            _mockRepository.Setup(r => r.UpdateMember(It.IsAny<Member>()))
                .Throws(new DomeinException("Invalid update"));

            // Act
            var result = _controller.UpdateMember(1, updateDto);

            // Assert
            Assert.IsType<BadRequestObjectResult>(result);
        }
    }
}