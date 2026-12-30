using System.Collections.Generic;

namespace CurrencyConverterApp.Models
{
    public class HistoricalStats
    {
        public string CurrencyCode { get; private set; }
        public List<HistoricalPoint> Points { get; private set; }
        public int DaysCount { get; private set; }
        public decimal MinRate { get; private set; }
        public decimal MaxRate { get; private set; }
        public decimal AverageRate { get; private set; }

        public HistoricalStats(
            string currencyCode,
            List<HistoricalPoint> points,
            decimal minRate,
            decimal maxRate,
            decimal averageRate)
        {
            CurrencyCode = currencyCode;
            Points = points ?? new List<HistoricalPoint>();
            DaysCount = Points.Count;
            MinRate = minRate;
            MaxRate = maxRate;
            AverageRate = averageRate;
        }
    }
}
