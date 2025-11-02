using System.Net;

namespace PremiumCalculatorAPI.Domain.Exceptions
{
    public class PremiumCalculatorException : Exception
    {
        public HttpStatusCode StatusCode { get; }

        public PremiumCalculatorException(string message, HttpStatusCode statusCode = HttpStatusCode.InternalServerError) 
            : base(message)
        {
            StatusCode = statusCode;
        }

        public PremiumCalculatorException(string message, Exception innerException, HttpStatusCode statusCode = HttpStatusCode.InternalServerError) 
            : base(message, innerException)
        {
            StatusCode = statusCode;
        }
    }
}