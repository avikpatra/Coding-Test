using Asp.Versioning;
using Infrastructure.Repositories;
using Microsoft.AspNetCore.Mvc;
using PremiumCalculatorAPI.Application.Services;
using PremiumCalculatorAPI.Domain.Exceptions;
using System.Net;

namespace PremiumCalculatorAPI.Controllers
{
    /// <summary>
    /// Controller that exposes premium calculation endpoints.
    /// </summary>
    [ApiController]
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/[controller]")]
    public class PremiumController : ControllerBase
    {
        private readonly IOccupationRepository _repo;
        private readonly IPremiumCalculatorService _service;
        private readonly ILogger<PremiumController> _logger;

        public PremiumController(IOccupationRepository repo, IPremiumCalculatorService service, ILogger<PremiumController> logger)
        {
            _repo = repo;
            _service = service;
            _logger = logger;
        }

        /// <summary>
        /// Returns list of occupations.
        /// </summary>
        [HttpGet("occupations")]
        public IActionResult GetOccupations()
        {
            _logger.LogInformation("Fetching occupations list");
            var occupations = _repo.GetOccupations().Select(o => new { o.Id, o.Name }).ToList();
            return Ok(occupations);
        }

        /// <summary>
        /// Calculate monthly premium for a request.
        /// </summary>
        [HttpPost("calculate")]
        public IActionResult CalculatePremium(PremiumRequestDto request)
        {
            if (request is null)
            {
                throw new PremiumCalculatorException("Request body is required.", HttpStatusCode.BadRequest);
            }

            // Basic request validation
            if (string.IsNullOrWhiteSpace(request.Occupation))
            {
                throw new PremiumCalculatorException("Occupation is required.", HttpStatusCode.BadRequest);
            }

            if (request.AgeNextBirthday <= 0)
            {
                throw new PremiumCalculatorException("AgeNextBirthday must be greater than zero.", HttpStatusCode.BadRequest);
            }

            if (request.DeathSumInsured <= 0)
            {
                throw new PremiumCalculatorException("DeathSumInsured must be greater than zero.", HttpStatusCode.BadRequest);
            }

            _logger.LogInformation("Calculating premium for Occupation={Occupation}, Age={Age}, DSI={DSI}",
                request.Occupation, request.AgeNextBirthday, request.DeathSumInsured);

            var rating = _repo.GetRatingByOccupation(request.Occupation);
            var premium = _service.CalculatePremium(request.DeathSumInsured, rating.Factor, request.AgeNextBirthday);

            _logger.LogInformation("Premium calculated successfully: {Premium}", premium);
            return Ok(new PremiumResponseDto { MonthlyPremium = premium });
        }
    }
}