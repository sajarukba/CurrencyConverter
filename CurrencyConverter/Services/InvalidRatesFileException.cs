using System;

namespace CurrencyConverter.Services
{
    // استثناء خاص فينا لما يكون ملف الاسعار فيه مشكلة
    public class InvalidRatesFileException : Exception
    {
        public InvalidRatesFileException(string message)
            : base(message)
        {
        }

        public InvalidRatesFileException(string message, Exception innerException)
            : base(message, innerException)
        {
        }
    }
}
