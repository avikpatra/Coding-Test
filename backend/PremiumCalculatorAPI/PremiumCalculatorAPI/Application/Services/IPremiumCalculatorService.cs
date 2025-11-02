namespace PremiumCalculatorAPI.Application.Services
{
    public interface IPremiumCalculatorService
    {
        decimal CalculatePremium(decimal deathSumInsured, decimal factor, int age);
    }
}