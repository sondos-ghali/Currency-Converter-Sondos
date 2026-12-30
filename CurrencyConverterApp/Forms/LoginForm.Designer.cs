using System.Drawing;
using System.Windows.Forms;

namespace CurrencyConverterApp.Forms
{
    partial class LoginForm
    {
        private System.ComponentModel.IContainer components = null;
        private Panel cardPanel;
        private Label lblTitle;
        private Label lblUsername;
        private TextBox txtUsername;
        private Label lblPassword;
        private TextBox txtPassword;
        private Button btnLogin;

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
            this.cardPanel = new Panel();
            this.lblTitle = new Label();
            this.lblUsername = new Label();
            this.txtUsername = new TextBox();
            this.lblPassword = new Label();
            this.txtPassword = new TextBox();
            this.btnLogin = new Button();
            this.cardPanel.SuspendLayout();
            this.SuspendLayout();

            // cardPanel
            this.cardPanel.BackColor = Color.White;
            this.cardPanel.BorderStyle = BorderStyle.FixedSingle;
            this.cardPanel.Controls.Add(this.lblTitle);
            this.cardPanel.Controls.Add(this.lblUsername);
            this.cardPanel.Controls.Add(this.txtUsername);
            this.cardPanel.Controls.Add(this.lblPassword);
            this.cardPanel.Controls.Add(this.txtPassword);
            this.cardPanel.Controls.Add(this.btnLogin);
            this.cardPanel.Location = new Point(110, 45);
            this.cardPanel.Name = "cardPanel";
            this.cardPanel.Size = new Size(460, 290);
            this.cardPanel.TabIndex = 0;

            // lblTitle
            this.lblTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            this.lblTitle.ForeColor = Color.FromArgb(31, 59, 87);
            this.lblTitle.Location = new Point(30, 24);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new Size(400, 42);
            this.lblTitle.Text = "نظام تحويل العملات";
            this.lblTitle.TextAlign = ContentAlignment.MiddleCenter;

            // lblUsername
            this.lblUsername.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular);
            this.lblUsername.ForeColor = Color.FromArgb(55, 65, 81);
            this.lblUsername.Location = new Point(320, 92);
            this.lblUsername.Name = "lblUsername";
            this.lblUsername.Size = new Size(110, 28);
            this.lblUsername.Text = "اسم المستخدم";
            this.lblUsername.TextAlign = ContentAlignment.MiddleRight;

            // txtUsername
            this.txtUsername.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
            this.txtUsername.Location = new Point(36, 90);
            this.txtUsername.Name = "txtUsername";
            this.txtUsername.RightToLeft = RightToLeft.No;
            this.txtUsername.Size = new Size(274, 30);
            this.txtUsername.TabIndex = 0;
            this.txtUsername.TextAlign = HorizontalAlignment.Right;

            // lblPassword
            this.lblPassword.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular);
            this.lblPassword.ForeColor = Color.FromArgb(55, 65, 81);
            this.lblPassword.Location = new Point(320, 146);
            this.lblPassword.Name = "lblPassword";
            this.lblPassword.Size = new Size(110, 28);
            this.lblPassword.Text = "كلمة المرور";
            this.lblPassword.TextAlign = ContentAlignment.MiddleRight;

            // txtPassword
            this.txtPassword.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
            this.txtPassword.Location = new Point(36, 144);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.RightToLeft = RightToLeft.No;
            this.txtPassword.Size = new Size(274, 30);
            this.txtPassword.TabIndex = 1;
            this.txtPassword.TextAlign = HorizontalAlignment.Right;
            this.txtPassword.UseSystemPasswordChar = true;

            // btnLogin
            this.btnLogin.BackColor = Color.FromArgb(43, 110, 163);
            this.btnLogin.Cursor = Cursors.Hand;
            this.btnLogin.FlatAppearance.BorderSize = 0;
            this.btnLogin.FlatAppearance.MouseOverBackColor = Color.FromArgb(34, 90, 136);
            this.btnLogin.FlatStyle = FlatStyle.Flat;
            this.btnLogin.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.btnLogin.ForeColor = Color.White;
            this.btnLogin.Location = new Point(36, 206);
            this.btnLogin.Name = "btnLogin";
            this.btnLogin.Size = new Size(390, 42);
            this.btnLogin.TabIndex = 2;
            this.btnLogin.Text = "تسجيل الدخول";
            this.btnLogin.UseVisualStyleBackColor = false;
            this.btnLogin.Click += new System.EventHandler(this.BtnLogin_Click);

            // LoginForm
            this.AcceptButton = this.btnLogin;
            this.BackColor = Color.FromArgb(245, 247, 250);
            this.ClientSize = new Size(680, 385);
            this.Controls.Add(this.cardPanel);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "LoginForm";
            this.RightToLeft = RightToLeft.Yes;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Currency Converter Application";

            this.cardPanel.ResumeLayout(false);
            this.cardPanel.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}
