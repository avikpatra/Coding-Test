using Microsoft.Extensions.Logging;
using Moq;
using PremiumCalculatorAPI.Application.Services;
using System;
using Xunit;

namespace PremiumCalculatorAPI.Tests.Services
{
    public class PremiumCalculatorServiceTests
    {
        private readonly PremiumCalculatorService _service;

        public PremiumCalculatorServiceTests()
        {
            var loggerMock = new Mock<ILogger<PremiumCalculatorService>>();
            _service = new PremiumCalculatorService(loggerMock.Object);
        }

        [Fact]
        public void CalculatePremium_ValidInputs_ReturnsExpectedValue()
        {
            // Arrange
            decimal dsi = 100000m; // death sum insured
            decimal factor = 1.5m;
            int age = 30;

            // Formula in service: (deathSumInsured * factor * age) / 1000 * 12
            var expected = (dsi * factor * age) / 1000m * 12m;

            // Act
            var actual = _service.CalculatePremium(dsi, factor, age);

            // Assert
            Assert.Equal(expected, actual);
        }

        [Theory]
        [InlineData(0, 1.0, 30)]
        [InlineData(10000, 0, 30)]
        [InlineData(10000, 1.0, 0)]
        public void CalculatePremium_InvalidInputs_ThrowsArgumentException(decimal dsi, decimal factor, int age)
        {
            // Act & Assert
            Assert.Throws<ArgumentException>(() => _service.CalculatePremium(dsi, factor, age));
        }
    }
}