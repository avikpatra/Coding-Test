using Infrastructure.Data;
using PremiumCalculatorAPI.Domain.Exceptions;
using System.Net;

namespace Infrastructure.Repositories
{
    /// <summary>
    /// Repository responsible for occupation and rating data access.
    /// Uses AppDbContext for database operations.
    /// </summary>
    public class OccupationRepository : IOccupationRepository
    {
        private readonly AppDbContext _context;
        private readonly ILogger<OccupationRepository> _logger;

        public OccupationRepository(AppDbContext context, ILogger<OccupationRepository> logger)
        {
            _context = context;
            _logger = logger;
        }

        /// <summary>
        /// Returns all occupations from the database.
        /// Throws PremiumCalculatorException if there's an error accessing the database.
        /// </summary>
        public List<Occupation> GetOccupations()
        {
            try
            {
                _logger.LogDebug("Querying occupations from database");
                var occupations = _context.Occupations.ToList();
                
                if (!occupations.Any())
                {
                    throw new PremiumCalculatorException(
                        "No occupations found in the database",
                        HttpStatusCode.NotFound);
                }
                
                return occupations;
            }
            catch (Exception ex) when (ex is not PremiumCalculatorException)
            {
                _logger.LogError(ex, "Failed to get occupations");
                throw new PremiumCalculatorException(
                    "Failed to retrieve occupations from the database", 
                    ex,
                    HttpStatusCode.InternalServerError);
            }
        }

        /// <summary>
        /// Finds the rating entry for a given occupation name.
        /// Throws PremiumCalculatorException if occupation is invalid or not found.
        /// </summary>
        public OccupationRating GetRatingByOccupation(string occupation)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(occupation))
                {
                    throw new PremiumCalculatorException(
                        "Occupation name cannot be empty",
                        HttpStatusCode.BadRequest);
                }

                _logger.LogDebug("Fetching rating for occupation {Occupation}", occupation);

                var rating = (from o in _context.Occupations
                            join r in _context.Ratings on o.RatingId equals r.Id
                            where o.Name == occupation
                            select r).FirstOrDefault();

                if (rating == null)
                {
                    throw new PremiumCalculatorException(
                        $"No rating found for occupation '{occupation}'",
                        HttpStatusCode.NotFound);
                }

                return rating;
            }
            catch (Exception ex) when (ex is not PremiumCalculatorException)
            {
                _logger.LogError(ex, "Error fetching rating for occupation {Occupation}", occupation);
                throw new PremiumCalculatorException(
                    "Failed to retrieve occupation rating from the database",
                    ex,
                    HttpStatusCode.InternalServerError);
            }
        }
    }
}