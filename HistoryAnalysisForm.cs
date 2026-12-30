using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace Currency_ConverterApp
{
    public class HistoryAnalysisForm : Form
    {
        private readonly ICurrencyArchiveService? _archiveService;

        private ComboBox cmbCurrency = null!;
        private TextBox txtFromDate = null!;
        private TextBox txtToDate = null!;
        private Button btnShowChart = null!;
        private Panel pnlChart = null!;
        private Label lblStats = null!;
        private Label lblStatus = null!;

        private List<(DateTime Date, decimal Rate)> _points = new();

        public HistoryAnalysisForm() : this(null)
        {
        }

        public HistoryAnalysisForm(ICurrencyArchiveService? archiveService)
        {
            _archiveService = archiveService;
            InitializeUi();
            LoadCurrenciesAndDates();
        }

        private void InitializeUi()
        {
            this.Text = "التحليل التاريخي";
            this.RightToLeft = RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.BackColor = Color.FromArgb(245, 247, 250);
            this.Font = new Font("Segoe UI", 10F);

            var lblTitle = new Label
            {
                Text = "التحليل التاريخي مقابل الدولار",
                Font = new Font("Segoe UI", 15F, FontStyle.Bold),
                ForeColor = Color.FromArgb(24, 44, 97),
                Location = new Point(24, 18),
                AutoSize = true
            };

            var lblCurrency = new Label { Text = "العملة:", Location = new Point(24, 68), AutoSize = true };
            cmbCurrency = new ComboBox
            {
                Location = new Point(95, 64),
                Width = 140,
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            var lblFrom = new Label { Text = "من تاريخ:", Location = new Point(260, 68), AutoSize = true };
            txtFromDate = new TextBox { Location = new Point(335, 64), Width = 125, Text = "01-12-2026" };

            var lblTo = new Label { Text = "إلى تاريخ:", Location = new Point(480, 68), AutoSize = true };
            txtToDate = new TextBox { Location = new Point(555, 64), Width = 125, Text = "05-12-2026" };

            btnShowChart = new Button
            {
                Text = "عرض الرسم",
                Location = new Point(24, 108),
                Width = 150,
                Height = 36,
                BackColor = Color.FromArgb(30, 102, 178),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnShowChart.Click += BtnShowChart_Click;

            lblStats = new Label
            {
                Location = new Point(195, 114),
                Size = new Size(650, 26),
                ForeColor = Color.FromArgb(44, 62, 80),
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold)
            };

            lblStatus = new Label
            {
                Location = new Point(24, 150),
                Size = new Size(700, 22),
                ForeColor = Color.DimGray
            };

            pnlChart = new Panel
            {
                Location = new Point(24, 180),
                Size = new Size(760, 320),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };
            pnlChart.Paint += PnlChart_Paint;
            pnlChart.Resize += (s, e) => pnlChart.Invalidate();

            this.Controls.Add(lblTitle);
            this.Controls.Add(lblCurrency);
            this.Controls.Add(cmbCurrency);
            this.Controls.Add(lblFrom);
            this.Controls.Add(txtFromDate);
            this.Controls.Add(lblTo);
            this.Controls.Add(txtToDate);
            this.Controls.Add(btnShowChart);
            this.Controls.Add(lblStats);
            this.Controls.Add(lblStatus);
            this.Controls.Add(pnlChart);
        }

        private void LoadCurrenciesAndDates()
        {
            var defaults = new[] { "ILS", "EUR", "GBP", "SAR", "AED", "TRY", "JPY", "CAD", "CHF", "CNY" };
            cmbCurrency.Items.AddRange(defaults.Cast<object>().ToArray());
            cmbCurrency.SelectedIndex = 0;

            if (_archiveService == null)
            {
                lblStatus.Text = "وضع العرض التجريبي (لا توجد خدمة أرشيف مرتبطة).";
                return;
            }

            var dates = TryGetAvailableDates(_archiveService);
            if (dates.Count > 0)
            {
                txtFromDate.Text = dates.First().ToString("dd-MM-yyyy");
                txtToDate.Text = dates.Last().ToString("dd-MM-yyyy");
            }
        }

        private void BtnShowChart_Click(object? sender, EventArgs e)
        {
            if (cmbCurrency.SelectedItem == null) return;
            string currency = cmbCurrency.SelectedItem.ToString()!;

            string[] formats = { "dd-MM-yyyy", "yyyy-MM-dd", "dd/MM/yyyy" };
            if (!DateTime.TryParseExact(txtFromDate.Text.Trim(), formats, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime fromDate) ||
                !DateTime.TryParseExact(txtToDate.Text.Trim(), formats, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime toDate))
            {
                MessageBox.Show("اكتبي التاريخ بصيغة dd-MM-yyyy مثل 01-12-2026.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (toDate < fromDate)
            {
                MessageBox.Show("تاريخ النهاية يجب أن يكون بعد تاريخ البداية أو مساوياً له.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _points = BuildSeries(currency, fromDate.Date, toDate.Date);

            if (_points.Count == 0)
            {
                lblStats.Text = string.Empty;
                lblStatus.Text = "لا توجد بيانات متوفرة ضمن هذا النطاق الزمني.";
                pnlChart.Invalidate();
                return;
            }

            decimal min = _points.Min(p => p.Rate);
            decimal max = _points.Max(p => p.Rate);
            decimal avg = _points.Average(p => p.Rate);

            lblStats.Text = $"النقاط: {_points.Count}  |  الأدنى: {min:N4}  |  الأعلى: {max:N4}  |  المتوسط: {avg:N4}";
            lblStatus.Text = $"سلسلة {currency}/USD من {fromDate:dd-MM-yyyy} إلى {toDate:dd-MM-yyyy}";
            pnlChart.Invalidate();
        }

        private List<(DateTime Date, decimal Rate)> BuildSeries(string currency, DateTime fromDate, DateTime toDate)
        {
            var result = new List<(DateTime Date, decimal Rate)>();

            if (_archiveService != null)
            {
                var dates = TryGetAvailableDates(_archiveService)
                    .Where(d => d.Date >= fromDate && d.Date <= toDate)
                    .OrderBy(d => d.Date)
                    .ToList();

                foreach (var day in dates)
                {
                    if (TryGetRateForDate(_archiveService, day, currency, out decimal rate) && rate > 0)
                    {
                        result.Add((day.Date, rate));
                    }
                }
            }

            if (result.Count == 0)
            {
                decimal baseRate = currency switch
                {
                    "ILS" => 3.27m,
                    "EUR" => 0.95m,
                    "GBP" => 0.79m,
                    "SAR" => 3.75m,
                    _ => 3.67m
                };

                int days = Math.Min((toDate - fromDate).Days, 30);
                for (int i = 0; i <= days; i++)
                {
                    decimal delta = (decimal)Math.Sin(i * 0.9) * 0.02m;
                    result.Add((fromDate.AddDays(i), Math.Round(baseRate + delta, 4)));
                }
            }

            return result;
        }

        private static List<DateTime> TryGetAvailableDates(ICurrencyArchiveService service)
        {
            try
            {
                var type = service.GetType();
                var method = type.GetMethod("GetAvailableDates") ?? type.GetMethod("GetDates");
                if (method?.Invoke(service, null) is IEnumerable items)
                {
                    return items.OfType<DateTime>().OrderBy(d => d).ToList();
                }
            }
            catch
            {
                // تجاهل في حال عدم توفر الدالة
            }
            return new List<DateTime>();
        }

        private static bool TryGetRateForDate(ICurrencyArchiveService service, DateTime day, string currency, out decimal rate)
        {
            rate = 0m;
            try
            {
                var type = service.GetType();
                var method = type.GetMethod("GetRatesForDate") ?? type.GetMethod("GetRates");
                if (method == null) return false;

                var raw = method.Invoke(service, new object[] { day });
                if (raw is IDictionary<string, decimal> dict && dict.TryGetValue(currency, out decimal found))
                {
                    rate = found;
                    return true;
                }
            }
            catch
            {
                // تجاهل في حال عدم توفر الدالة
            }
            return false;
        }

        private void PnlChart_Paint(object? sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            int left = 65;
            int right = pnlChart.Width - 25;
            int top = 25;
            int bottom = pnlChart.Height - 45;

            if (right <= left || bottom <= top) return;

            using var axisPen = new Pen(Color.Silver, 1.5f);
            using var gridPen = new Pen(Color.FromArgb(235, 238, 242), 1f);
            using var linePen = new Pen(Color.FromArgb(30, 102, 178), 3f);
            using var pointBrush = new SolidBrush(Color.FromArgb(30, 102, 178));
            using var labelBrush = new SolidBrush(Color.DimGray);
            using var font = new Font("Segoe UI", 8.5f);

            for (int i = 0; i <= 4; i++)
            {
                float y = top + (bottom - top) * i / 4f;
                g.DrawLine(gridPen, left, y, right, y);
            }

            g.DrawLine(axisPen, left, bottom, right, bottom);
            g.DrawLine(axisPen, left, top, left, bottom);

            if (_points.Count == 0)
            {
                g.DrawString("اضغطي «عرض الرسم» لعرض المنحنى التاريخي", font, labelBrush, left + 20, top + 20);
                return;
            }

            decimal minVal = _points.Min(p => p.Rate);
            decimal maxVal = _points.Max(p => p.Rate);
            if (maxVal == minVal)
            {
                minVal -= 0.01m;
                maxVal += 0.01m;
            }

            var screenPoints = new PointF[_points.Count];
            for (int i = 0; i < _points.Count; i++)
            {
                float x = _points.Count == 1
                    ? (left + right) / 2f
                    : left + (right - left) * i / (float)(_points.Count - 1);

                double ratio = (double)((_points[i].Rate - minVal) / (maxVal - minVal));
                float y = bottom - (float)(ratio * (bottom - top));
                screenPoints[i] = new PointF(x, y);

                string dateLabel = _points[i].Date.ToString("dd-MM");
                g.DrawString(dateLabel, font, labelBrush, x - 16, bottom + 8);
            }

            for (int i = 0; i <= 4; i++)
            {
                float y = top + (bottom - top) * i / 4f;
                decimal val = maxVal - (maxVal - minVal) * i / 4m;
                g.DrawString(val.ToString("N2"), font, labelBrush, 8, y - 8);
            }

            if (screenPoints.Length > 1)
                g.DrawLines(linePen, screenPoints);

            foreach (var pt in screenPoints)
                g.FillEllipse(pointBrush, pt.X - 4, pt.Y - 4, 8, 8);
        }
    }
}