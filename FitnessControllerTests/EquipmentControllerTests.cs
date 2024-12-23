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
    public class EquipmentControllerTests
    {
        private readonly Mock<IFitnessRepository> _mockRepository;
        private readonly FitnessService _fitnessService;
        private readonly EquipmentController _controller;

        public EquipmentControllerTests()
        {

            _mockRepository = new Mock<IFitnessRepository>();

            _fitnessService = new FitnessService(_mockRepository.Object);

            _controller = new EquipmentController(_fitnessService);
        }

        [Fact]
        public void AddEquipment_ThrowsDomeinException_ReturnsBadRequest()
        {
            var createDto = new CreateEquipmentDto { DeviceType = "" };
            _mockRepository.Setup(r => r.AddEquipment(It.IsAny<Equipment>()))//VERANDER DIE ITANY
                .Throws(new DomeinException("Invalid equipment"));

            
            var result = _controller.AddEquipment(createDto);

            Assert.IsType<BadRequestObjectResult>(result);
        }



        [Fact]
        public void AddEquipment_ValidEquipment_ReturnsCreatedAtAction()
        {
            var createDto = new CreateEquipmentDto { DeviceType = "Treadmill" };
            _mockRepository.Setup(r => r.AddEquipment(It.IsAny<Equipment>()))
                .Callback<Equipment>(e => e.EquipmentId = 1);

            var result = _controller.AddEquipment(createDto);

            var createdAtActionResult = Assert.IsType<CreatedAtActionResult>(result);
            var returnValue = Assert.IsType<EquipmentDto>(createdAtActionResult.Value);
            Assert.Equal(1, returnValue.EquipmentId);
            Assert.Equal("Treadmill", returnValue.DeviceType);
        }

        [Fact]
        public void GetEquipmentById_ExistingId_ReturnsOkResult()
        {
            var equipment = new Equipment("Treadmill") { EquipmentId = 1 };
            _mockRepository.Setup(r => r.GetEquipmentById(1)).Returns(equipment);

            var result = _controller.GetEquipmentById(1);

            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<EquipmentDto>(okResult.Value);
            Assert.Equal(1, returnValue.EquipmentId);
            Assert.Equal("Treadmill", returnValue.DeviceType);
        }

        [Fact]
        public void GetEquipmentById_NonExistingId_ReturnsBadRequest()
        {
            _mockRepository.Setup(r => r.GetEquipmentById(999))
                .Throws(new DomeinException("Equipment not found"));

            var result = _controller.GetEquipmentById(999);

            Assert.IsType<BadRequestObjectResult>(result);
        }

        [Fact]
        public void SetEquipmentMaintenance_ExistingId_ReturnsNoContent()
        {
            var equipment = new Equipment("Treadmill") { EquipmentId = 1 };
            _mockRepository.Setup(r => r.GetEquipmentById(1)).Returns(equipment);
            var dto = new MaintenanceUpdateDto { InMaintenance = true };

            var result = _controller.SetEquipmentMaintenance(1, dto);

            Assert.IsType<NoContentResult>(result);
            _mockRepository.Verify(r => r.SetEquipmentInMaintenance(1, true), Times.Once);
        }

        [Fact]
        public void GetAllEquipment_ReturnsOkResultWithEquipment()
        {
            var equipmentList = new List<Equipment>
            {
                new Equipment("Treadmill") { EquipmentId = 1 },
                new Equipment("Bike") { EquipmentId = 2 }
            };
            _mockRepository.Setup(r => r.GetAllEquipment()).Returns(equipmentList);

            var result = _controller.GetAllEquipment();

            var okResult = Assert.IsType<OkObjectResult>(result);
            var equipmentDtos = Assert.IsAssignableFrom<IEnumerable<EquipmentDto>>(okResult.Value);
            Assert.Equal(2, equipmentDtos.Count());
        }

    }
}
