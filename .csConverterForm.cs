using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace Currency_ConverterApp
{
    public partial class ConverterForm : Form
    {
        private readonly ICurrencyArchiveService _archiveService;
        private readonly CurrencyConverterService _converterService;
        private IDictionary<string, decimal> _latestRates = new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase);
        private bool _isUpdatingCombos;

        public event EventHandler<FavoritePairEventArgs>? FavoriteAdded;

        public ConverterForm(
            ICurrencyArchiveService archiveService,
            CurrencyConverterService converterService)
        {
            InitializeComponent();
            _archiveService = archiveService ?? throw new ArgumentNullException(nameof(archiveService));
            _converterService = converterService ?? throw new ArgumentNullException(nameof(converterService));

            WireEvents();
            LoadLatestRates();
        }

        private void WireEvents()
        {
            btnSwap.Click += BtnSwap_Click;
            btnConvert.Click += BtnConvert_Click;
            btnAddFavorite.Click += BtnAddFavorite_Click;
            cmbFrom.SelectedIndexChanged += InputsChanged;
            cmbTo.SelectedIndexChanged += InputsChanged;
            txtAmount.TextChanged += InputsChanged;
        }
        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
        }

        public void LoadLatestRates()
        {
            _isUpdatingCombos = true;
            cmbFrom.Items.Clear();
            cmbTo.Items.Clear();

            if (_archiveService.Archive.Count == 0 || _archiveService.LatestDate == null)
            {
                lblLatestDate.Text = "أحدث تاريخ للأسعار: غير متوفر";
                txtResult.Text = string.Empty;
                lblRateInfo.Text = "يرجى تحميل ملف أسعار JSON أولاً";
                btnConvert.Enabled = false;
                btnSwap.Enabled = false;
                btnAddFavorite.Enabled = false;
                _isUpdatingCombos = false;
                return;
            }

            DateTime latestDate = _archiveService.LatestDate.Value.Date;
            lblLatestDate.Text = $"أحدث تاريخ للأسعار: {latestDate:yyyy-MM-dd}";

            _latestRates = _archiveService.Archive[latestDate].Rates;
            var codes = _latestRates.Keys.OrderBy(k => k).ToArray();

            cmbFrom.Items.AddRange(codes);
            cmbTo.Items.AddRange(codes);

            if (codes.Length > 0)
            {
                cmbFrom.SelectedItem = codes.Contains("USD") ? "USD" : codes[0];
                cmbTo.SelectedItem = codes.Contains("ILS") ? "ILS" : codes[Math.Min(1, codes.Length - 1)];
            }

            btnConvert.Enabled = true;
            btnSwap.Enabled = true;
            btnAddFavorite.Enabled = true;
            _isUpdatingCombos = false;

            Recalculate(showValidationErrors: false);
        }

        private void BtnSwap_Click(object? sender, EventArgs e)
        {
            if (cmbFrom.SelectedItem == null || cmbTo.SelectedItem == null)
                return;

            _isUpdatingCombos = true;
            object temp = cmbFrom.SelectedItem;
            cmbFrom.SelectedItem = cmbTo.SelectedItem;
            cmbTo.SelectedItem = temp;
            _isUpdatingCombos = false;

            Recalculate(showValidationErrors: true);
        }

        private void BtnConvert_Click(object? sender, EventArgs e)
        {
            Recalculate(showValidationErrors: true);
        }

        private void BtnAddFavorite_Click(object? sender, EventArgs e)
        {
            if (cmbFrom.SelectedItem is not string from || cmbTo.SelectedItem is not string to)
                return;


            if (string.Equals(from, to, StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("اختر عملتين مختلفتين لإضافتهما إلى المفضلة.", "تنبيه",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            FavoriteAdded?.Invoke(this, new FavoritePairEventArgs(from, to));
            MessageBox.Show($"تمت إضافة الزوج {from} -> {to} إلى المفضلة.", "المفضلة",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void InputsChanged(object? sender, EventArgs e)
        {
            if (_isUpdatingCombos)
                return;

            Recalculate(showValidationErrors: false);
        }
        private void btnAddFavorite_Click(object sender, EventArgs e)
        {
            var from = cmbFrom.Text.Trim().ToUpperInvariant();
            var to = cmbTo.Text.Trim().ToUpperInvariant();

            if (string.IsNullOrWhiteSpace(from) || string.IsNullOrWhiteSpace(to) || from == to)
            {
                MessageBox.Show("اختاري عملتين مختلفتين أولاً.", "تنبيه");
                return;
            }

            var pair = $"{from}/{to}";
            bool added = FavoritesStore.Add(pair);

            MessageBox.Show(
                added ? "تمت إضافة الزوج إلى المفضلة." : "هذا الزوج موجود بالفعل في المفضلة.",
                "المفضلة"
            );
        }
        public void SetPair(string fromCurrency, string toCurrency)
        {
            _isUpdatingCombos = true;
            try
            {
                if (!string.IsNullOrWhiteSpace(fromCurrency))
                {
                    int idxFrom = cmbFrom.FindStringExact(fromCurrency.Trim());
                    if (idxFrom >= 0) cmbFrom.SelectedIndex = idxFrom;
                    else cmbFrom.Text = fromCurrency.Trim();
                }

                if (!string.IsNullOrWhiteSpace(toCurrency))
                {
                    int idxTo = cmbTo.FindStringExact(toCurrency.Trim());
                    if (idxTo >= 0) cmbTo.SelectedIndex = idxTo;
                    else cmbTo.Text = toCurrency.Trim();
                }
            }
            finally
            {
                _isUpdatingCombos = false;
            }

            Recalculate(showValidationErrors: false);
        }


        private void Recalculate(bool showValidationErrors)
        {
            if (_latestRates == null || _latestRates.Count == 0 ||
                cmbFrom.SelectedItem == null || cmbTo.SelectedItem == null)
            {
                return;
            }
            if (cmbFrom.SelectedItem is not string from || cmbTo.SelectedItem is not string to)
                return;
            try
            {
                decimal unitRate = _converterService.Convert(1m, from, to, _latestRates);
                lblRateInfo.Text = $"1 {from} = {unitRate:F6} {to}";
            }
            catch
            {
                lblRateInfo.Text = string.Empty;
            }

            string rawAmount = txtAmount.Text.Trim();
            if (string.IsNullOrEmpty(rawAmount))
            {
                txtResult.Text = string.Empty;
                return;
            }

            if (!decimal.TryParse(rawAmount, NumberStyles.Number, CultureInfo.CurrentCulture, out decimal amount) &&
                !decimal.TryParse(rawAmount, NumberStyles.Number, CultureInfo.InvariantCulture, out amount))
            {
                txtResult.Text = string.Empty;
                if (showValidationErrors)
                {
                    MessageBox.Show("أدخل قيمة رقمية صحيحة للمبلغ.", "تنبيه",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                return;
            }

            if (amount < 0m)
            {
                txtResult.Text = string.Empty;
                if (showValidationErrors)
                {
                    MessageBox.Show("المبلغ يجب أن يكون صفراً أو موجباً.", "تنبيه",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                return;
            }

            try
            {
                decimal converted = _converterService.Convert(amount, from, to, _latestRates);
                txtResult.Text = $"{converted:F4} {to}";
            }
            catch (Exception ex)
            {
                txtResult.Text = string.Empty;
                if (showValidationErrors)
                {
                    MessageBox.Show(ex.Message, "خطأ في التحويل",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        

        private void ConverterForm_Load(object sender, EventArgs e)
        {

        }
    }

    public sealed class FavoritePairEventArgs : EventArgs
    {
        public FavoritePairEventArgs(string fromCurrency, string toCurrency)
        {
            FromCurrency = fromCurrency;
            ToCurrency = toCurrency;
        }

        public string FromCurrency { get; }
        public string ToCurrency { get; }
    }
}
