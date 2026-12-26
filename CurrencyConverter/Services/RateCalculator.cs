using System;
using CurrencyConverter.Models;

namespace CurrencyConverter.Services
{
    public class RateCalculator
    {
        public decimal GetRate(DailyRates day, string fromCode, string toCode)
        {
            return day.Rates[toCode] / day.Rates[fromCode];
        }

        // القانون: المبلغ * (سعر العملة الي بنحول لها / سعر العملة الي بنحول منها)
        public decimal Convert(decimal amount, DailyRates day, string fromCode, string toCode)
        {
            if (amount < 0)
            {
                throw new ArgumentException("المبلغ لا يمكن أن يكون سالباً");
            }

            return amount * GetRate(day, fromCode, toCode);
        }
    }
}
