using System;
using System.Collections.Generic;

namespace CurrencyConverterApp.Models
{
    public static class CurrencyMetadata
    {
        private static readonly Dictionary<string, string> ArabicNames =
            new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                { "USD", "دولار أمريكي" },
                { "ILS", "شيكل" },
                { "JOD", "دينار أردني" },
                { "EGP", "جنيه مصري" },
                { "SAR", "ريال سعودي" },
                { "AED", "درهم إماراتي" },
                { "KWD", "دينار كويتي" },
                { "QAR", "ريال قطري" },
                { "BHD", "دينار بحريني" },
                { "OMR", "ريال عماني" },
                { "TRY", "ليرة تركية" },
                { "EUR", "يورو" },
                { "GBP", "جنيه إسترليني" },
                { "JPY", "ين ياباني" },
                { "CAD", "دولار كندي" },
                { "CHF", "فرنك سويسري" }
            };

        public static string GetArabicName(string currencyCode)
        {
            if (string.IsNullOrWhiteSpace(currencyCode))
            {
                return string.Empty;
            }

            string name;
            if (ArabicNames.TryGetValue(currencyCode.Trim(), out name))
            {
                return name;
            }

            return currencyCode.Trim().ToUpperInvariant();
        }
    }
}
