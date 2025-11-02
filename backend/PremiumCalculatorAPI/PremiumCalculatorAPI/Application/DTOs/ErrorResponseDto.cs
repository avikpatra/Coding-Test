namespace PremiumCalculatorAPI.Application.DTOs
{
    public class ErrorResponseDto
    {
        public string Message { get; set; }
        public string Detail { get; set; }
        public int StatusCode { get; set; }
        public string TraceId { get; set; }
    }
}