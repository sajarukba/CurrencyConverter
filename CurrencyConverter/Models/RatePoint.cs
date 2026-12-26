using System;

namespace CurrencyConverter.Models
{
    public class RatePoint
    {
        public DateTime Date { get; private set; }
        public decimal Rate { get; private set; }

        public RatePoint(DateTime date, decimal rate)
        {
            Date = date;
            Rate = rate;
        }
    }
}
