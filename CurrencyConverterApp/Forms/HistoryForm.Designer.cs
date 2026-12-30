using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace CurrencyConverterApp.Forms
{
    partial class HistoryForm
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblTitle;
        private Label lblFromDate;
        private DateTimePicker dtpFrom;
        private Label lblToDate;
        private DateTimePicker dtpTo;
        private Label lblCurrency;
        private ComboBox cmbCurrency;
        private Button btnShowChart;
        private Chart chartHistory;
        private Label lblStats;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            ChartArea chartArea = new ChartArea("MainArea");
            Series series = new Series("RatesSeries");

            this.lblTitle = new Label();
            this.lblFromDate = new Label();
            this.dtpFrom = new DateTimePicker();
            this.lblToDate = new Label();
            this.dtpTo = new DateTimePicker();
            this.lblCurrency = new Label();
            this.cmbCurrency = new ComboBox();
            this.btnShowChart = new Button();
            this.chartHistory = new Chart();
            this.lblStats = new Label();
            ((System.ComponentModel.ISupportInitialize)(this.chartHistory)).BeginInit();
            this.SuspendLayout();

            // lblTitle
            this.lblTitle.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            this.lblTitle.ForeColor = Color.FromArgb(31, 59, 87);
            this.lblTitle.Location = new Point(280, 14);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new Size(400, 34);
            this.lblTitle.Text = "التحليل التاريخي مقابل الدولار";
            this.lblTitle.TextAlign = ContentAlignment.MiddleRight;

            // lblFromDate
            this.lblFromDate.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.lblFromDate.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            this.lblFromDate.ForeColor = Color.FromArgb(55, 65, 81);
            this.lblFromDate.Location = new Point(590, 60);
            this.lblFromDate.Name = "lblFromDate";
            this.lblFromDate.Size = new Size(90, 28);
            this.lblFromDate.Text = "من تاريخ";
            this.lblFromDate.TextAlign = ContentAlignment.MiddleRight;

            // dtpFrom
            this.dtpFrom.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.dtpFrom.CustomFormat = "dd-MM-yyyy";
            this.dtpFrom.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            this.dtpFrom.Format = DateTimePickerFormat.Custom;
            this.dtpFrom.Location = new Point(415, 60);
            this.dtpFrom.Name = "dtpFrom";
            this.dtpFrom.RightToLeft = RightToLeft.No;
            this.dtpFrom.Size = new Size(165, 29);
            this.dtpFrom.TabIndex = 0;

            // lblToDate
            this.lblToDate.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.lblToDate.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            this.lblToDate.ForeColor = Color.FromArgb(55, 65, 81);
            this.lblToDate.Location = new Point(590, 100);
            this.lblToDate.Name = "lblToDate";
            this.lblToDate.Size = new Size(90, 28);
            this.lblToDate.Text = "إلى تاريخ";
            this.lblToDate.TextAlign = ContentAlignment.MiddleRight;

            // dtpTo
            this.dtpTo.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.dtpTo.CustomFormat = "dd-MM-yyyy";
            this.dtpTo.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            this.dtpTo.Format = DateTimePickerFormat.Custom;
            this.dtpTo.Location = new Point(415, 100);
            this.dtpTo.Name = "dtpTo";
            this.dtpTo.RightToLeft = RightToLeft.No;
            this.dtpTo.Size = new Size(165, 29);
            this.dtpTo.TabIndex = 1;

            // lblCurrency
            this.lblCurrency.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            this.lblCurrency.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            this.lblCurrency.ForeColor = Color.FromArgb(55, 65, 81);
            this.lblCurrency.Location = new Point(235, 60);
            this.lblCurrency.Name = "lblCurrency";
            this.lblCurrency.Size = new Size(70, 28);
            this.lblCurrency.Text = "العملة";
            this.lblCurrency.TextAlign = ContentAlignment.MiddleRight;

            // cmbCurrency
            this.cmbCurrency.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            this.cmbCurrency.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbCurrency.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            this.cmbCurrency.Location = new Point(30, 59);
            this.cmbCurrency.Name = "cmbCurrency";
            this.cmbCurrency.RightToLeft = RightToLeft.No;
            this.cmbCurrency.Size = new Size(195, 31);
            this.cmbCurrency.TabIndex = 2;

            // btnShowChart
            this.btnShowChart.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            this.btnShowChart.Location = new Point(30, 98);
            this.btnShowChart.Name = "btnShowChart";
            this.btnShowChart.Size = new Size(195, 34);
            this.btnShowChart.TabIndex = 3;
            this.btnShowChart.Text = "عرض الرسم";
            this.btnShowChart.Click += new System.EventHandler(this.BtnShowChart_Click);
            this.StylePrimaryButton(this.btnShowChart);

            // chartHistory
            chartArea.BackColor = Color.White;
            chartArea.AxisX.MajorGrid.LineColor = Color.FromArgb(232, 237, 242);
            chartArea.AxisY.MajorGrid.LineColor = Color.FromArgb(232, 237, 242);
            chartArea.AxisX.LineColor = Color.FromArgb(160, 174, 192);
            chartArea.AxisY.LineColor = Color.FromArgb(160, 174, 192);
            chartArea.AxisX.LabelStyle.Font = new Font("Segoe UI", 9F);
            chartArea.AxisY.LabelStyle.Font = new Font("Segoe UI", 9F);
            chartArea.AxisX.Title = "التاريخ";
            chartArea.AxisX.TitleFont = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            chartArea.AxisY.Title = "السعر لكل دولار";
            chartArea.AxisY.TitleFont = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            chartArea.AxisY.IsStartedFromZero = false;

            series.ChartArea = "MainArea";
            series.ChartType = SeriesChartType.Line;
            series.BorderWidth = 3;
            series.Color = Color.FromArgb(43, 110, 163);
            series.MarkerStyle = MarkerStyle.Circle;
            series.MarkerSize = 8;
            series.MarkerColor = Color.FromArgb(31, 59, 87);
            series.IsValueShownAsLabel = false;
            series.ToolTip = "#VALX : #VALY{0.0000}";

            this.chartHistory.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            this.chartHistory.BackColor = Color.White;
            this.chartHistory.BorderlineColor = Color.FromArgb(220, 225, 232);
            this.chartHistory.BorderlineDashStyle = ChartDashStyle.Solid;
            this.chartHistory.BorderlineWidth = 1;
            this.chartHistory.ChartAreas.Add(chartArea);
            this.chartHistory.Series.Add(series);
            this.chartHistory.Location = new Point(30, 146);
            this.chartHistory.Name = "chartHistory";
            this.chartHistory.RightToLeft = RightToLeft.No;
            this.chartHistory.Size = new Size(650, 282);
            this.chartHistory.TabIndex = 4;

            // lblStats
            this.lblStats.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            this.lblStats.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.lblStats.ForeColor = Color.FromArgb(31, 59, 87);
            this.lblStats.Location = new Point(30, 438);
            this.lblStats.Name = "lblStats";
            this.lblStats.Size = new Size(650, 28);
            this.lblStats.Text = "عدد الأيام: 0  |  أدنى سعر: -  |  أعلى سعر: -  |  المتوسط الحسابي: -";
            this.lblStats.TextAlign = ContentAlignment.MiddleCenter;

            // HistoryForm
            this.ClientSize = new Size(710, 480);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblFromDate);
            this.Controls.Add(this.dtpFrom);
            this.Controls.Add(this.lblToDate);
            this.Controls.Add(this.dtpTo);
            this.Controls.Add(this.lblCurrency);
            this.Controls.Add(this.cmbCurrency);
            this.Controls.Add(this.btnShowChart);
            this.Controls.Add(this.chartHistory);
            this.Controls.Add(this.lblStats);
            this.Name = "HistoryForm";
            ((System.ComponentModel.ISupportInitialize)(this.chartHistory)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
