using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace Currency_ConverterApp
{
    public partial class RatesForm : Form
    {
        private readonly ICurrencyArchiveService? _archiveService;

        private static readonly Dictionary<string, string> CurrencyNames =
            new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["USD"] = "دولار أمريكي",
                ["ILS"] = "شيكل",
                ["JOD"] = "دينار أردني",
                ["EGP"] = "جنيه مصري",
                ["SAR"] = "ريال سعودي",
                ["AED"] = "درهم إماراتي",
                ["KWD"] = "دينار كويتي",
                ["QAR"] = "ريال قطري",
                ["BHD"] = "دينار بحريني",
                ["OMR"] = "ريال عماني",
                ["TRY"] = "ليرة تركية"
            };

        public RatesForm()
        {
            InitializeComponent();
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            ConfigureGrid();
        }

        public RatesForm(ICurrencyArchiveService archiveService) : this()
        {
            _archiveService = archiveService ?? throw new ArgumentNullException(nameof(archiveService));
            WireEvents();
            RefreshDatesList(selectLatest: true);
        }

        private void ConfigureGrid()
        {
            dgvRates.AutoGenerateColumns = false;
            dgvRates.AllowUserToAddRows = false;
            dgvRates.AllowUserToDeleteRows = false;
            dgvRates.ReadOnly = true;
            dgvRates.MultiSelect = false;
            dgvRates.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRates.RowHeadersVisible = false;

            dgvRates.Columns.Clear();
            dgvRates.Columns.Add(new DataGridViewTextBoxColumn { Name = "Code", HeaderText = "الرمز", ReadOnly = true });
            dgvRates.Columns.Add(new DataGridViewTextBoxColumn { Name = "Name", HeaderText = "العملة", ReadOnly = true });
            dgvRates.Columns.Add(new DataGridViewTextBoxColumn { Name = "Rate", HeaderText = "لكل دولار", ReadOnly = true });
        }

        private void WireEvents()
        {
            cmbDate.SelectedIndexChanged -= CmbDate_SelectedIndexChanged;
            cmbDate.SelectedIndexChanged += CmbDate_SelectedIndexChanged;

            btnImportJson.Click -= BtnImportJson_Click;
            btnImportJson.Click += BtnImportJson_Click;
        }

        private void RefreshDatesList(bool selectLatest)
        {
            if (_archiveService == null)
                return;

            var dates = _archiveService.Archive.Keys
                .OrderByDescending(d => d)
                .ToList();

            cmbDate.SelectedIndexChanged -= CmbDate_SelectedIndexChanged;
            cmbDate.DataSource = null;

            if (dates.Count == 0)
            {
                dgvRates.Rows.Clear();
                lblCount.Text = "عدد العملات: 0";
                lblDateInfo.Text = "التاريخ: غير متوفر";
                cmbDate.SelectedIndexChanged += CmbDate_SelectedIndexChanged;
                return;
            }

            var items = dates
                .Select(d => new DateItem(d, d.ToString("dd-MM-yyyy", CultureInfo.InvariantCulture)))
                .ToList();

            cmbDate.DisplayMember = nameof(DateItem.Display);
            cmbDate.ValueMember = nameof(DateItem.Date);
            cmbDate.DataSource = items;

            int targetIndex = 0;
            if (!selectLatest && cmbDate.SelectedIndex >= 0)
                targetIndex = Math.Min(cmbDate.SelectedIndex, items.Count - 1);
            else if (_archiveService.LatestDate.HasValue)
            {
                int found = items.FindIndex(x => x.Date.Date == _archiveService.LatestDate.Value.Date);
                if (found >= 0) targetIndex = found;
            }

            cmbDate.SelectedIndex = targetIndex;
            cmbDate.SelectedIndexChanged += CmbDate_SelectedIndexChanged;

            if (cmbDate.SelectedItem is DateItem selected)
                BindSnapshot(selected.Date);
        }

        private void CmbDate_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (cmbDate.SelectedItem is DateItem selected)
                BindSnapshot(selected.Date);
        }

        private void BindSnapshot(DateTime date)
        {
            if (_archiveService == null)
                return;

            dgvRates.Rows.Clear();

            if (!_archiveService.Archive.TryGetValue(date, out var snapshot) || snapshot.Rates.Count == 0)
            {
                lblCount.Text = "عدد العملات: 0";
                lblDateInfo.Text = $"التاريخ: {date:dd-MM-yyyy}";
                MessageBox.Show("لا توجد أسعار متاحة لهذا التاريخ.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            foreach (var pair in snapshot.Rates.OrderBy(p => p.Key == "USD" ? 0 : 1).ThenBy(p => p.Key))
            {
                string displayName = CurrencyNames.TryGetValue(pair.Key, out var name) ? name : pair.Key;
                string formattedRate = pair.Value.ToString("0.0000", CultureInfo.InvariantCulture);
                dgvRates.Rows.Add(pair.Key, displayName, formattedRate);
            }

            lblCount.Text = $"عدد العملات: {snapshot.Rates.Count}";
            lblDateInfo.Text = $"التاريخ: {date:dd-MM-yyyy}";
        }

        private void BtnImportJson_Click(object? sender, EventArgs e)
        {
            if (_archiveService == null)
                return;

            using var dialog = new OpenFileDialog
            {
                Title = "اختر ملفات أسعار JSON",
                Filter = "JSON files (*.json)|*.json|All files (*.*)|*.*",
                Multiselect = true
            };

            if (dialog.ShowDialog() != DialogResult.OK || dialog.FileNames.Length == 0)
                return;

            try
            {
                _archiveService.LoadFromFiles(dialog.FileNames, out var errors);
                RefreshDatesList(selectLatest: true);

                int importedCount = Math.Max(0, dialog.FileNames.Length - errors.Count);
                MessageBox.Show(
                    $"تم استيراد {importedCount} ملف بنجاح." +
                    (errors.Count > 0 ? $"\nملاحظات/أخطاء:\n{string.Join("\n", errors)}" : string.Empty),
                    "استيراد JSON",
                    MessageBoxButtons.OK,
                    errors.Count > 0 ? MessageBoxIcon.Warning : MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"فشل استيراد الملفات: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private sealed record DateItem(DateTime Date, string Display);
    }
}