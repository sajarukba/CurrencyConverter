using System;
using System.Collections.Generic;
using CurrencyConverter.Models;

namespace CurrencyConverter.Services
{
    public class HistoryAnalyzer
    {
        // بناخد بس الايام الموجودة، الايام الناقصة ما بنحطلها قيم
        public List<RatePoint> GetPoints(RatesArchive archive, string currencyCode,
                                         DateTime fromDate, DateTime toDate)
        {
            List<RatePoint> points = new List<RatePoint>();

            foreach (DailyRates day in archive.GetRange(fromDate, toDate))
            {
                if (day.Rates.ContainsKey(currencyCode))
                {
                    points.Add(new RatePoint(day.GetDate(), day.Rates[currencyCode]));
                }
            }

            return points;
        }

        public HistoryStats Calculate(List<RatePoint> points)
        {
            HistoryStats stats = new HistoryStats();
            if (points.Count == 0)
            {
                return stats;
            }

            decimal min = points[0].Rate;
            decimal max = points[0].Rate;
            decimal sum = 0;

            foreach (RatePoint point in points)
            {
                if (point.Rate < min)
                {
                    min = point.Rate;
                }
                if (point.Rate > max)
                {
                    max = point.Rate;
                }
                sum = sum + point.Rate;
            }

            stats.DaysCount = points.Count;
            stats.MinRate = min;
            stats.MaxRate = max;
            stats.AverageRate = sum / points.Count;
            return stats;
        }
    }
}
