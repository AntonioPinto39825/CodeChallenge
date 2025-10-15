using Xunit;
using Moq;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using MedicationsAPI.DTOs;
using MedicationsAPI.Services;
using MedicationCodeChallenge.API.Controllers;
using FluentAssertions;

namespace MedicationCodeChallenge.Tests.Controllers
{
    public class MedicationsControllerTests
    {
        private readonly Mock<IMedicationService> _mockService;
        private readonly MedicationsController _controller;

        public MedicationsControllerTests()
        {
            _mockService = new Mock<IMedicationService>();
            _controller = new MedicationsController(_mockService.Object);
        }

        [Fact]
        public async Task GetAll_ShouldReturnOk_WithListOfMedications()
        {
            // Arrange
            var meds = new List<MedicationDto>
            {
                new MedicationDto { Id = 1, Name = "Aspirin" },
                new MedicationDto { Id = 2, Name = "Paracetamol" }
            };

            _mockService.Setup(s => s.GetAllAsync()).ReturnsAsync(meds);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = result.Result as OkObjectResult;
            okResult.Should().NotBeNull();
            okResult!.StatusCode.Should().Be(200);
            okResult.Value.Should().BeEquivalentTo(meds);
        }

        [Fact]
        public async Task Delete_ShouldReturnNoContent_WhenSuccess()
        {
            // Arrange
            _mockService.Setup(s => s.DeleteAsync(1)).ReturnsAsync(true);

            // Act
            var result = await _controller.Delete(1);

            // Assert
            result.Should().BeOfType<NoContentResult>();
        }

        [Fact]
        public async Task Create_ShouldReturnBadRequest_WhenQuantityIsZero()
        {
            // Arrange
            var dto = new CreateMedicationDto
            {
                Name = "Aspirin",
                Quantity = 0  
            };

            _mockService
                .Setup(s => s.CreateAsync(dto))
                .ThrowsAsync(new ArgumentException("A quantidade deve ser maior que zero"));

            // Act
            var result = await _controller.Create(dto);

            // Assert
            var badRequestResult = result.Result as BadRequestObjectResult;
            badRequestResult.Should().NotBeNull();
            badRequestResult!.StatusCode.Should().Be(400);
        }
    }
}
