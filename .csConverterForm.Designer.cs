using Currency_ConverterApp;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace Currency_ConverterApp
{
    partial class ConverterForm
    {
        private System.ComponentModel.IContainer components = null;

        private Label lblTitle;
        private Label lblLatestDate;
        private Label lblFrom;
        private ComboBox cmbFrom;
        private Label lblAmount;
        private TextBox txtAmount;
        private Button btnSwap;
        private Label lblTo;
        private ComboBox cmbTo;
        private Label lblResultLabel;
        private TextBox txtResult;
        private Button btnConvert;
        private Button btnAddFavorite;
        private Label lblRateInfo;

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
            this.lblLatestDate = new Label();
            this.lblFrom = new Label();
            this.cmbFrom = new ComboBox();
            this.lblAmount = new Label();
            this.txtAmount = new TextBox();
            this.btnSwap = new Button();
            this.lblTo = new Label();
            this.cmbTo = new ComboBox();
            this.lblResultLabel = new Label();
            this.txtResult = new TextBox();
            this.btnConvert = new Button();
            this.btnAddFavorite = new Button();
            this.lblRateInfo = new Label();
            this.SuspendLayout();

            
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            this.lblTitle.ForeColor = Color.FromArgb(30, 41, 59);
            this.lblTitle.Location = new Point(360, 28);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Text = "تحويل العملات";

            // lblLatestDate
            this.lblLatestDate.AutoSize = true;
            this.lblLatestDate.Font = new Font("Segoe UI", 10.5F);
            this.lblLatestDate.ForeColor = Color.FromArgb(71, 85, 105);
            this.lblLatestDate.Location = new Point(315, 68);
            this.lblLatestDate.Name = "lblLatestDate";
            this.lblLatestDate.Text = "أحدث تاريخ للأسعار: --";

            // lblFrom
            this.lblFrom.AutoSize = true;
            this.lblFrom.Font = new Font("Segoe UI", 11F);
            this.lblFrom.Location = new Point(445, 118);
            this.lblFrom.Name = "lblFrom";
            this.lblFrom.Text = "من عملة";

            // cmbFrom
            this.cmbFrom.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbFrom.Font = new Font("Segoe UI", 11F);
            this.cmbFrom.Location = new Point(160, 114);
            this.cmbFrom.Name = "cmbFrom";
            this.cmbFrom.Size = new Size(270, 33);

            // lblAmount
            this.lblAmount.AutoSize = true;
            this.lblAmount.Font = new Font("Segoe UI", 11F);
            this.lblAmount.Location = new Point(445, 163);
            this.lblAmount.Name = "lblAmount";
            this.lblAmount.Text = "المبلغ";

            // txtAmount
            this.txtAmount.Font = new Font("Segoe UI", 11F);
            this.txtAmount.Location = new Point(160, 159);
            this.txtAmount.Name = "txtAmount";
            this.txtAmount.Size = new Size(270, 33);
            this.txtAmount.Text = "100";

            // btnSwap
            this.btnSwap.BackColor = Color.FromArgb(29, 112, 162);
            this.btnSwap.FlatStyle = FlatStyle.Flat;
            this.btnSwap.FlatAppearance.BorderSize = 0;
            this.btnSwap.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            this.btnSwap.ForeColor = Color.White;
            this.btnSwap.Location = new Point(160, 204);
            this.btnSwap.Name = "btnSwap";
            this.btnSwap.Size = new Size(270, 36);
            this.btnSwap.Text = "تبديل العملات";
            this.btnSwap.UseVisualStyleBackColor = false;

            // lblTo
            this.lblTo.AutoSize = true;
            this.lblTo.Font = new Font("Segoe UI", 11F);
            this.lblTo.Location = new Point(445, 258);
            this.lblTo.Name = "lblTo";
            this.lblTo.Text = "إلى عملة";

            // cmbTo
            this.cmbTo.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbTo.Font = new Font("Segoe UI", 11F);
            this.cmbTo.Location = new Point(160, 254);
            this.cmbTo.Name = "cmbTo";
            this.cmbTo.Size = new Size(270, 33);

            // lblResultLabel
            this.lblResultLabel.AutoSize = true;
            this.lblResultLabel.Font = new Font("Segoe UI", 11F);
            this.lblResultLabel.Location = new Point(445, 303);
            this.lblResultLabel.Name = "lblResultLabel";
            this.lblResultLabel.Text = "المبلغ بعد التحويل";

            // txtResult
            this.txtResult.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.txtResult.Location = new Point(160, 299);
            this.txtResult.Name = "txtResult";
            this.txtResult.ReadOnly = true;
            this.txtResult.Size = new Size(270, 33);

            // btnConvert
            this.btnConvert.BackColor = Color.FromArgb(29, 112, 162);
            this.btnConvert.FlatStyle = FlatStyle.Flat;
            this.btnConvert.FlatAppearance.BorderSize = 0;
            this.btnConvert.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            this.btnConvert.ForeColor = Color.White;
            this.btnConvert.Location = new Point(160, 355);
            this.btnConvert.Name = "btnConvert";
            this.btnConvert.Size = new Size(128, 38);
            this.btnConvert.Text = "تحويل";
            this.btnConvert.UseVisualStyleBackColor = false;

            // btnAddFavorite
            this.btnAddFavorite.BackColor = Color.FromArgb(29, 112, 162);
            this.btnAddFavorite.FlatStyle = FlatStyle.Flat;
            this.btnAddFavorite.FlatAppearance.BorderSize = 0;
            this.btnAddFavorite.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            this.btnAddFavorite.ForeColor = Color.White;
            this.btnAddFavorite.Location = new Point(302, 355);
            this.btnAddFavorite.Name = "btnAddFavorite";
            this.btnAddFavorite.Size = new Size(128, 38);
            this.btnAddFavorite.Text = "إضافة للمفضلة";
            this.btnAddFavorite.UseVisualStyleBackColor = false;

            // lblRateInfo
            this.lblRateInfo.AutoSize = true;
            this.lblRateInfo.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            this.lblRateInfo.ForeColor = Color.FromArgb(30, 41, 59);
            this.lblRateInfo.Location = new Point(215, 412);
            this.lblRateInfo.Name = "lblRateInfo";
            this.lblRateInfo.Text = "1 USD = 0.000000 ILS";

            // ConverterForm
            this.BackColor = Color.FromArgb(241, 245, 249);
            this.ClientSize = new Size(620, 470);
            this.Controls.Add(this.lblRateInfo);
            this.Controls.Add(this.btnAddFavorite);
            this.Controls.Add(this.btnConvert);
            this.Controls.Add(this.txtResult);
            this.Controls.Add(this.lblResultLabel);
            this.Controls.Add(this.cmbTo);
            this.Controls.Add(this.lblTo);
            this.Controls.Add(this.btnSwap);
            this.Controls.Add(this.txtAmount);
            this.Controls.Add(this.lblAmount);
            this.Controls.Add(this.cmbFrom);
            this.Controls.Add(this.lblFrom);
            this.Controls.Add(this.lblLatestDate);
            this.Controls.Add(this.lblTitle);
            this.FormBorderStyle = FormBorderStyle.Sizable;
            this.ClientSize = new System.Drawing.Size(800, 500);
            this.Name = "ConverterForm";
            this.RightToLeft = RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
