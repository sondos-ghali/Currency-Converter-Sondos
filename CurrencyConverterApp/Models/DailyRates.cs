using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;

namespace CurrencyConverterApp.Models
{
    public class DailyRates
    {
        private readonly Dictionary<string, decimal> _rates;

        public DateTime Date { get; private set; }
        public string BaseCurrency { get; private set; }
        public IReadOnlyDictionary<string, decimal> Rates { get; private set; }

        public DailyRates(DateTime date, string baseCurrency, Dictionary<string, decimal> rates)
        {
            if (string.IsNullOrWhiteSpace(baseCurrency) ||
                !string.Equals(baseCurrency.Trim(), "USD", StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidDataException("يجب أن تكون العملة المرجعية (base) هي USD.");
            }

            if (rates == null || rates.Count == 0)
            {
                throw new InvalidDataException("قاموس أسعار العملات (rates) فارغ أو غير صالح.");
            }

            _rates = new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase);

            foreach (KeyValuePair<string, decimal> entry in rates)
            {
                if (string.IsNullOrWhiteSpace(entry.Key))
                {
                    throw new InvalidDataException("يوجد رمز عملة فارغ في ملف الأسعار.");
                }

                if (entry.Value <= 0m)
                {
                    throw new InvalidDataException(
                        string.Format("سعر العملة ({0}) يجب أن يكون قيمة موجبة أكبر من الصفر.", entry.Key));
                }

                _rates[entry.Key.Trim().ToUpperInvariant()] = entry.Value;
            }

            decimal usdRate;
            if (!_rates.TryGetValue("USD", out usdRate) || usdRate != 1m)
            {
                throw new InvalidDataException("يجب أن يحتوي الملف على الدولار الأمريكي (USD) بسعر يساوي 1.");
            }

            Date = date.Date;
            BaseCurrency = "USD";
            Rates = new ReadOnlyDictionary<string, decimal>(_rates);
        }

        public bool TryGetRate(string currencyCode, out decimal rate)
        {
            rate = 0m;
            if (string.IsNullOrWhiteSpace(currencyCode))
            {
                return false;
            }

            return _rates.TryGetValue(currencyCode.Trim().ToUpperInvariant(), out rate);
        }

        public List<string> GetCurrencyCodes()
        {
            return new List<string>(_rates.Keys);
        }
    }
}
