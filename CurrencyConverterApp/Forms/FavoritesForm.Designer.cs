using System.Drawing;
using System.Windows.Forms;

namespace CurrencyConverterApp.Forms
{
    partial class FavoritesForm
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblTitle;
        private Button btnUsePair;
        private Button btnRemoveSelected;
        private DataGridView dgvFavorites;
        private Label lblHint;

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
            this.btnUsePair = new Button();
            this.btnRemoveSelected = new Button();
            this.dgvFavorites = new DataGridView();
            this.lblHint = new Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvFavorites)).BeginInit();
            this.SuspendLayout();

            // lblTitle
            this.lblTitle.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            this.lblTitle.ForeColor = Color.FromArgb(31, 59, 87);
            this.lblTitle.Location = new Point(380, 18);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new Size(300, 36);
            this.lblTitle.Text = "التحويلات المفضلة";
            this.lblTitle.TextAlign = ContentAlignment.MiddleRight;

            // btnUsePair
            this.btnUsePair.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.btnUsePair.Location = new Point(440, 66);
            this.btnUsePair.Name = "btnUsePair";
            this.btnUsePair.Size = new Size(240, 36);
            this.btnUsePair.TabIndex = 0;
            this.btnUsePair.Text = "استخدام الزوج";
            this.btnUsePair.Click += new System.EventHandler(this.BtnUsePair_Click);
            this.StylePrimaryButton(this.btnUsePair);

            // btnRemoveSelected
            this.btnRemoveSelected.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.btnRemoveSelected.Location = new Point(185, 66);
            this.btnRemoveSelected.Name = "btnRemoveSelected";
            this.btnRemoveSelected.Size = new Size(240, 36);
            this.btnRemoveSelected.TabIndex = 1;
            this.btnRemoveSelected.Text = "حذف المحدد";
            this.btnRemoveSelected.Click += new System.EventHandler(this.BtnRemoveSelected_Click);
            this.StylePrimaryButton(this.btnRemoveSelected);

            // dgvFavorites
            this.dgvFavorites.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            this.dgvFavorites.Location = new Point(30, 118);
            this.dgvFavorites.Name = "dgvFavorites";
            this.dgvFavorites.Size = new Size(650, 305);
            this.dgvFavorites.TabIndex = 2;
            this.dgvFavorites.CellDoubleClick += new DataGridViewCellEventHandler(this.DgvFavorites_CellDoubleClick);
            this.StyleDataGridView(this.dgvFavorites);

            // lblHint
            this.lblHint.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            this.lblHint.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            this.lblHint.ForeColor = Color.FromArgb(95, 108, 123);
            this.lblHint.Location = new Point(30, 434);
            this.lblHint.Name = "lblHint";
            this.lblHint.Size = new Size(650, 26);
            this.lblHint.Text = "انقر نقراً مزدوجاً على الصف لاستخدام الزوج";
            this.lblHint.TextAlign = ContentAlignment.MiddleCenter;

            // FavoritesForm
            this.ClientSize = new Size(710, 480);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.btnUsePair);
            this.Controls.Add(this.btnRemoveSelected);
            this.Controls.Add(this.dgvFavorites);
            this.Controls.Add(this.lblHint);
            this.Name = "FavoritesForm";
            ((System.ComponentModel.ISupportInitialize)(this.dgvFavorites)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
