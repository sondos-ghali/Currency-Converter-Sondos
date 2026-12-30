using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;
using CurrencyConverterApp.Forms;
using CurrencyConverterApp.Interfaces;
using CurrencyConverterApp.Services;

namespace CurrencyConverterApp
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            IAuthService authService = new AuthService();
            IRateRepository rateRepository = new RatesArchiveService();
            ICurrencyConverter converter = new StandardCurrencyConverter();
            IFavoritesService favoritesService = new FavoritesService();
            IHistoricalAnalysisService historicalService = new HistoricalAnalysisService(rateRepository);

            LoadInitialData(rateRepository);

            while (true)
            {
                using (LoginForm loginForm = new LoginForm(authService))
                {
                    DialogResult loginResult = loginForm.ShowDialog();
                    if (loginResult != DialogResult.OK)
                    {
                        break;
                    }
                }

                using (MainForm mainForm = new MainForm(
                    rateRepository,
                    converter,
                    favoritesService,
                    historicalService))
                {
                    DialogResult mainResult = mainForm.ShowDialog();
                    if (mainResult != DialogResult.Retry)
                    {
                        break;
                    }
                }
            }
        }

        private static void LoadInitialData(IRateRepository rateRepository)
        {
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            string dataFolder = Path.Combine(baseDir, "Data");

            if (!Directory.Exists(dataFolder))
            {
                string fallbackFolder = Path.GetFullPath(Path.Combine(baseDir, @"..\..\Data"));
                if (Directory.Exists(fallbackFolder))
                {
                    dataFolder = fallbackFolder;
                }
            }

            List<string> errors;
            if (Directory.Exists(dataFolder))
            {
                rateRepository.LoadDirectory(dataFolder, out errors);
            }
        }
    }
}
