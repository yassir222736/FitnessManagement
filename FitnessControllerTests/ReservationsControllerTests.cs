//using FitnessBL.Exceptions;
//using FitnessBL.Model;
//using FitnessBL.Services;
//using FitnessBL.Interfaces;
//using FitnessRest.Dto;
//using Microsoft.AspNetCore.Mvc;
//using Moq;
//using Xunit;
//using FitnessRest.Controllers;

//namespace FitnessRest.Tests.Controllers
//{
//    public class ReservationsControllerTests
//    {
//        private readonly Mock<IFitnessRepository> _mockRepository;
//        private readonly FitnessService _fitnessService;
//        private readonly ReservationsController _controller;

//        public ReservationsControllerTests()
//        {
//            _mockRepository = new Mock<IFitnessRepository>();
//            _fitnessService = new FitnessService(_mockRepository.Object);
//            _controller = new ReservationsController(_fitnessService);
//        }

//        [Fact]
//        public void GetReservationById_CancelledReservation_ReturnsNotFound()
//        {
//            // Arrange
//            var reservation = new Reservation(1, new Member("John", "Doe", "john@test.com", "Address", DateTime.Now, "Gold"),
//                new Equipment("Treadmill"), DateTime.Now);
//            reservation.Cancel(); // Set status to Cancelled
//            _mockRepository.Setup(r => r.GetReservationById(1)).Returns(reservation);

//            // Act
//            var result = _controller.GetReservationById(1);

//            // Assert
//            Assert.IsType<NotFoundObjectResult>(result);
//        }

//        [Fact]
//        public void GetReservationById_ExistingReservation_ReturnsOkResult()
//        {
//            // Arrange
//            var reservation = new Reservation(1, new Member("John", "Doe", "john@test.com", "Address", DateTime.Now, "Gold"),
//                new Equipment("Treadmill"), DateTime.Now);
//            _mockRepository.Setup(r => r.GetReservationById(1)).Returns(reservation);

//            // Act
//            var result = _controller.GetReservationById(1);

//            // Assert
//            Assert.IsType<OkObjectResult>(result);
//        }

//        [Fact]
//        public void GetReservationById_NonExisting_ReturnsBadRequest()
//        {
//            // Arrange
//            _mockRepository.Setup(r => r.GetReservationById(999))
//                .Throws(new DomeinException("Reservation not found"));

//            // Act
//            var result = _controller.GetReservationById(999);

//            // Assert
//            Assert.IsType<NotFoundObjectResult>(result);
//        }

//        [Fact]
//        public void AddReservation_ValidReservation_ReturnsCreatedAtAction()
//        {
//            // Arrange
//            var member = new Member(1, "John", "Doe", "john@test.com", "Address", DateTime.Now, "Gold");
//            var equipment = new Equipment("Treadmill") { EquipmentId = 1 };
//            var timeSlot = new TimeSlot(1, new DateTime(2024, 1, 1, 10, 0, 0));

//            var createDto = new CreateReservationDto
//            {
//                MemberId = 1,
//                EquipmentId = 1,
//                StartTime = 10,
//                Date = DateTime.Now
//            };

//            _mockRepository.Setup(r => r.GetMemberById(1)).Returns(member);
//            _mockRepository.Setup(r => r.GetEquipmentById(1)).Returns(equipment);
//            _mockRepository.Setup(r => r.GetTimeSlotByStartTime(10)).Returns(timeSlot);
//            _mockRepository.Setup(r => r.AddReservation(It.IsAny<Reservation>()))
//                .Callback<Reservation>(r => r.ReservationId = 1);

//            // Act
//            var result = _controller.AddReservation(createDto);

//            // Assert
//            Assert.IsType<CreatedAtActionResult>(result);
//        }

//        [Fact]
//        public void AddReservation_MemberNotFound_ReturnsBadRequest()
//        {
//            // Arrange
//            var createDto = new CreateReservationDto { MemberId = 999 };
//            _mockRepository.Setup(r => r.GetMemberById(999))
//                .Throws(new DomeinException("Member not found"));

//            // Act
//            var result = _controller.AddReservation(createDto);

//            // Assert
//            Assert.IsType<BadRequestObjectResult>(result);
//        }


//        [Fact]
//        public void AddReservation_EquipmentInMaintenance_ReturnsBadRequest()
//        {
//            // Arrange
//            var member = new Member(1, "John", "Doe", "john@test.com", "Address", DateTime.Now, "Gold");
//            var equipment = new Equipment("Treadmill") { EquipmentId = 1 };
//            equipment.SetInMaintenance(true);

//            var createDto = new CreateReservationDto { MemberId = 1, EquipmentId = 1 };

//            _mockRepository.Setup(r => r.GetMemberById(1)).Returns(member);
//            _mockRepository.Setup(r => r.GetEquipmentById(1)).Returns(equipment);

//            // Act
//            var result = _controller.AddReservation(createDto);

//            // Assert
//            Assert.IsType<BadRequestObjectResult>(result);
//        }

//        [Fact]
//        public void UpdateReservation_ValidUpdate_ReturnsNoContent()
//        {
//            // Arrange
//            var member = new Member(1, "John", "Doe", "john@test.com", "Address", DateTime.Now, "Gold");
//            var equipment = new Equipment("Treadmill") { EquipmentId = 1 };
//            var reservation = new Reservation(1, member, equipment, DateTime.Now);
//            var timeSlot = new TimeSlot(1, new DateTime(2024, 1, 1, 10, 0, 0));

//            var updateDto = new UpdateReservationDto
//            {
//                EquipmentId = 1,
//                StartTime = 10,
//                Date = DateTime.Now
//            };

//            _mockRepository.Setup(r => r.GetReservationById(1)).Returns(reservation);
//            _mockRepository.Setup(r => r.GetEquipmentById(1)).Returns(equipment);
//            _mockRepository.Setup(r => r.GetTimeSlotByStartTime(10)).Returns(timeSlot);

//            // Act
//            var result = _controller.UpdateReservation(1, updateDto);

//            // Assert
//            Assert.IsType<NoContentResult>(result);
//        }

//        [Fact]
//        public void UpdateReservation_ReservationNotFound_ReturnsBadRequest()
//        {
//            // Arrange
//            var updateDto = new UpdateReservationDto();
//            _mockRepository.Setup(r => r.GetReservationById(999))
//                .Throws(new DomeinException("Reservation not found"));

//            // Act
//            var result = _controller.UpdateReservation(999, updateDto);

//            // Assert
//            Assert.IsType<BadRequestObjectResult>(result);
//        }

//        [Fact]
//        public void DeleteReservation_ExistingReservation_ReturnsNoContent()
//        {
//            // Arrange
//            var reservation = new Reservation(1, new Member("John", "Doe", "john@test.com", "Address", DateTime.Now, "Gold"),
//                new Equipment("Treadmill"), DateTime.Now);
//            _mockRepository.Setup(r => r.GetReservationById(1)).Returns(reservation);

//            // Act
//            var result = _controller.DeleteReservation(1);

//            // Assert
//            Assert.IsType<NoContentResult>(result);
//        }

//        [Fact]
//        public void DeleteReservation_NonExisting_ReturnsBadRequest()
//        {
//            // Arrange
//            _mockRepository.Setup(r => r.GetReservationById(999))
//                .Throws(new DomeinException("Reservation not found"));

//            // Act
//            var result = _controller.DeleteReservation(999);

//            // Assert
//            Assert.IsType<BadRequestObjectResult>(result);
//        }

//    }
//}