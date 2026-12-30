using System;

namespace CurrencyConverterApp.Models
{
    public class ConversionResult
    {
        public string FromCode { get; private set; }
        public string ToCode { get; private set; }
        public decimal InputAmount { get; private set; }
        public decimal ConvertedAmount { get; private set; }
        public decimal UnitRate { get; private set; }
        public DateTime RatesDate { get; private set; }

        public ConversionResult(
            string fromCode,
            string toCode,
            decimal inputAmount,
            decimal convertedAmount,
            decimal unitRate,
            DateTime ratesDate)
        {
            FromCode = fromCode;
            ToCode = toCode;
            InputAmount = inputAmount;
            ConvertedAmount = convertedAmount;
            UnitRate = unitRate;
            RatesDate = ratesDate;
        }
    }
}
