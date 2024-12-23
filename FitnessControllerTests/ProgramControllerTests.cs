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
    public class ProgramControllerTests
    {
        private readonly Mock<IFitnessRepository> _mockRepository;
        private readonly FitnessService _fitnessService;
        private readonly ProgramController _controller;

        public ProgramControllerTests()
        {
            _mockRepository = new Mock<IFitnessRepository>();
            _fitnessService = new FitnessService(_mockRepository.Object);
            _controller = new ProgramController(_fitnessService);
        }

        [Fact]
        public void AddProgram_ValidProgram_ReturnsCreatedAtAction()
        {
            // Arrange
            var programDto = new FitnessProgramDto
            {
                ProgramCode = "PROG1",
                Name = "Test Program",
                Target = "Beginners",
                StartDate = DateTime.Now.AddDays(7),
                MaxMembers = 20
            };

            _mockRepository.Setup(r => r.AddFitnessProgram(It.IsAny<FitnessProgram>()));

            // Act
            var result = _controller.AddProgram(programDto);

            // Assert
            Assert.IsType<CreatedAtActionResult>(result);
        }

        [Fact]
        public void AddProgram_InvalidProgram_ReturnsBadRequest()
        {
            // Arrange
            var programDto = new FitnessProgramDto();
            _mockRepository.Setup(r => r.AddFitnessProgram(It.IsAny<FitnessProgram>()))
                .Throws(new DomeinException("Invalid program"));

            // Act
            var result = _controller.AddProgram(programDto);

            // Assert
            Assert.IsType<BadRequestObjectResult>(result);
        }

        [Fact]
        public void GetProgramByCode_ExistingProgram_ReturnsOkResult()
        {
            // Arrange
            var program = new FitnessProgram("PROG1", "Test Program", "Beginners", DateTime.Now.AddDays(7), 20);
            _mockRepository.Setup(r => r.GetFitnessProgramByCode("PROG1")).Returns(program);

            // Act
            var result = _controller.GetProgramByCode("PROG1");

            // Assert
            Assert.IsType<OkObjectResult>(result);
        }

        [Fact]
        public void GetProgramByCode_NonExisting_ReturnsBadRequest()
        {
            // Arrange
            _mockRepository.Setup(r => r.GetFitnessProgramByCode("UNKNOWN"))
                .Throws(new DomeinException("Program not found"));

            // Act
            var result = _controller.GetProgramByCode("UNKNOWN");

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public void UpdateProgram_ValidUpdate_ReturnsNoContent()
        {
            // Arrange
            var program = new FitnessProgram("PROG1", "Test Program", "Beginners", DateTime.Now.AddDays(7), 20);
            var updateDto = new UpdateFitnessProgramDto
            {
                Name = "Updated Program",
                Target = "Advanced",
                StartDate = DateTime.Now.AddDays(14),
                MaxMembers = 25
            };

            _mockRepository.Setup(r => r.GetFitnessProgramByCode("PROG1")).Returns(program);

            // Act
            var result = _controller.UpdateProgram("PROG1", updateDto);

            // Assert
            Assert.IsType<NoContentResult>(result);
        }

        [Fact]
        public void UpdateProgram_NonExisting_ReturnsBadRequest()
        {
            // Arrange
            var updateDto = new UpdateFitnessProgramDto();
            _mockRepository.Setup(r => r.GetFitnessProgramByCode("UNKNOWN"))
                .Throws(new DomeinException("Program not found"));

            // Act
            var result = _controller.UpdateProgram("UNKNOWN", updateDto);

            // Assert
            Assert.IsType<BadRequestObjectResult>(result);
        }

        [Fact]
        public void GetAllPrograms_ReturnsOkResult()
        {
            // Arrange
            var programs = new List<FitnessProgram>
            {
                new FitnessProgram("PROG1", "Program 1", "Beginners", DateTime.Now.AddDays(7), 20),
                new FitnessProgram("PROG2", "Program 2", "Advanced", DateTime.Now.AddDays(14), 15)
            };

            _mockRepository.Setup(r => r.GetAllFitnessPrograms()).Returns(programs);

            // Act
            var result = _controller.GetAllPrograms();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsAssignableFrom<IEnumerable<FitnessProgramDto>>(okResult.Value);
            Assert.Equal(2, returnValue.Count());
        }

        [Fact]
        public void GetAllPrograms_ThrowsException_ReturnsBadRequest()
        {
            // Arrange
            _mockRepository.Setup(r => r.GetAllFitnessPrograms())
                .Throws(new DomeinException("Database error"));

            // Act
            var result = _controller.GetAllPrograms();

            // Assert
            Assert.IsType<BadRequestObjectResult>(result);
        }
    }
}