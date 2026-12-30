namespace CurrencyConverterApp.Models
{
    public class CurrencyRateRow
    {
        public string Code { get; private set; }
        public string CurrencyName { get; private set; }
        public decimal RatePerUsd { get; private set; }

        public CurrencyRateRow(string code, string currencyName, decimal ratePerUsd)
        {
            Code = code;
            CurrencyName = currencyName;
            RatePerUsd = ratePerUsd;
        }
    }
}
