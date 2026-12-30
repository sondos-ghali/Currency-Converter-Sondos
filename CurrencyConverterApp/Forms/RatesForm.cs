using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Windows.Forms;
using CurrencyConverterApp.Interfaces;
using CurrencyConverterApp.Models;

namespace CurrencyConverterApp.Forms
{
    public partial class RatesForm : BaseChildForm
    {
        private readonly IRateRepository _rateRepository;
        private bool _isBindingDates;

        public RatesForm(IRateRepository rateRepository)
        {
            if (rateRepository == null)
            {
                throw new ArgumentNullException("rateRepository");
            }

            _rateRepository = rateRepository;
            InitializeComponent();
            ConfigureColumns();
        }

        private void ConfigureColumns()
        {
            dgvRates.Columns.Clear();

            DataGridViewTextBoxColumn colCode = new DataGridViewTextBoxColumn();
            colCode.Name = "Code";
            colCode.HeaderText = "الرمز";
            colCode.DataPropertyName = "Code";
            colCode.FillWeight = 28;

            DataGridViewTextBoxColumn colName = new DataGridViewTextBoxColumn();
            colName.Name = "CurrencyName";
            colName.HeaderText = "العملة";
            colName.DataPropertyName = "CurrencyName";
            colName.FillWeight = 42;

            DataGridViewTextBoxColumn colRate = new DataGridViewTextBoxColumn();
            colRate.Name = "RatePerUsd";
            colRate.HeaderText = "لكل دولار";
            colRate.DataPropertyName = "RatePerUsd";
            colRate.FillWeight = 30;
            colRate.DefaultCellStyle.Format = "0.0000";
            colRate.DefaultCellStyle.FormatProvider = CultureInfo.InvariantCulture;

            dgvRates.Columns.Add(colCode);
            dgvRates.Columns.Add(colName);
            dgvRates.Columns.Add(colRate);
        }

        public override void RefreshView()
        {
            LoadAvailableDates(null);
        }

        private void LoadAvailableDates(DateTime? preferredDate)
        {
            _isBindingDates = true;
            try
            {
                List<DateTime> dates = _rateRepository.GetAvailableDates();
                cmbDates.DataSource = null;

                if (dates.Count == 0)
                {
                    dgvRates.DataSource = null;
                    lblSummary.Text = "عدد العملات: 0";
                    lblEmptyMessage.Visible = true;
                    lblEmptyMessage.BringToFront();
                    return;
                }

                lblEmptyMessage.Visible = false;
                cmbDates.DataSource = dates;

                if (preferredDate.HasValue && dates.Contains(preferredDate.Value.Date))
                {
                    cmbDates.SelectedItem = preferredDate.Value.Date;
                }
                else
                {
                    cmbDates.SelectedIndex = dates.Count - 1;
                }
            }
            finally
            {
                _isBindingDates = false;
            }

            DisplaySelectedDateRates();
        }

        private void DisplaySelectedDateRates()
        {
            if (cmbDates.SelectedItem == null || !(cmbDates.SelectedItem is DateTime))
            {
                dgvRates.DataSource = null;
                lblSummary.Text = "عدد العملات: 0";
                return;
            }

            DateTime selectedDate = (DateTime)cmbDates.SelectedItem;
            List<CurrencyRateRow> rows = _rateRepository.GetRateRowsByDate(selectedDate);
            dgvRates.DataSource = rows;

            lblSummary.Text = string.Format(
                "عدد العملات: {0}   |   تاريخ البيانات: {1}",
                rows.Count,
                selectedDate.ToString("dd-MM-yyyy", CultureInfo.InvariantCulture));
        }

        private void CmbDates_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_isBindingDates)
            {
                return;
            }

            DisplaySelectedDateRates();
        }

        private void BtnImportJson_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.Title = "اختر ملفات أسعار الصرف (JSON)";
                dialog.Filter = "JSON Files (*.json)|*.json";
                dialog.Multiselect = true;

                if (dialog.ShowDialog() != DialogResult.OK)
                {
                    return;
                }

                List<string> errors;
                int importedCount = _rateRepository.ImportFiles(dialog.FileNames, out errors);

                DateTime? currentSelection = cmbDates.SelectedItem as DateTime?;
                LoadAvailableDates(importedCount > 0 ? (DateTime?)null : currentSelection);

                StringBuilder report = new StringBuilder();
                if (importedCount > 0)
                {
                    report.AppendLine(string.Format("تم استيراد {0} ملف بنجاح وتحديث الأرشيف.", importedCount));
                }

                if (errors.Count > 0)
                {
                    report.AppendLine();
                    report.AppendLine("الملفات التي تعذر قراءتها أو التحقق منها:");
                    foreach (string err in errors)
                    {
                        report.AppendLine("- " + err);
                    }
                }

                MessageBoxIcon icon = errors.Count > 0
                    ? (importedCount > 0 ? MessageBoxIcon.Warning : MessageBoxIcon.Error)
                    : MessageBoxIcon.Information;

                MessageBox.Show(
                    report.ToString().Trim(),
                    "نتيجة استيراد ملفات JSON",
                    MessageBoxButtons.OK,
                    icon,
                    MessageBoxDefaultButton.Button1,
                    MessageBoxOptions.RtlReading | MessageBoxOptions.RightAlign);
            }
        }
    }
}
