using System;
using CurrencyConverterApp.Interfaces;
using CurrencyConverterApp.Models;

namespace CurrencyConverterApp.Services
{
    public abstract class BaseRateCalculator : ICurrencyConverter
    {
        public ConversionResult Convert(decimal amount, string fromCode, string toCode, DailyRates dailyRates)
        {
            if (dailyRates == null)
            {
                throw new InvalidOperationException("لا توجد أسعار صرف متاحة لإجراء عملية التحويل.");
            }

            if (amount < 0m)
            {
                throw new ArgumentOutOfRangeException("amount", "يجب أن يكون المبلغ قيمة رقمية غير سالبة.");
            }

            if (string.IsNullOrWhiteSpace(fromCode) || string.IsNullOrWhiteSpace(toCode))
            {
                throw new ArgumentException("يرجى اختيار العملة المصدر والعملة الهدف.");
            }

            string normalizedFrom = fromCode.Trim().ToUpperInvariant();
            string normalizedTo = toCode.Trim().ToUpperInvariant();

            decimal fromRate;
            if (!dailyRates.TryGetRate(normalizedFrom, out fromRate) || fromRate <= 0m)
            {
                throw new ArgumentException(string.Format("العملة المصدر ({0}) غير متوفرة في أحدث ملف أسعار.", normalizedFrom));
            }

            decimal toRate;
            if (!dailyRates.TryGetRate(normalizedTo, out toRate) || toRate <= 0m)
            {
                throw new ArgumentException(string.Format("العملة الهدف ({0}) غير متوفرة في أحدث ملف أسعار.", normalizedTo));
            }

            decimal convertedAmount = ComputeConvertedAmount(amount, fromRate, toRate);
            decimal unitRate = ComputeUnitRate(fromRate, toRate);

            return new ConversionResult(
                normalizedFrom,
                normalizedTo,
                amount,
                convertedAmount,
                unitRate,
                dailyRates.Date);
        }

        protected abstract decimal ComputeConvertedAmount(decimal amount, decimal fromRate, decimal toRate);

        protected virtual decimal ComputeUnitRate(decimal fromRate, decimal toRate)
        {
            return toRate / fromRate;
        }
    }
}
