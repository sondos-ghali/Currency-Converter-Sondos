using System;
using System.Collections.Generic;
using System.Windows.Forms;
using CurrencyConverterApp.Interfaces;

namespace CurrencyConverterApp.Forms
{
    public partial class FavoritesForm : BaseChildForm
    {
        private readonly IFavoritesService _favoritesService;

        public event Action<string, string> PairSelected;

        public FavoritesForm(IFavoritesService favoritesService)
        {
            if (favoritesService == null)
            {
                throw new ArgumentNullException("favoritesService");
            }

            _favoritesService = favoritesService;
            InitializeComponent();
            ConfigureColumns();
        }

        private void ConfigureColumns()
        {
            dgvFavorites.Columns.Clear();

            DataGridViewTextBoxColumn colFrom = new DataGridViewTextBoxColumn();
            colFrom.Name = "FromCurrency";
            colFrom.HeaderText = "من عملة";
            colFrom.FillWeight = 50;

            DataGridViewTextBoxColumn colTo = new DataGridViewTextBoxColumn();
            colTo.Name = "ToCurrency";
            colTo.HeaderText = "إلى عملة";
            colTo.FillWeight = 50;

            dgvFavorites.Columns.Add(colFrom);
            dgvFavorites.Columns.Add(colTo);
        }

        public override void RefreshView()
        {
            dgvFavorites.Rows.Clear();
            List<Tuple<string, string>> favorites = _favoritesService.GetAll();
            foreach (Tuple<string, string> pair in favorites)
            {
                dgvFavorites.Rows.Add(pair.Item1, pair.Item2);
            }
        }

        private void BtnUsePair_Click(object sender, EventArgs e)
        {
            UseSelectedPair();
        }

        private void DgvFavorites_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            UseRowPair(e.RowIndex);
        }

        private void BtnRemoveSelected_Click(object sender, EventArgs e)
        {
            if (dgvFavorites.SelectedRows.Count == 0)
            {
                MessageBox.Show(
                    "يرجى تحديد زوج عملات لحذفه من المفضلة.",
                    "تنبيه",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning,
                    MessageBoxDefaultButton.Button1,
                    MessageBoxOptions.RtlReading | MessageBoxOptions.RightAlign);
                return;
            }

            DataGridViewRow row = dgvFavorites.SelectedRows[0];
            string fromCode = Convert.ToString(row.Cells[0].Value);
            string toCode = Convert.ToString(row.Cells[1].Value);

            _favoritesService.RemoveFavorite(fromCode, toCode);
            RefreshView();
        }

        private void UseSelectedPair()
        {
            if (dgvFavorites.SelectedRows.Count == 0)
            {
                MessageBox.Show(
                    "يرجى تحديد زوج عملات أولاً.",
                    "تنبيه",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning,
                    MessageBoxDefaultButton.Button1,
                    MessageBoxOptions.RtlReading | MessageBoxOptions.RightAlign);
                return;
            }

            UseRowPair(dgvFavorites.SelectedRows[0].Index);
        }

        private void UseRowPair(int rowIndex)
        {
            if (rowIndex < 0 || rowIndex >= dgvFavorites.Rows.Count)
            {
                return;
            }

            DataGridViewRow row = dgvFavorites.Rows[rowIndex];
            string fromCode = Convert.ToString(row.Cells[0].Value);
            string toCode = Convert.ToString(row.Cells[1].Value);

            Action<string, string> handler = PairSelected;
            if (handler != null)
            {
                handler(fromCode, toCode);
            }
        }
    }
}
