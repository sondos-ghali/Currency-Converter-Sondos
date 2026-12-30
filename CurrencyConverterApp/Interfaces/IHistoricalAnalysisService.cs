using System;
using System.Collections.Generic;
using CurrencyConverterApp.Models;

namespace CurrencyConverterApp.Interfaces
{
    public interface IHistoricalAnalysisService
    {
        List<string> GetAnalyzableCurrencies();
        HistoricalStats Analyze(string currencyCode, DateTime fromDate, DateTime toDate);
    }
}
