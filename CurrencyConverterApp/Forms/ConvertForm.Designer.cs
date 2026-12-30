using System.Drawing;
using System.Windows.Forms;

namespace CurrencyConverterApp.Forms
{
    partial class ConvertForm
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblTitle;
        private Label lblLatestDate;
        private Label lblFromCurrency;
        private ComboBox cmbFromCurrency;
        private Label lblAmount;
        private TextBox txtAmount;
        private Button btnSwap;
        private Label lblToCurrency;
        private ComboBox cmbToCurrency;
        private Label lblResult;
        private TextBox txtResult;
        private Button btnAddFavorite;
        private Button btnConvert;
        private Label lblUnitRate;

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
            this.lblTitle = new Label();
            this.lblLatestDate = new Label();
            this.lblFromCurrency = new Label();
            this.cmbFromCurrency = new ComboBox();
            this.lblAmount = new Label();
            this.txtAmount = new TextBox();
            this.btnSwap = new Button();
            this.lblToCurrency = new Label();
            this.cmbToCurrency = new ComboBox();
            this.lblResult = new Label();
            this.txtResult = new TextBox();
            this.btnAddFavorite = new Button();
            this.btnConvert = new Button();
            this.lblUnitRate = new Label();
            this.SuspendLayout();

            // lblTitle
            this.lblTitle.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            this.lblTitle.ForeColor = Color.FromArgb(31, 59, 87);
            this.lblTitle.Location = new Point(380, 18);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new Size(290, 36);
            this.lblTitle.Text = "تحويل العملات";
            this.lblTitle.TextAlign = ContentAlignment.MiddleRight;

            // lblLatestDate
            this.lblLatestDate.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.lblLatestDate.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            this.lblLatestDate.ForeColor = Color.FromArgb(95, 108, 123);
            this.lblLatestDate.Location = new Point(330, 56);
            this.lblLatestDate.Name = "lblLatestDate";
            this.lblLatestDate.Size = new Size(340, 24);
            this.lblLatestDate.Text = "أحدث تاريخ للأسعار: -";
            this.lblLatestDate.TextAlign = ContentAlignment.MiddleRight;

