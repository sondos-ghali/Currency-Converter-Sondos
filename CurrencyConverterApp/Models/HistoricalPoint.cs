using System;

namespace CurrencyConverterApp.Models
{
    public class HistoricalPoint
    {
        public DateTime Date { get; private set; }
        public decimal Rate { get; private set; }

        public HistoricalPoint(DateTime date, decimal rate)
        {
            Date = date.Date;
            Rate = rate;
        }
    }
}
