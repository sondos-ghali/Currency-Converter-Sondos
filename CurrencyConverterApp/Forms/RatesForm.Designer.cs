using System.Drawing;
using System.Windows.Forms;

namespace CurrencyConverterApp.Forms
{
    partial class RatesForm
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblTitle;
        private Label lblDate;
        private ComboBox cmbDates;
        private Button btnImportJson;
        private DataGridView dgvRates;
        private Label lblSummary;
        private Label lblEmptyMessage;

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
            this.lblDate = new Label();
            this.cmbDates = new ComboBox();
            this.btnImportJson = new Button();
            this.dgvRates = new DataGridView();
            this.lblSummary = new Label();
            this.lblEmptyMessage = new Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRates)).BeginInit();
            this.SuspendLayout();

            // lblTitle
            this.lblTitle.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            this.lblTitle.ForeColor = Color.FromArgb(31, 59, 87);
            this.lblTitle.Location = new Point(360, 18);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new Size(320, 36);
            this.lblTitle.Text = "أسعار العملات اليومية";
            this.lblTitle.TextAlign = ContentAlignment.MiddleRight;

            // lblDate
            this.lblDate.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.lblDate.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular);
            this.lblDate.ForeColor = Color.FromArgb(55, 65, 81);
            this.lblDate.Location = new Point(610, 68);
            this.lblDate.Name = "lblDate";
            this.lblDate.Size = new Size(70, 30);
            this.lblDate.Text = "التاريخ";
            this.lblDate.TextAlign = ContentAlignment.MiddleRight;

            // cmbDates
            this.cmbDates.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.cmbDates.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbDates.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular);
            this.cmbDates.FormatString = "dd-MM-yyyy";
            this.cmbDates.FormattingEnabled = true;
            this.cmbDates.Location = new Point(400, 68);
            this.cmbDates.Name = "cmbDates";
            this.cmbDates.RightToLeft = RightToLeft.No;
            this.cmbDates.Size = new Size(200, 31);
            this.cmbDates.TabIndex = 0;
            this.cmbDates.SelectedIndexChanged += new System.EventHandler(this.CmbDates_SelectedIndexChanged);

            // btnImportJson
            this.btnImportJson.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            this.btnImportJson.Location = new Point(30, 65);
            this.btnImportJson.Name = "btnImportJson";
            this.btnImportJson.Size = new Size(190, 36);
            this.btnImportJson.TabIndex = 1;
            this.btnImportJson.Text = "استيراد JSON";
            this.btnImportJson.Click += new System.EventHandler(this.BtnImportJson_Click);
            this.StylePrimaryButton(this.btnImportJson);

            // dgvRates
            this.dgvRates.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            this.dgvRates.Location = new Point(30, 116);
            this.dgvRates.Name = "dgvRates";
            this.dgvRates.Size = new Size(650, 310);
            this.dgvRates.TabIndex = 2;
            this.StyleDataGridView(this.dgvRates);

            // lblEmptyMessage
            this.lblEmptyMessage.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.lblEmptyMessage.BackColor = Color.White;
            this.lblEmptyMessage.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
            this.lblEmptyMessage.ForeColor = Color.FromArgb(140, 50, 50);
            this.lblEmptyMessage.Location = new Point(60, 230);
            this.lblEmptyMessage.Name = "lblEmptyMessage";
            this.lblEmptyMessage.Size = new Size(590, 40);
            this.lblEmptyMessage.Text = "لا توجد أسعار صرف متاحة حالياً. يرجى استيراد ملفات JSON.";
            this.lblEmptyMessage.TextAlign = ContentAlignment.MiddleCenter;
            this.lblEmptyMessage.Visible = false;

            // lblSummary
            this.lblSummary.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            this.lblSummary.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            this.lblSummary.ForeColor = Color.FromArgb(74, 85, 104);
            this.lblSummary.Location = new Point(280, 438);
            this.lblSummary.Name = "lblSummary";
            this.lblSummary.Size = new Size(400, 26);
            this.lblSummary.Text = "عدد العملات: 0";
            this.lblSummary.TextAlign = ContentAlignment.MiddleRight;

            // RatesForm
            this.ClientSize = new Size(710, 480);
            this.Controls.Add(this.lblEmptyMessage);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblDate);
            this.Controls.Add(this.cmbDates);
            this.Controls.Add(this.btnImportJson);
            this.Controls.Add(this.dgvRates);
            this.Controls.Add(this.lblSummary);
            this.Name = "RatesForm";
            ((System.ComponentModel.ISupportInitialize)(this.dgvRates)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
