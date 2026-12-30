namespace CurrencyConverterApp.Services
{
    public class StandardCurrencyConverter : BaseRateCalculator
    {
        protected override decimal ComputeConvertedAmount(decimal amount, decimal fromRate, decimal toRate)
        {
            return (amount * toRate) / fromRate;
        }
    }
}
