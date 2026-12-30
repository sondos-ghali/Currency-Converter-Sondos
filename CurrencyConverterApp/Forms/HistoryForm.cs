using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using CurrencyConverterApp.Interfaces;
using CurrencyConverterApp.Models;

namespace CurrencyConverterApp.Forms
{
    public partial class HistoryForm : BaseChildForm
    {
        private readonly IRateRepository _rateRepository;
        private readonly IHistoricalAnalysisService _historicalService;
        private bool _datesInitialized;

        public HistoryForm(IRateRepository rateRepository, IHistoricalAnalysisService historicalService)
        {
            if (rateRepository == null) throw new ArgumentNullException("rateRepository");
            if (historicalService == null) throw new ArgumentNullException("historicalService");

            _rateRepository = rateRepository;
            _historicalService = historicalService;

            InitializeComponent();
        }

        public override void RefreshView()
        {
            string previousSelection = cmbCurrency.SelectedItem as string;
            List<string> currencies = _historicalService.GetAnalyzableCurrencies();

            cmbCurrency.Items.Clear();
            foreach (string code in currencies)
            {
                cmbCurrency.Items.Add(code);
            }

            if (cmbCurrency.Items.Count > 0)
            {
                if (!string.IsNullOrWhiteSpace(previousSelection) && cmbCurrency.Items.Contains(previousSelection))
                {
                    cmbCurrency.SelectedItem = previousSelection;
                }
                else if (cmbCurrency.Items.Contains("ILS"))
                {
                    cmbCurrency.SelectedItem = "ILS";
                }
                else
                {
                    cmbCurrency.SelectedIndex = 0;
                }
            }

            List<DateTime> availableDates = _rateRepository.GetAvailableDates();
            if (availableDates.Count > 0 && !_datesInitialized)
            {
                dtpFrom.Value = availableDates[0];
                dtpTo.Value = availableDates[availableDates.Count - 1];
                _datesInitialized = true;
            }
            else if (availableDates.Count > 0 && dtpTo.Value.Date < availableDates[availableDates.Count - 1])
            {
                dtpTo.Value = availableDates[availableDates.Count - 1];
            }

            if (cmbCurrency.SelectedItem != null && availableDates.Count > 0)
            {
                RenderChart(false);
            }
            else
            {
                ClearChart();
            }
        }

        private void BtnShowChart_Click(object sender, EventArgs e)
        {
            RenderChart(true);
        }

        private void RenderChart(bool showMessages)
        {
            string currencyCode = cmbCurrency.SelectedItem as string;
            if (string.IsNullOrWhiteSpace(currencyCode))
            {
                ClearChart();
                if (showMessages)
                {
                    ShowRtlMessage("لا توجد عملات متاحة للتحليل التاريخي.", "تنبيه", MessageBoxIcon.Warning);
                }
                return;
            }

            DateTime fromDate = dtpFrom.Value.Date;
            DateTime toDate = dtpTo.Value.Date;

            if (fromDate > toDate)
            {
                if (showMessages)
                {
                    ShowRtlMessage(
                        "تاريخ البداية (من تاريخ) يجب أن يكون أقدم من أو يساوي تاريخ النهاية (إلى تاريخ).",
                        "خطأ في الفترة الزمنية",
                        MessageBoxIcon.Warning);
                }
                return;
            }

            try
            {
                HistoricalStats stats = _historicalService.Analyze(currencyCode, fromDate, toDate);
                Series series = chartHistory.Series["RatesSeries"];
                ChartArea area = chartHistory.ChartAreas["MainArea"];
                series.Points.Clear();

                if (stats.DaysCount == 0)
                {
                    ClearChart();
                    if (showMessages)
                    {
                        ShowRtlMessage(
                            "لا توجد بيانات متاحة للعملة المحددة خلال الفترة الزمنية المختارة.",
                            "لا توجد بيانات",
                            MessageBoxIcon.Information);
                    }
                    return;
                }

                foreach (HistoricalPoint point in stats.Points)
                {
                    string dateLabel = point.Date.ToString("dd-MM", CultureInfo.InvariantCulture);
                    int idx = series.Points.AddXY(dateLabel, (double)point.Rate);
                    series.Points[idx].ToolTip = string.Format(
                        CultureInfo.InvariantCulture,
                        "{0:dd-MM-yyyy}: {1:0.0000} {2}",
                        point.Date,
                        point.Rate,
                        stats.CurrencyCode);
                }

                ConfigureYAxisScale(area, stats.MinRate, stats.MaxRate);
                area.AxisY.Title = string.Format("{0} لكل دولار", stats.CurrencyCode);
                area.AxisY.LabelStyle.Format = "0.0000";

                lblStats.Text = string.Format(
                    CultureInfo.InvariantCulture,
                    "عدد الأيام: {0}   |   أدنى سعر: {1:0.0000}   |   أعلى سعر: {2:0.0000}   |   المتوسط الحسابي: {3:0.0000}",
                    stats.DaysCount,
                    stats.MinRate,
                    stats.MaxRate,
                    stats.AverageRate);
            }
            catch (Exception ex)
            {
                ClearChart();
                if (showMessages)
                {
                    ShowRtlMessage(ex.Message, "خطأ في التحليل", MessageBoxIcon.Error);
                }
            }
        }

        private static void ConfigureYAxisScale(ChartArea area, decimal minRate, decimal maxRate)
        {
            double minVal = (double)minRate;
            double maxVal = (double)maxRate;
            double range = maxVal - minVal;

            double padding;
            if (range <= 0.000001)
            {
                padding = Math.Max(minVal * 0.02, 0.01);
            }
            else
            {
                padding = range * 0.2;
            }

            double axisMin = Math.Max(0.0, minVal - padding);
            double axisMax = maxVal + padding;

            area.AxisY.Minimum = axisMin;
            area.AxisY.Maximum = axisMax;
        }

        private void ClearChart()
        {
            chartHistory.Series["RatesSeries"].Points.Clear();
            lblStats.Text = "عدد الأيام: 0   |   أدنى سعر: -   |   أعلى سعر: -   |   المتوسط الحسابي: -";
        }

        private static void ShowRtlMessage(string message, string title, MessageBoxIcon icon)
        {
            MessageBox.Show(
                message,
                title,
                MessageBoxButtons.OK,
                icon,
                MessageBoxDefaultButton.Button1,
                MessageBoxOptions.RtlReading | MessageBoxOptions.RightAlign);
        }
    }
}
