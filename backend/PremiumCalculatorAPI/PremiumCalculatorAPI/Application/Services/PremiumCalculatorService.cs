namespace PremiumCalculatorAPI.Application.Services
{
    /// <summary>
    /// Application service that contains premium calculation logic.
    /// </summary>
    public class PremiumCalculatorService : IPremiumCalculatorService
    {
        private readonly ILogger<PremiumCalculatorService> _logger;

        public PremiumCalculatorService(ILogger<PremiumCalculatorService> logger)
        {
            _logger = logger;
        }

        /// <summary>
        /// Calculates the monthly premium using the project formula.
        /// Throws ArgumentException when inputs are invalid.
        /// </summary>
        public decimal CalculatePremium(decimal deathSumInsured, decimal factor, int age)
        {
            if (deathSumInsured <= 0) throw new ArgumentException("DeathSumInsured must be greater than zero.", nameof(deathSumInsured));
            if (factor <= 0) throw new ArgumentException("Factor must be greater than zero.", nameof(factor));
            if (age <= 0) throw new ArgumentException("Age must be greater than zero.", nameof(age));

            try
            {
                _logger.LogDebug("Calculating premium: DSI={DSI}, Factor={Factor}, Age={Age}", deathSumInsured, factor, age);

                // Formula: (deathSumInsured * factor * age) / 1000 * 12
                var monthly = (deathSumInsured * factor * age) / 1000m * 12m;

                _logger.LogDebug("Calculated monthly premium: {Monthly}", monthly);
                return monthly;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while calculating premium");
                throw;
            }
        }
    }
}