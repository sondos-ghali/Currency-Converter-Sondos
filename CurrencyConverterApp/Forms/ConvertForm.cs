using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows.Forms;
using CurrencyConverterApp.Interfaces;
using CurrencyConverterApp.Models;

namespace CurrencyConverterApp.Forms
{
    public partial class ConvertForm : BaseChildForm
    {
        private readonly IRateRepository _rateRepository;
        private readonly ICurrencyConverter _converter;
        private readonly IFavoritesService _favoritesService;
        private bool _isUpdatingControls;

        public ConvertForm(
            IRateRepository rateRepository,
            ICurrencyConverter converter,
            IFavoritesService favoritesService)
        {
            if (rateRepository == null) throw new ArgumentNullException("rateRepository");
            if (converter == null) throw new ArgumentNullException("converter");
            if (favoritesService == null) throw new ArgumentNullException("favoritesService");

            _rateRepository = rateRepository;
            _converter = converter;
            _favoritesService = favoritesService;

            InitializeComponent();
        }

        public override void RefreshView()
        {
            string currentFrom = cmbFromCurrency.SelectedItem as string;
            string currentTo = cmbToCurrency.SelectedItem as string;
            LoadLatestCurrencies(currentFrom, currentTo);
        }

        public void SetCurrencyPair(string fromCode, string toCode)
        {
            LoadLatestCurrencies(fromCode, toCode);
        }

        private void LoadLatestCurrencies(string preferredFrom, string preferredTo)
        {
            _isUpdatingControls = true;
            try
            {
                DailyRates latest = _rateRepository.GetLatestRates();
                cmbFromCurrency.Items.Clear();
                cmbToCurrency.Items.Clear();

                if (latest == null)
                {
                    lblLatestDate.Text = "أحدث تاريخ للأسعار: لا توجد بيانات متاحة";
                    txtResult.Clear();
                    lblUnitRate.Text = string.Empty;
                    return;
                }

                lblLatestDate.Text = string.Format(
                    "أحدث تاريخ للأسعار: {0}",
                    latest.Date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));

                List<string> codes = latest.GetCurrencyCodes();
                foreach (string code in codes)
                {
                    cmbFromCurrency.Items.Add(code);
                    cmbToCurrency.Items.Add(code);
                }

                SelectOrDefault(cmbFromCurrency, preferredFrom, "USD", 0);
                SelectOrDefault(cmbToCurrency, preferredTo, "ILS", codes.Count > 1 ? 1 : 0);
            }
            finally
            {
                _isUpdatingControls = false;
            }

            PerformConversion(false);
        }

        private static void SelectOrDefault(ComboBox comboBox, string preferred, string fallback, int fallbackIndex)
        {
            if (comboBox.Items.Count == 0)
            {
                return;
            }

            if (!string.IsNullOrWhiteSpace(preferred) && comboBox.Items.Contains(preferred))
            {
                comboBox.SelectedItem = preferred;
            }
            else if (comboBox.Items.Contains(fallback))
            {
                comboBox.SelectedItem = fallback;
            }
            else if (fallbackIndex >= 0 && fallbackIndex < comboBox.Items.Count)
            {
                comboBox.SelectedIndex = fallbackIndex;
            }
        }

        private void InputChanged(object sender, EventArgs e)
        {
            if (_isUpdatingControls)
            {
                return;
            }

            PerformConversion(false);
        }

        private void BtnConvert_Click(object sender, EventArgs e)
        {
            PerformConversion(true);
        }

        private void BtnSwap_Click(object sender, EventArgs e)
        {
            if (cmbFromCurrency.SelectedItem == null || cmbToCurrency.SelectedItem == null)
            {
                return;
            }

            _isUpdatingControls = true;
            try
            {
                object temp = cmbFromCurrency.SelectedItem;
                cmbFromCurrency.SelectedItem = cmbToCurrency.SelectedItem;
                cmbToCurrency.SelectedItem = temp;
            }
            finally
            {
                _isUpdatingControls = false;
            }

            PerformConversion(false);
        }

