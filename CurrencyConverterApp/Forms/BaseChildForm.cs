using System.Drawing;
using System.Windows.Forms;

namespace CurrencyConverterApp.Forms
{
    public class BaseChildForm : Form
    {
        protected static readonly Color PageBackgroundColor = Color.FromArgb(245, 247, 250);
        protected static readonly Color NavyColor = Color.FromArgb(31, 59, 87);
        protected static readonly Color PrimaryButtonColor = Color.FromArgb(43, 110, 163);
        protected static readonly Color PrimaryButtonHoverColor = Color.FromArgb(34, 90, 136);
        protected static readonly Color TextPrimaryColor = Color.FromArgb(35, 47, 62);
        protected static readonly Color TextSecondaryColor = Color.FromArgb(95, 108, 123);

        public BaseChildForm()
        {
            RightToLeft = RightToLeft.Yes;
            BackColor = PageBackgroundColor;
            Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            FormBorderStyle = FormBorderStyle.None;
        }

        public virtual void RefreshView()
        {
        }

        protected void StylePrimaryButton(Button button)
        {
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.FlatAppearance.MouseOverBackColor = PrimaryButtonHoverColor;
            button.BackColor = PrimaryButtonColor;
            button.ForeColor = Color.White;
            button.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            button.Cursor = Cursors.Hand;
        }

        protected void StyleDataGridView(DataGridView grid)
        {
            grid.RightToLeft = RightToLeft.Yes;
            grid.AutoGenerateColumns = false;
            grid.ReadOnly = true;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.AllowUserToResizeRows = false;
            grid.MultiSelect = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.RowHeadersVisible = false;
            grid.BorderStyle = BorderStyle.FixedSingle;
            grid.BackgroundColor = Color.White;
            grid.GridColor = Color.FromArgb(224, 230, 237);
            grid.EnableHeadersVisualStyles = false;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.RowTemplate.Height = 34;

            grid.ColumnHeadersHeight = 38;
            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            grid.ColumnHeadersDefaultCellStyle.BackColor = NavyColor;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            grid.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            grid.DefaultCellStyle.BackColor = Color.White;
            grid.DefaultCellStyle.ForeColor = TextPrimaryColor;
            grid.DefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            grid.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(219, 234, 248);
            grid.DefaultCellStyle.SelectionForeColor = TextPrimaryColor;

            grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 248, 252);
        }
    }
}
