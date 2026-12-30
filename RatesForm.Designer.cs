namespace Currency_ConverterApp
{
    partial class RatesForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            cmbDate = new ComboBox();
            btnImportJson = new Button();
            dgvRates = new DataGridView();
            lblCount = new Label();
            lblDateInfo = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvRates).BeginInit();
            SuspendLayout();
            // 
            // cmbDate
            // 
            cmbDate.FormattingEnabled = true;
            cmbDate.Location = new Point(478, 64);
            cmbDate.Name = "cmbDate";
            cmbDate.Size = new Size(224, 33);
            cmbDate.TabIndex = 0;
            
            // 
            // btnImportJson
            // 
            btnImportJson.Location = new Point(240, 51);
            btnImportJson.Name = "btnImportJson";
            btnImportJson.Size = new Size(209, 57);
            btnImportJson.TabIndex = 1;
            btnImportJson.Text = "button1";
            btnImportJson.UseVisualStyleBackColor = true;
            // 
            // dgvRates
            // 
            dgvRates.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvRates.Location = new Point(257, 140);
            dgvRates.Name = "dgvRates";
            dgvRates.RowHeadersWidth = 62;
            dgvRates.Size = new Size(108, 70);
            dgvRates.TabIndex = 2;
            // 
            // lblCount
            // 
            lblCount.AutoSize = true;
            lblCount.Location = new Point(588, 185);
            lblCount.Name = "lblCount";
            lblCount.Size = new Size(59, 25);
            lblCount.TabIndex = 3;
            lblCount.Text = "label1";
            // 
            // lblDateInfo
            // 
            lblDateInfo.AutoSize = true;
            lblDateInfo.Location = new Point(498, 185);
            lblDateInfo.Name = "lblDateInfo";
            lblDateInfo.Size = new Size(59, 25);
            lblDateInfo.TabIndex = 4;
            lblDateInfo.Text = "label2";
            // 
            // RatesForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(933, 450);
            Controls.Add(lblDateInfo);
            Controls.Add(lblCount);
            Controls.Add(dgvRates);
            Controls.Add(btnImportJson);
            Controls.Add(cmbDate);
            Name = "RatesForm";
            Text = "RatesForm";
            ((System.ComponentModel.ISupportInitialize)dgvRates).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cmbDate;
        private Button btnImportJson;
        private DataGridView dgvRates;
        private Label lblCount;
        private Label lblDateInfo;
    }
}