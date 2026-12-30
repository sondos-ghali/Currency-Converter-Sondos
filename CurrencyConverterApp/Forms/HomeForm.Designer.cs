using System.Drawing;
using System.Windows.Forms;

namespace CurrencyConverterApp.Forms
{
    partial class HomeForm
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblAppTitle;
        private Label lblWelcome;
        private Label lblDescription;
        private Label lblInstruction;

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
            this.lblAppTitle = new Label();
            this.lblWelcome = new Label();
            this.lblDescription = new Label();
            this.lblInstruction = new Label();
            this.SuspendLayout();

            // lblAppTitle
            this.lblAppTitle.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.lblAppTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            this.lblAppTitle.ForeColor = Color.FromArgb(31, 59, 87);
            this.lblAppTitle.Location = new Point(120, 42);
            this.lblAppTitle.Name = "lblAppTitle";
            this.lblAppTitle.Size = new Size(560, 44);
            this.lblAppTitle.Text = "نظام تحويل العملات";
            this.lblAppTitle.TextAlign = ContentAlignment.MiddleRight;

            // lblWelcome
            this.lblWelcome.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.lblWelcome.Font = new Font("Segoe UI", 14F, FontStyle.Regular);
            this.lblWelcome.ForeColor = Color.FromArgb(45, 55, 72);
            this.lblWelcome.Location = new Point(120, 108);
            this.lblWelcome.Name = "lblWelcome";
            this.lblWelcome.Size = new Size(560, 34);
            this.lblWelcome.Text = "مرحباً بك في نظام تحويل العملات";
            this.lblWelcome.TextAlign = ContentAlignment.MiddleRight;

            // lblDescription
            this.lblDescription.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.lblDescription.Font = new Font("Segoe UI", 11.5F, FontStyle.Regular);
            this.lblDescription.ForeColor = Color.FromArgb(95, 108, 123);
            this.lblDescription.Location = new Point(120, 150);
            this.lblDescription.Name = "lblDescription";
            this.lblDescription.Size = new Size(560, 30);
            this.lblDescription.Text = "إدارة أسعار الصرف وتحويل العملات وتحليلها تاريخياً";
            this.lblDescription.TextAlign = ContentAlignment.MiddleRight;

            // lblInstruction
            this.lblInstruction.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.lblInstruction.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
            this.lblInstruction.ForeColor = Color.FromArgb(74, 85, 104);
            this.lblInstruction.Location = new Point(120, 200);
            this.lblInstruction.Name = "lblInstruction";
            this.lblInstruction.Size = new Size(560, 30);
            this.lblInstruction.Text = "اختر إحدى الوظائف من القائمة الجانبية";
            this.lblInstruction.TextAlign = ContentAlignment.MiddleRight;

            // HomeForm
            this.ClientSize = new Size(710, 480);
            this.Controls.Add(this.lblAppTitle);
            this.Controls.Add(this.lblWelcome);
            this.Controls.Add(this.lblDescription);
            this.Controls.Add(this.lblInstruction);
            this.Name = "HomeForm";
            this.ResumeLayout(false);
        }
    }
}
