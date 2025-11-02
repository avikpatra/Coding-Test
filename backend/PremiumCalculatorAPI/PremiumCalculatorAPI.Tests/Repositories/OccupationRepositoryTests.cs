using Infrastructure.Data;
using Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;
using PremiumCalculatorAPI.Domain.Exceptions;
using System;
using System.Linq;
using System.Net;
using Xunit;

namespace PremiumCalculatorAPI.Tests.Repositories
{
    public class OccupationRepositoryTests
    {
        private AppDbContext CreateInMemoryDbContext(string dbName)
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(databaseName: dbName)
                .Options;

            var ctx = new AppDbContext(options);
            return ctx;
        }

        [Fact]
        public void GetOccupations_ReturnsSeededOccupations()
        {
            // Arrange
            var dbName = Guid.NewGuid().ToString();
            using var ctx = CreateInMemoryDbContext(dbName);

            ctx.Ratings.Add(new OccupationRating { Id = 1, RatingName = "Low", Factor = 1.0m });
            ctx.Occupations.Add(new Occupation { Id = 1, Name = "Builder", RatingId = 1 });
            ctx.SaveChanges();

            var logger = new Mock<ILogger<OccupationRepository>>();
            var repo = new OccupationRepository(ctx, logger.Object);

            // Act
            var occupations = repo.GetOccupations();

            // Assert
            Assert.NotNull(occupations);
            Assert.Single(occupations);
            Assert.Equal("Builder", occupations.First().Name);
        }

        [Fact]
        public void GetRatingByOccupation_ReturnsCorrectRating()
        {
            // Arrange
            var dbName = Guid.NewGuid().ToString();
            using var ctx = CreateInMemoryDbContext(dbName);

            ctx.Ratings.Add(new OccupationRating { Id = 10, RatingName = "High", Factor = 2.5m });
            ctx.Occupations.Add(new Occupation { Id = 5, Name = "Pilot", RatingId = 10 });
            ctx.SaveChanges();

            var logger = new Mock<ILogger<OccupationRepository>>();
            var repo = new OccupationRepository(ctx, logger.Object);

            // Act
            var rating = repo.GetRatingByOccupation("Pilot");

            // Assert
            Assert.NotNull(rating);
            Assert.Equal(2.5m, rating.Factor);
        }

        [Fact]
        public void GetRatingByOccupation_EmptyOccupation_ThrowsBadRequest()
        {
            // Arrange
            var dbName = Guid.NewGuid().ToString();
            using var ctx = CreateInMemoryDbContext(dbName);
            var logger = new Mock<ILogger<OccupationRepository>>();
            var repo = new OccupationRepository(ctx, logger.Object);

            // Act & Assert
            var ex = Assert.Throws<PremiumCalculatorException>(() => repo.GetRatingByOccupation(string.Empty));
            Assert.Equal(HttpStatusCode.BadRequest, ex.StatusCode);
            Assert.Equal("Occupation name cannot be empty", ex.Message);
        }

        [Fact]
        public void GetRatingByOccupation_NotFound_ThrowsNotFound()
        {
            // Arrange
            var dbName = Guid.NewGuid().ToString();
            using var ctx = CreateInMemoryDbContext(dbName);
            ctx.Ratings.Add(new OccupationRating { Id = 1, RatingName = "Low", Factor = 1.0m });
            ctx.Occupations.Add(new Occupation { Id = 1, Name = "Teacher", RatingId = 1 });
            ctx.SaveChanges();

            var logger = new Mock<ILogger<OccupationRepository>>();
            var repo = new OccupationRepository(ctx, logger.Object);
            // Act & Assert
            var ex = Assert.Throws<PremiumCalculatorException>(() => repo.GetRatingByOccupation("UnknownOccupation"));
            Assert.Equal(HttpStatusCode.NotFound, ex.StatusCode);
            Assert.Equal("No rating found for occupation 'UnknownOccupation'", ex.Message);
        }
    }
}