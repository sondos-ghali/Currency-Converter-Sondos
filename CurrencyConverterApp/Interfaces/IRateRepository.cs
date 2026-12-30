using System;
using System.Collections.Generic;
using CurrencyConverterApp.Models;

namespace CurrencyConverterApp.Interfaces
{
    public interface IRateRepository
    {
        bool HasData { get; }
        int LoadDirectory(string folderPath, out List<string> errors);
        int ImportFiles(IEnumerable<string> filePaths, out List<string> errors);
        List<DateTime> GetAvailableDates();
        DailyRates GetRatesByDate(DateTime date);
        DailyRates GetLatestRates();
        List<CurrencyRateRow> GetRateRowsByDate(DateTime date);
        SortedList<DateTime, DailyRates> GetArchiveSnapshot();
    }
}
