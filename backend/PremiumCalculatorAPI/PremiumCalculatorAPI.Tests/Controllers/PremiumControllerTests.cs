using Infrastructure.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using PremiumCalculatorAPI.Application.Services;
using PremiumCalculatorAPI.Controllers;
using PremiumCalculatorAPI.Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Net;
using Xunit;

namespace PremiumCalculatorAPI.Tests.Controllers
{
    public class PremiumControllerTests
    {
        private readonly Mock<IOccupationRepository> _repoMock;
        private readonly Mock<IPremiumCalculatorService> _serviceMock;
        private readonly Mock<ILogger<PremiumController>> _loggerMock;
        private readonly PremiumController _controller;

        public PremiumControllerTests()
        {
            _repoMock = new Mock<IOccupationRepository>();
            _serviceMock = new Mock<IPremiumCalculatorService>();
            _loggerMock = new Mock<ILogger<PremiumController>>();
            _controller = new PremiumController(_repoMock.Object, _serviceMock.Object, _loggerMock.Object);
        }

        [Fact]
        public void GetOccupations_Success_ReturnsOkWithList()
        {
            // Arrange
            var occupations = new List<Occupation> { new Occupation { Id = 1, Name = "Builder", RatingId = 1 } };
            _repoMock.Setup(r => r.GetOccupations()).Returns(occupations);

            // Act
            var result = _controller.GetOccupations();

            // Assert
            var ok = Assert.IsType<OkObjectResult>(result);
            Assert.NotNull(ok.Value);
        }

        [Fact]
        public void GetOccupations_EmptyList_ThrowsException()
        {
            // Arrange
            _repoMock.Setup(r => r.GetOccupations())
                .Throws(new PremiumCalculatorException("No occupations found in the database", HttpStatusCode.NotFound));

            // Act & Assert
            var ex = Assert.Throws<PremiumCalculatorException>(() => _controller.GetOccupations());
            Assert.Equal(HttpStatusCode.NotFound, ex.StatusCode);
            Assert.Equal("No occupations found in the database", ex.Message);
        }

        [Fact]
        public void GetOccupations_DatabaseError_ThrowsException()
        {
            // Arrange
            _repoMock.Setup(r => r.GetOccupations())
                .Throws(new PremiumCalculatorException("Failed to retrieve occupations from the database", HttpStatusCode.InternalServerError));

            // Act & Assert
            var ex = Assert.Throws<PremiumCalculatorException>(() => _controller.GetOccupations());
            Assert.Equal(HttpStatusCode.InternalServerError, ex.StatusCode);
            Assert.Equal("Failed to retrieve occupations from the database", ex.Message);
        }

        [Fact]
        public void CalculatePremium_NullRequest_ThrowsException()
        {
            // Act & Assert
            var ex = Assert.Throws<PremiumCalculatorException>(() => _controller.CalculatePremium(null!));
            Assert.Equal(HttpStatusCode.BadRequest, ex.StatusCode);
            Assert.Equal("Request body is required.", ex.Message);
        }

        [Fact]
        public void CalculatePremium_EmptyOccupation_ThrowsException()
        {
            // Arrange
            var req = new PremiumRequestDto { Occupation = "", AgeNextBirthday = 30, DeathSumInsured = 100000m };

            // Act & Assert
            var ex = Assert.Throws<PremiumCalculatorException>(() => _controller.CalculatePremium(req));
            Assert.Equal(HttpStatusCode.BadRequest, ex.StatusCode);
            Assert.Equal("Occupation is required.", ex.Message);
        }

        [Fact]
        public void CalculatePremium_InvalidAge_ThrowsException()
        {
            // Arrange
            var req = new PremiumRequestDto { Occupation = "Builder", AgeNextBirthday = 0, DeathSumInsured = 100000m };

            // Act & Assert
            var ex = Assert.Throws<PremiumCalculatorException>(() => _controller.CalculatePremium(req));
            Assert.Equal(HttpStatusCode.BadRequest, ex.StatusCode);
            Assert.Equal("AgeNextBirthday must be greater than zero.", ex.Message);
        }

        [Fact]
        public void CalculatePremium_InvalidDeathSumInsured_ThrowsException()
        {
            // Arrange
            var req = new PremiumRequestDto { Occupation = "Builder", AgeNextBirthday = 30, DeathSumInsured = 0 };

            // Act & Assert
            var ex = Assert.Throws<PremiumCalculatorException>(() => _controller.CalculatePremium(req));
            Assert.Equal(HttpStatusCode.BadRequest, ex.StatusCode);
            Assert.Equal("DeathSumInsured must be greater than zero.", ex.Message);
        }

        [Fact]
        public void CalculatePremium_OccupationNotFound_ThrowsException()
        {
            // Arrange
            var req = new PremiumRequestDto { Occupation = "Unknown", AgeNextBirthday = 25, DeathSumInsured = 10000m };
            _repoMock.Setup(r => r.GetRatingByOccupation("Unknown"))
                .Throws(new PremiumCalculatorException("No rating found for occupation 'Unknown'", HttpStatusCode.NotFound));

            // Act & Assert
            var ex = Assert.Throws<PremiumCalculatorException>(() => _controller.CalculatePremium(req));
            Assert.Equal(HttpStatusCode.NotFound, ex.StatusCode);
            Assert.Equal("No rating found for occupation 'Unknown'", ex.Message);
        }

        [Fact]
        public void CalculatePremium_ValidRequest_ReturnsOkWithPremium()
        {
            // Arrange
            var req = new PremiumRequestDto { Occupation = "Builder", AgeNextBirthday = 30, DeathSumInsured = 100000m };
            var rating = new OccupationRating { Id = 1, RatingName = "Low", Factor = 1.0m };
            _repoMock.Setup(r => r.GetRatingByOccupation("Builder")).Returns(rating);

            // service returns some decimal
            _serviceMock.Setup(s => s.CalculatePremium(req.DeathSumInsured, rating.Factor, req.AgeNextBirthday))
                .Returns(3600m);

            // Act
            var result = _controller.CalculatePremium(req);

            // Assert
            var ok = Assert.IsType<OkObjectResult>(result);
            var dto = Assert.IsType<PremiumResponseDto>(ok.Value);
            Assert.Equal(3600m, dto.MonthlyPremium);
        }
    }
}