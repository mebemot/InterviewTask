using Fines.Core.Dtos;
using Fines.Core.Enums;
using Fines.Core.Exceptions;
using Fines.Services;
using Moq;

namespace Fines.Tests
{
    public class FinesServiceTests
    {
        private readonly Mock<IFinesRepository> _mockRepository;
        private readonly FinesService _service;

        public FinesServiceTests()
        {
            _mockRepository = new Mock<IFinesRepository>();
            _service = new FinesService(_mockRepository.Object);
        }

        [Fact]
        public async Task GetFinesAsync_WhenCalled_ReturnsFinesFromRepository()
        {
            // Arrange
            var responses = GetSampleResponses();
            _mockRepository.Setup(repo => repo.GetFinesAsync(It.IsAny<FineFilter>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(responses);

            // Act
            var result = await _service.GetFinesAsync(new FineFilter());

            // Assert
            Assert.Equal(responses, result.ToList());
        }

        [Fact]
        public async Task GetFinesAsync_WhenCalled_PassesFilterToRepositoryOnce()
        {
            // Arrange
            var filter = new FineFilter { FineType = FineType.Speeding, VehicleRegNo = "ABC123" };
            _mockRepository.Setup(repo => repo.GetFinesAsync(It.IsAny<FineFilter>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new List<FinesResponse>());

            // Act
            await _service.GetFinesAsync(filter);

            // Assert
            _mockRepository.Verify(repo => repo.GetFinesAsync(filter, It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task GetFinesAsync_WhenFineTypeIsValid_DoesNotThrow()
        {
            // Arrange
            var filter = new FineFilter { FineType = FineType.Parking };
            _mockRepository.Setup(repo => repo.GetFinesAsync(It.IsAny<FineFilter>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new List<FinesResponse>());

            // Act & Assert
            var result = await _service.GetFinesAsync(filter);
            Assert.NotNull(result);
        }

        [Fact]
        public async Task GetFinesAsync_WhenFineTypeIsUndefined_ThrowsValidationException()
        {
            // Arrange
            var filter = new FineFilter { FineType = (FineType)99 };

            // Act & Assert
            await Assert.ThrowsAsync<ValidationException>(() => _service.GetFinesAsync(filter));
        }

        [Fact]
        public async Task GetFinesAsync_WhenFineTypeIsUndefined_DoesNotCallRepository()
        {
            // Arrange
            var filter = new FineFilter { FineType = (FineType)99 };

            // Act
            await Assert.ThrowsAsync<ValidationException>(() => _service.GetFinesAsync(filter));

            // Assert
            _mockRepository.Verify(
                repo => repo.GetFinesAsync(It.IsAny<FineFilter>(), It.IsAny<CancellationToken>()),
                Times.Never);
        }

        [Fact]
        public async Task GetFinesAsync_WhenVehicleRegNoExceedsMaxLength_ThrowsValidationException()
        {
            // Arrange (21 characters; cap is 20)
            var filter = new FineFilter { VehicleRegNo = new string('A', 21) };

            // Act & Assert
            await Assert.ThrowsAsync<ValidationException>(() => _service.GetFinesAsync(filter));
            _mockRepository.Verify(
                repo => repo.GetFinesAsync(It.IsAny<FineFilter>(), It.IsAny<CancellationToken>()),
                Times.Never);
        }

        [Fact]
        public async Task GetFinesAsync_WhenVehicleRegNoAtMaxLength_DoesNotThrow()
        {
            // Arrange (exactly 20 characters)
            var filter = new FineFilter { VehicleRegNo = new string('A', 20) };
            _mockRepository.Setup(repo => repo.GetFinesAsync(It.IsAny<FineFilter>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new List<FinesResponse>());

            // Act
            var result = await _service.GetFinesAsync(filter);

            // Assert
            Assert.NotNull(result);
        }

        [Fact]
        public async Task GetFinesAsync_WhenNoFinesMatch_ReturnsEmptyCollection()
        {
            // Arrange
            _mockRepository.Setup(repo => repo.GetFinesAsync(It.IsAny<FineFilter>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new List<FinesResponse>());

            // Act
            var result = await _service.GetFinesAsync(new FineFilter());

            // Assert
            Assert.NotNull(result);
            Assert.Empty(result);
        }

        [Fact]
        public async Task GetFinesAsync_WhenRepositoryThrowsException_PropagatesException()
        {
            // Arrange
            _mockRepository.Setup(repo => repo.GetFinesAsync(It.IsAny<FineFilter>(), It.IsAny<CancellationToken>()))
                .ThrowsAsync(new Exception("Database error"));

            // Act & Assert
            await Assert.ThrowsAsync<Exception>(() => _service.GetFinesAsync(new FineFilter()));
        }

        private static List<FinesResponse> GetSampleResponses()
        {
            return new List<FinesResponse>
            {
                new FinesResponse { Id = 1, FineNo = "FN-001", FineDate = new DateTime(2024, 1, 15), FineType = FineType.Speeding, VehicleRegNo = "ABC123", VehicleDriverName = "John Doe", CustomerName = "Acme Corporation Ltd" },
                new FinesResponse { Id = 2, FineNo = "FN-002", FineDate = new DateTime(2024, 1, 20), FineType = FineType.Parking, VehicleRegNo = "XYZ789", VehicleDriverName = "Jane Smith", CustomerName = "Tech Solutions UK" },
                new FinesResponse { Id = 3, FineNo = "FN-003", FineDate = new DateTime(2024, 2, 5), FineType = FineType.RedLightViolation, VehicleRegNo = "DEF456", VehicleDriverName = "Bob Johnson", CustomerName = "Global Logistics Services" }
            };
        }
    }
}