            // lblFromCurrency
            this.lblFromCurrency.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.lblFromCurrency.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular);
            this.lblFromCurrency.ForeColor = Color.FromArgb(55, 65, 81);
            this.lblFromCurrency.Location = new Point(530, 100);
            this.lblFromCurrency.Name = "lblFromCurrency";
            this.lblFromCurrency.Size = new Size(140, 30);
            this.lblFromCurrency.Text = "من عملة";
            this.lblFromCurrency.TextAlign = ContentAlignment.MiddleRight;

            // cmbFromCurrency
            this.cmbFromCurrency.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.cmbFromCurrency.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbFromCurrency.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
            this.cmbFromCurrency.Location = new Point(90, 98);
            this.cmbFromCurrency.Name = "cmbFromCurrency";
            this.cmbFromCurrency.RightToLeft = RightToLeft.No;
            this.cmbFromCurrency.Size = new Size(425, 33);
            this.cmbFromCurrency.TabIndex = 0;
            this.cmbFromCurrency.SelectedIndexChanged += new System.EventHandler(this.InputChanged);

            // lblAmount
            this.lblAmount.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.lblAmount.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular);
            this.lblAmount.ForeColor = Color.FromArgb(55, 65, 81);
            this.lblAmount.Location = new Point(530, 148);
            this.lblAmount.Name = "lblAmount";
            this.lblAmount.Size = new Size(140, 30);
            this.lblAmount.Text = "المبلغ";
            this.lblAmount.TextAlign = ContentAlignment.MiddleRight;

            // txtAmount
            this.txtAmount.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.txtAmount.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
            this.txtAmount.Location = new Point(90, 146);
            this.txtAmount.Name = "txtAmount";
            this.txtAmount.RightToLeft = RightToLeft.No;
            this.txtAmount.Size = new Size(425, 30);
            this.txtAmount.TabIndex = 1;
            this.txtAmount.Text = "100";
            this.txtAmount.TextAlign = HorizontalAlignment.Right;
            this.txtAmount.TextChanged += new System.EventHandler(this.InputChanged);

            // btnSwap
            this.btnSwap.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.btnSwap.Location = new Point(90, 192);
            this.btnSwap.Name = "btnSwap";
            this.btnSwap.Size = new Size(425, 36);
            this.btnSwap.TabIndex = 2;
            this.btnSwap.Text = "تبديل العملات";
            this.btnSwap.Click += new System.EventHandler(this.BtnSwap_Click);
            this.StylePrimaryButton(this.btnSwap);

            // lblToCurrency
            this.lblToCurrency.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.lblToCurrency.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular);
            this.lblToCurrency.ForeColor = Color.FromArgb(55, 65, 81);
            this.lblToCurrency.Location = new Point(530, 246);
            this.lblToCurrency.Name = "lblToCurrency";
            this.lblToCurrency.Size = new Size(140, 30);
            this.lblToCurrency.Text = "إلى عملة";
            this.lblToCurrency.TextAlign = ContentAlignment.MiddleRight;

            // cmbToCurrency
            this.cmbToCurrency.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.cmbToCurrency.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbToCurrency.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
            this.cmbToCurrency.Location = new Point(90, 244);
            this.cmbToCurrency.Name = "cmbToCurrency";
            this.cmbToCurrency.RightToLeft = RightToLeft.No;
            this.cmbToCurrency.Size = new Size(425, 33);
            this.cmbToCurrency.TabIndex = 3;
            this.cmbToCurrency.SelectedIndexChanged += new System.EventHandler(this.InputChanged);

            // lblResult
            this.lblResult.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.lblResult.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular);
            this.lblResult.ForeColor = Color.FromArgb(55, 65, 81);
            this.lblResult.Location = new Point(530, 294);
            this.lblResult.Name = "lblResult";
            this.lblResult.Size = new Size(140, 30);
            this.lblResult.Text = "المبلغ بعد التحويل";
            this.lblResult.TextAlign = ContentAlignment.MiddleRight;

            // txtResult
            this.txtResult.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.txtResult.BackColor = Color.FromArgb(240, 244, 248);
            this.txtResult.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.txtResult.ForeColor = Color.FromArgb(31, 59, 87);
            this.txtResult.Location = new Point(90, 292);
            this.txtResult.Name = "txtResult";
            this.txtResult.ReadOnly = true;
            this.txtResult.RightToLeft = RightToLeft.No;
            this.txtResult.Size = new Size(425, 30);
            this.txtResult.TabIndex = 4;
            this.txtResult.TextAlign = HorizontalAlignment.Right;

            // btnConvert
            this.btnConvert.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            this.btnConvert.Location = new Point(90, 344);
            this.btnConvert.Name = "btnConvert";
            this.btnConvert.Size = new Size(195, 38);
            this.btnConvert.TabIndex = 5;
            this.btnConvert.Text = "تحويل";
            this.btnConvert.Click += new System.EventHandler(this.BtnConvert_Click);
            this.StylePrimaryButton(this.btnConvert);

            // btnAddFavorite
            this.btnAddFavorite.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.btnAddFavorite.Location = new Point(305, 344);
            this.btnAddFavorite.Name = "btnAddFavorite";
            this.btnAddFavorite.Size = new Size(210, 38);
            this.btnAddFavorite.TabIndex = 6;
            this.btnAddFavorite.Text = "إضافة للمفضلة";
            this.btnAddFavorite.Click += new System.EventHandler(this.BtnAddFavorite_Click);
            this.StylePrimaryButton(this.btnAddFavorite);

            // lblUnitRate
            this.lblUnitRate.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.lblUnitRate.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.lblUnitRate.ForeColor = Color.FromArgb(43, 110, 163);
            this.lblUnitRate.Location = new Point(90, 400);
            this.lblUnitRate.Name = "lblUnitRate";
            this.lblUnitRate.RightToLeft = RightToLeft.No;
            this.lblUnitRate.Size = new Size(425, 30);
            this.lblUnitRate.Text = string.Empty;
            this.lblUnitRate.TextAlign = ContentAlignment.MiddleCenter;

            // ConvertForm
            this.ClientSize = new Size(710, 480);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblLatestDate);
            this.Controls.Add(this.lblFromCurrency);
            this.Controls.Add(this.cmbFromCurrency);
            this.Controls.Add(this.lblAmount);
            this.Controls.Add(this.txtAmount);
            this.Controls.Add(this.btnSwap);
            this.Controls.Add(this.lblToCurrency);
            this.Controls.Add(this.cmbToCurrency);
            this.Controls.Add(this.lblResult);
            this.Controls.Add(this.txtResult);
            this.Controls.Add(this.btnConvert);
            this.Controls.Add(this.btnAddFavorite);
            this.Controls.Add(this.lblUnitRate);
            this.Name = "ConvertForm";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