        private void BtnAddFavorite_Click(object sender, EventArgs e)
        {
            string fromCode = cmbFromCurrency.SelectedItem as string;
            string toCode = cmbToCurrency.SelectedItem as string;

            if (string.IsNullOrWhiteSpace(fromCode) || string.IsNullOrWhiteSpace(toCode))
            {
                ShowRtlMessage("يرجى اختيار العملتين أولاً قبل الإضافة إلى المفضلة.", "تنبيه", MessageBoxIcon.Warning);
                return;
            }

            bool added = _favoritesService.AddFavorite(fromCode, toCode);
            if (added)
            {
                ShowRtlMessage(
                    string.Format("تمت إضافة الزوج ({0} → {1}) إلى المفضلة بنجاح.", fromCode, toCode),
                    "المفضلة",
                    MessageBoxIcon.Information);
            }
            else
            {
                ShowRtlMessage(
                    string.Format("الزوج ({0} → {1}) موجود مسبقاً في المفضلة.", fromCode, toCode),
                    "المفضلة",
                    MessageBoxIcon.Information);
            }
        }

        private void PerformConversion(bool showValidationErrors)
        {
            DailyRates latest = _rateRepository.GetLatestRates();
            if (latest == null)
            {
                txtResult.Clear();
                lblUnitRate.Text = string.Empty;
                if (showValidationErrors)
                {
                    ShowRtlMessage("لا توجد ملفات أسعار صرف متاحة للتحويل.", "خطأ", MessageBoxIcon.Error);
                }
                return;
            }

            string fromCode = cmbFromCurrency.SelectedItem as string;
            string toCode = cmbToCurrency.SelectedItem as string;
            if (string.IsNullOrWhiteSpace(fromCode) || string.IsNullOrWhiteSpace(toCode))
            {
                txtResult.Clear();
                lblUnitRate.Text = string.Empty;
                return;
            }

            decimal amount;
            string rawAmount = txtAmount.Text.Trim();
            if (!decimal.TryParse(rawAmount, NumberStyles.Number, CultureInfo.InvariantCulture, out amount) &&
                !decimal.TryParse(rawAmount, NumberStyles.Number, CultureInfo.CurrentCulture, out amount))
            {
                txtResult.Clear();
                lblUnitRate.Text = string.Empty;
                if (showValidationErrors)
                {
                    ShowRtlMessage("يرجى إدخال مبلغ رقمي صحيح.", "مدخل غير صالح", MessageBoxIcon.Warning);
                    txtAmount.Focus();
                }
                return;
            }

            if (amount < 0m)
            {
                txtResult.Clear();
                lblUnitRate.Text = string.Empty;
                if (showValidationErrors)
                {
                    ShowRtlMessage("يجب أن يكون المبلغ قيمة غير سالبة (أكبر من أو تساوي صفراً).", "مدخل غير صالح", MessageBoxIcon.Warning);
                    txtAmount.Focus();
                }
                return;
            }

            try
            {
                ConversionResult result = _converter.Convert(amount, fromCode, toCode, latest);
                txtResult.Text = string.Format(
                    CultureInfo.InvariantCulture,
                    "{0:0.0000} {1}",
                    result.ConvertedAmount,
                    result.ToCode);

                lblUnitRate.Text = string.Format(
                    CultureInfo.InvariantCulture,
                    "1 {0} = {1:0.000000} {2}",
                    result.FromCode,
                    result.UnitRate,
                    result.ToCode);
            }
            catch (Exception ex)
            {
                txtResult.Clear();
                lblUnitRate.Text = string.Empty;
                if (showValidationErrors)
                {
                    ShowRtlMessage(ex.Message, "خطأ في التحويل", MessageBoxIcon.Error);
                }
            }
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
