using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Web.Script.Serialization;
using CurrencyConverterApp.Interfaces;
using CurrencyConverterApp.Models;

namespace CurrencyConverterApp.Services
{
    public class RatesArchiveService : IRateRepository
    {
        private readonly SortedList<DateTime, DailyRates> _archive = new SortedList<DateTime, DailyRates>();
        private readonly JavaScriptSerializer _serializer = new JavaScriptSerializer();

        public bool HasData
        {
            get { return _archive.Count > 0; }
        }

        public int LoadDirectory(string folderPath, out List<string> errors)
        {
            errors = new List<string>();

            if (string.IsNullOrWhiteSpace(folderPath) || !Directory.Exists(folderPath))
            {
                errors.Add("مجلد ملفات الأسعار (Data) غير موجود.");
                return 0;
            }

            string[] jsonFiles = Directory.GetFiles(folderPath, "*.json");
            return ImportFiles(jsonFiles, out errors);
        }

        public int ImportFiles(IEnumerable<string> filePaths, out List<string> errors)
        {
            errors = new List<string>();
            int importedCount = 0;

            if (filePaths == null)
            {
                return 0;
            }

            foreach (string filePath in filePaths)
            {
                try
                {
                    DailyRates dailyRates = ParseAndValidateFile(filePath);
                    _archive[dailyRates.Date] = dailyRates;
                    importedCount++;
                }
                catch (Exception ex)
                {
                    string fileName = Path.GetFileName(filePath);
                    errors.Add(string.Format("{0}: {1}", fileName, ex.Message));
                }
            }

            return importedCount;
        }

        public List<DateTime> GetAvailableDates()
        {
            return new List<DateTime>(_archive.Keys);
        }

        public DailyRates GetRatesByDate(DateTime date)
        {
            DailyRates dailyRates;
            if (_archive.TryGetValue(date.Date, out dailyRates))
            {
                return dailyRates;
            }

            return null;
        }

        public DailyRates GetLatestRates()
        {
            if (_archive.Count == 0)
            {
                return null;
            }

            return _archive.Values[_archive.Count - 1];
        }

        public List<CurrencyRateRow> GetRateRowsByDate(DateTime date)
        {
            List<CurrencyRateRow> rows = new List<CurrencyRateRow>();
            DailyRates dailyRates = GetRatesByDate(date);
            if (dailyRates == null)
            {
                return rows;
            }

            foreach (KeyValuePair<string, decimal> kvp in dailyRates.Rates)
            {
                rows.Add(new CurrencyRateRow(
                    kvp.Key,
                    CurrencyMetadata.GetArabicName(kvp.Key),
                    kvp.Value));
            }

            return rows;
        }

        public SortedList<DateTime, DailyRates> GetArchiveSnapshot()
        {
            SortedList<DateTime, DailyRates> snapshot = new SortedList<DateTime, DailyRates>();
            foreach (KeyValuePair<DateTime, DailyRates> kvp in _archive)
            {
                snapshot.Add(kvp.Key, kvp.Value);
            }

            return snapshot;
        }

        private DailyRates ParseAndValidateFile(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath) || !File.Exists(filePath))
            {
                throw new FileNotFoundException("الملف غير موجود.", filePath);
            }

            string jsonText = File.ReadAllText(filePath);
            if (string.IsNullOrWhiteSpace(jsonText))
            {
                throw new InvalidDataException("الملف فارغ.");
            }

            Dictionary<string, object> root;
            try
            {
                root = _serializer.Deserialize<Dictionary<string, object>>(jsonText);
            }
            catch (Exception)
            {
                throw new InvalidDataException("تنسيق ملف JSON غير صالح.");
            }

            if (root == null)
            {
                throw new InvalidDataException("تعذر قراءة محتوى ملف JSON.");
            }

            object dateObj;
            if (!root.TryGetValue("date", out dateObj) || dateObj == null)
            {
                throw new InvalidDataException("الحقل (date) مفقود.");
            }

            DateTime parsedDate;
            string dateString = dateObj.ToString().Trim();
            if (!DateTime.TryParseExact(
                    dateString,
                    "yyyy-MM-dd",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out parsedDate))
            {
                throw new InvalidDataException("صيغة التاريخ غير صحيحة، يجب أن تكون yyyy-MM-dd.");
            }

            object baseObj;
            if (!root.TryGetValue("base", out baseObj) || baseObj == null)
            {
                throw new InvalidDataException("الحقل (base) مفقود.");
            }

            string baseCurrency = baseObj.ToString().Trim();

            object ratesObj;
            if (!root.TryGetValue("rates", out ratesObj) || !(ratesObj is Dictionary<string, object>))
            {
                throw new InvalidDataException("الحقل (rates) مفقود أو غير صالح.");
            }

            Dictionary<string, object> rawRates = (Dictionary<string, object>)ratesObj;
            Dictionary<string, decimal> parsedRates = new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase);

            foreach (KeyValuePair<string, object> item in rawRates)
            {
                if (item.Value == null)
                {
                    throw new InvalidDataException(string.Format("قيمة سعر العملة ({0}) فارغة.", item.Key));
                }

                decimal rateValue;
                try
                {
                    rateValue = Convert.ToDecimal(item.Value, CultureInfo.InvariantCulture);
                }
                catch (Exception)
                {
                    throw new InvalidDataException(string.Format("سعر العملة ({0}) ليس رقماً صالحاً.", item.Key));
                }

                parsedRates[item.Key] = rateValue;
            }

            return new DailyRates(parsedDate, baseCurrency, parsedRates);
        }
    }
}
