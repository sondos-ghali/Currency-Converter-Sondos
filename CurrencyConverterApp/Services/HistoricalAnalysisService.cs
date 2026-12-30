using System;
using System.Collections.Generic;
using CurrencyConverterApp.Interfaces;
using CurrencyConverterApp.Models;

namespace CurrencyConverterApp.Services
{
    public class HistoricalAnalysisService : IHistoricalAnalysisService
    {
        private readonly IRateRepository _rateRepository;

        public HistoricalAnalysisService(IRateRepository rateRepository)
        {
            if (rateRepository == null)
            {
                throw new ArgumentNullException("rateRepository");
            }

            _rateRepository = rateRepository;
        }

        public List<string> GetAnalyzableCurrencies()
        {
            List<string> currencies = new List<string>();
            HashSet<string> seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            SortedList<DateTime, DailyRates> archive = _rateRepository.GetArchiveSnapshot();
            foreach (KeyValuePair<DateTime, DailyRates> entry in archive)
            {
                foreach (string code in entry.Value.GetCurrencyCodes())
                {
                    if (!string.Equals(code, "USD", StringComparison.OrdinalIgnoreCase) && seen.Add(code))
                    {
                        currencies.Add(code);
                    }
                }
            }

            return currencies;
        }

        public HistoricalStats Analyze(string currencyCode, DateTime fromDate, DateTime toDate)
        {
            if (string.IsNullOrWhiteSpace(currencyCode))
            {
                throw new ArgumentException("يرجى اختيار عملة للتحليل.");
            }

            string normalizedCode = currencyCode.Trim().ToUpperInvariant();
            if (string.Equals(normalizedCode, "USD", StringComparison.OrdinalIgnoreCase))
            {
                throw new ArgumentException("لا يمكن تحليل الدولار الأمريكي (USD) مقابل نفسه.");
            }

            if (fromDate.Date > toDate.Date)
            {
                throw new ArgumentException("تاريخ البداية (من تاريخ) يجب أن يكون أقل من أو يساوي تاريخ النهاية (إلى تاريخ).");
            }

            List<HistoricalPoint> points = new List<HistoricalPoint>();
            SortedList<DateTime, DailyRates> archive = _rateRepository.GetArchiveSnapshot();

            decimal minRate = decimal.MaxValue;
            decimal maxRate = decimal.MinValue;
            decimal sum = 0m;

            foreach (KeyValuePair<DateTime, DailyRates> entry in archive)
            {
                DateTime currentDate = entry.Key.Date;
                if (currentDate < fromDate.Date || currentDate > toDate.Date)
                {
                    continue;
                }

                decimal rate;
                if (entry.Value.TryGetRate(normalizedCode, out rate))
                {
                    points.Add(new HistoricalPoint(currentDate, rate));

                    if (rate < minRate)
                    {
                        minRate = rate;
                    }

                    if (rate > maxRate)
                    {
                        maxRate = rate;
                    }

                    sum += rate;
                }
            }

            if (points.Count == 0)
            {
                return new HistoricalStats(normalizedCode, points, 0m, 0m, 0m);
            }

            decimal average = sum / points.Count;
            return new HistoricalStats(normalizedCode, points, minRate, maxRate, average);
        }
    }
}
