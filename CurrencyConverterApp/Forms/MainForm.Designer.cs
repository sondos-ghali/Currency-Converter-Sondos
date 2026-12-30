using System.Drawing;
using System.Windows.Forms;

namespace CurrencyConverterApp.Forms
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;
        private Panel sidebarPanel;
        private Panel contentPanel;
        private Button btnToggleMenu;
        private Button btnHome;
        private Button btnRates;
        private Button btnConvert;
        private Button btnFavorites;
        private Button btnHistory;
        private Button btnLogout;
        private ToolTip sidebarToolTip;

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
            this.components = new System.ComponentModel.Container();
            this.sidebarPanel = new Panel();
            this.contentPanel = new Panel();
            this.btnToggleMenu = new Button();
            this.btnHome = new Button();
            this.btnRates = new Button();
            this.btnConvert = new Button();
            this.btnFavorites = new Button();
            this.btnHistory = new Button();
            this.btnLogout = new Button();
            this.sidebarToolTip = new ToolTip(this.components);
            this.sidebarPanel.SuspendLayout();
            this.SuspendLayout();

            // sidebarPanel
            this.sidebarPanel.BackColor = Color.FromArgb(31, 59, 87);
            this.sidebarPanel.Dock = DockStyle.Right;
            this.sidebarPanel.Name = "sidebarPanel";
            this.sidebarPanel.Size = new Size(200, 520);
            this.sidebarPanel.TabIndex = 0;

            // Configure sidebar buttons (top to bottom)
            ConfigureSidebarButton(this.btnToggleMenu, "القائمة", 12, this.BtnToggleMenu_Click);
            ConfigureSidebarButton(this.btnHome, "الرئيسية", 68, this.BtnHome_Click);
            ConfigureSidebarButton(this.btnRates, "أسعار العملات", 124, this.BtnRates_Click);
            ConfigureSidebarButton(this.btnConvert, "تحويل العملات", 180, this.BtnConvert_Click);
            ConfigureSidebarButton(this.btnFavorites, "المفضلة", 236, this.BtnFavorites_Click);
            ConfigureSidebarButton(this.btnHistory, "التحليل التاريخي", 292, this.BtnHistory_Click);
            ConfigureSidebarButton(this.btnLogout, "تسجيل الخروج", 356, this.BtnLogout_Click);

            this.sidebarToolTip.SetToolTip(this.btnToggleMenu, "طي أو توسيع القائمة الجانبية");
            this.sidebarToolTip.SetToolTip(this.btnHome, "الرئيسية");
            this.sidebarToolTip.SetToolTip(this.btnRates, "أسعار العملات");
            this.sidebarToolTip.SetToolTip(this.btnConvert, "تحويل العملات");
            this.sidebarToolTip.SetToolTip(this.btnFavorites, "المفضلة");
            this.sidebarToolTip.SetToolTip(this.btnHistory, "التحليل التاريخي");
            this.sidebarToolTip.SetToolTip(this.btnLogout, "تسجيل الخروج");

            this.sidebarPanel.Controls.Add(this.btnToggleMenu);
            this.sidebarPanel.Controls.Add(this.btnHome);
            this.sidebarPanel.Controls.Add(this.btnRates);
            this.sidebarPanel.Controls.Add(this.btnConvert);
            this.sidebarPanel.Controls.Add(this.btnFavorites);
            this.sidebarPanel.Controls.Add(this.btnHistory);
            this.sidebarPanel.Controls.Add(this.btnLogout);

            // contentPanel
            this.contentPanel.BackColor = Color.FromArgb(245, 247, 250);
            this.contentPanel.Dock = DockStyle.Fill;
            this.contentPanel.Name = "contentPanel";
            this.contentPanel.TabIndex = 1;

            // MainForm
            this.BackColor = Color.FromArgb(245, 247, 250);
            this.ClientSize = new Size(920, 520);
            this.Controls.Add(this.contentPanel);
            this.Controls.Add(this.sidebarPanel);
            this.MinimumSize = new Size(860, 520);
            this.Name = "MainForm";
            this.RightToLeft = RightToLeft.Yes;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Currency Converter Application";

            this.sidebarPanel.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        private void ConfigureSidebarButton(Button button, string text, int top, System.EventHandler clickHandler)
        {
            button.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            button.BackColor = Color.FromArgb(31, 59, 87);
            button.Cursor = Cursors.Hand;
            button.FlatAppearance.BorderSize = 0;
            button.FlatAppearance.MouseOverBackColor = Color.FromArgb(41, 86, 124);
            button.FlatStyle = FlatStyle.Flat;
            button.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
            button.ForeColor = Color.White;
            button.Location = new Point(0, top);
            button.Padding = new Padding(0, 0, 18, 0);
            button.Size = new Size(200, 48);
            button.Text = text;
            button.TextAlign = ContentAlignment.MiddleRight;
            button.UseVisualStyleBackColor = false;
            button.Click += clickHandler;
        }
    }
}
