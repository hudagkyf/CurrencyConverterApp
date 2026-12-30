using Currency_ConverterApp;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Reflection.Emit;
using System.Text;
using System.Windows.Forms;

namespace Currency_ConverterApp
{
    public partial class MainForm : Form
    {
        private readonly ICurrencyArchiveService _archiveService = new CurrencyArchiveService();
        public MainForm()
        {
            InitializeComponent();
        }
        private void OpenRatesForm()
        {
            var ratesForm = new RatesForm(_archiveService);
            ratesForm.TopLevel = false;
            ratesForm.FormBorderStyle = FormBorderStyle.None;
            ratesForm.Dock = DockStyle.Fill;

            pnlContent.Controls.Clear();
            pnlContent.Controls.Add(ratesForm);
            ratesForm.Show();
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            // مثال: استبدلي label10 بالاسم الحقيقي للعنصر
            label10.Click += (s, e) => OpenHistoryForm();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {
            OpenRatesForm();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {
            OpenConvertForm();
        }

        private void label8_Click_1(object sender, EventArgs e)
        {
            OpenConvertForm();
        }   // <-- هذا القوس هو اللي ناقص

        private void OpenConvertForm()
        {
            var converterService = new CurrencyConverterService();
            var convertForm = new ConverterForm(_archiveService, converterService);
            convertForm.TopLevel = false;
            convertForm.FormBorderStyle = FormBorderStyle.None;
            convertForm.Dock = DockStyle.Fill;
            pnlContent.Controls.Clear();
            pnlContent.Controls.Add(convertForm);
            convertForm.Show();
        }

        private void label9_Click(object sender, EventArgs e)
        {
            OpenFavoritesForm();
        }

        private void OpenFavoritesForm()
        {
            var favoritesForm = new FavoritesForm(_archiveService);
            favoritesForm.TopLevel = false;
            favoritesForm.FormBorderStyle = FormBorderStyle.None;
            favoritesForm.Dock = DockStyle.Fill;

            favoritesForm.OpenPairRequested += pair =>
            {
                var parts = pair.Split('/');
                var fromCurrency = parts.Length > 0 ? parts[0].Trim() : string.Empty;
                var toCurrency = parts.Length > 1 ? parts[1].Trim() : string.Empty;

                var converterService = new CurrencyConverterService();
                var convertForm = new ConverterForm(_archiveService, converterService);
                convertForm.TopLevel = false;
                convertForm.FormBorderStyle = FormBorderStyle.None;
                convertForm.Dock = DockStyle.Fill;

                // إذا أضفتِ SetPair داخل csConverterForm:
                // convertForm.SetPair(fromCurrency, toCurrency);

                pnlContent.Controls.Clear();
                pnlContent.Controls.Add(convertForm);
                convertForm.Show();
            };

            pnlContent.Controls.Clear();
            pnlContent.Controls.Add(favoritesForm);
            favoritesForm.Show();

        }
    



private void OpenHistoryForm()
        {
            var historyForm = new HistoryAnalysisForm(_archiveService);
            historyForm.TopLevel = false;
            historyForm.FormBorderStyle = FormBorderStyle.None;
            historyForm.Dock = DockStyle.Fill;

            pnlContent.Controls.Clear();
            pnlContent.Controls.Add(historyForm);
            historyForm.Show();
        }
    }
}



    