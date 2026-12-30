using CurrencyConverterApp.Models;

namespace CurrencyConverterApp.Interfaces
{
    public interface ICurrencyConverter
    {
        ConversionResult Convert(decimal amount, string fromCode, string toCode, DailyRates dailyRates);
    }
}
