using System;
using System.Drawing;
using System.Windows.Forms;
using CurrencyConverterApp.Interfaces;

namespace CurrencyConverterApp.Forms
{
    public partial class MainForm : Form
    {
        private const int ExpandedSidebarWidth = 200;
        private const int CollapsedSidebarWidth = 56;

        private static readonly Color SidebarDefaultColor = Color.FromArgb(31, 59, 87);
        private static readonly Color SidebarActiveColor = Color.FromArgb(47, 114, 164);

        private readonly IFavoritesService _favoritesService;
        private readonly HomeForm _homeForm;
        private readonly RatesForm _ratesForm;
        private readonly ConvertForm _convertForm;
        private readonly FavoritesForm _favoritesForm;
        private readonly HistoryForm _historyForm;

        private BaseChildForm _currentForm;
        private Button _activeButton;
        private bool _isSidebarCollapsed;

        public MainForm(
            IRateRepository rateRepository,
            ICurrencyConverter converter,
            IFavoritesService favoritesService,
            IHistoricalAnalysisService historicalService)
        {
            if (rateRepository == null) throw new ArgumentNullException("rateRepository");
            if (converter == null) throw new ArgumentNullException("converter");
            if (favoritesService == null) throw new ArgumentNullException("favoritesService");
            if (historicalService == null) throw new ArgumentNullException("historicalService");

            _favoritesService = favoritesService;

            InitializeComponent();

            _homeForm = new HomeForm();
            _ratesForm = new RatesForm(rateRepository);
            _convertForm = new ConvertForm(rateRepository, converter, favoritesService);
            _favoritesForm = new FavoritesForm(favoritesService);
            _historyForm = new HistoryForm(rateRepository, historicalService);

            _favoritesForm.PairSelected += FavoritesForm_PairSelected;

            ShowChildForm(_homeForm, btnHome);
        }

        private void ShowChildForm(BaseChildForm childForm, Button navButton)
        {
            if (childForm == null)
            {
                return;
            }

            contentPanel.Controls.Clear();

            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;

            contentPanel.Controls.Add(childForm);
            childForm.Show();

            _currentForm = childForm;
            _currentForm.RefreshView();

            HighlightActiveButton(navButton);
        }

        private void HighlightActiveButton(Button activeButton)
        {
            Button[] navButtons = new Button[]
            {
                btnHome,
                btnRates,
                btnConvert,
                btnFavorites,
                btnHistory
            };

            foreach (Button btn in navButtons)
            {
                btn.BackColor = SidebarDefaultColor;
            }

            _activeButton = activeButton;
            if (_activeButton != null)
            {
                _activeButton.BackColor = SidebarActiveColor;
            }
        }

        private void FavoritesForm_PairSelected(string fromCode, string toCode)
        {
            ShowChildForm(_convertForm, btnConvert);
            _convertForm.SetCurrencyPair(fromCode, toCode);
        }

        private void BtnToggleMenu_Click(object sender, EventArgs e)
        {
            _isSidebarCollapsed = !_isSidebarCollapsed;

            if (_isSidebarCollapsed)
            {
                sidebarPanel.Width = CollapsedSidebarWidth;
                SetSidebarCompactLabels();
            }
            else
            {
                sidebarPanel.Width = ExpandedSidebarWidth;
                SetSidebarFullLabels();
            }
        }

        private void SetSidebarCompactLabels()
        {
            SetCompactButton(btnToggleMenu, "≡");
            SetCompactButton(btnHome, "ر");
            SetCompactButton(btnRates, "أ");
            SetCompactButton(btnConvert, "ت");
            SetCompactButton(btnFavorites, "★");
            SetCompactButton(btnHistory, "ب");
            SetCompactButton(btnLogout, "خ");
        }

        private void SetSidebarFullLabels()
        {
            SetFullButton(btnToggleMenu, "القائمة");
            SetFullButton(btnHome, "الرئيسية");
            SetFullButton(btnRates, "أسعار العملات");
            SetFullButton(btnConvert, "تحويل العملات");
            SetFullButton(btnFavorites, "المفضلة");
            SetFullButton(btnHistory, "التحليل التاريخي");
            SetFullButton(btnLogout, "تسجيل الخروج");
        }

        private static void SetCompactButton(Button button, string symbol)
        {
            button.Text = symbol;
            button.Padding = new Padding(0);
            button.TextAlign = ContentAlignment.MiddleCenter;
        }

        private static void SetFullButton(Button button, string text)
        {
            button.Text = text;
            button.Padding = new Padding(0, 0, 18, 0);
            button.TextAlign = ContentAlignment.MiddleRight;
        }

        private void BtnHome_Click(object sender, EventArgs e)
        {
            ShowChildForm(_homeForm, btnHome);
        }

        private void BtnRates_Click(object sender, EventArgs e)
        {
            ShowChildForm(_ratesForm, btnRates);
        }

        private void BtnConvert_Click(object sender, EventArgs e)
        {
            ShowChildForm(_convertForm, btnConvert);
        }

        private void BtnFavorites_Click(object sender, EventArgs e)
        {
            ShowChildForm(_favoritesForm, btnFavorites);
        }

        private void BtnHistory_Click(object sender, EventArgs e)
        {
            ShowChildForm(_historyForm, btnHistory);
        }

        private void BtnLogout_Click(object sender, EventArgs e)
        {
            _favoritesService.Clear();
            DialogResult = DialogResult.Retry;
            Close();
        }
    }
}
