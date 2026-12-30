namespace Currency_ConverterApp
{
    partial class MainForm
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
            pnlContent = new Panel();
            label3 = new Label();
            label4 = new Label();
            label8 = new Label();
            pnlMenu = new Panel();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label9 = new Label();
            label10 = new Label();
            label11 = new Label();
            pnlContent.SuspendLayout();
            SuspendLayout();
            // 
            // pnlContent
            // 
            pnlContent.Controls.Add(label3);
            pnlContent.Controls.Add(label4);
            pnlContent.Controls.Add(label9);
            pnlContent.Controls.Add(label8);
            pnlContent.Dock = DockStyle.Fill;
            pnlContent.Location = new Point(0, 0);
            pnlContent.Name = "pnlContent";
            pnlContent.Size = new Size(1027, 588);
            pnlContent.TabIndex = 0;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 10F);
            label3.Location = new Point(279, 160);
            label3.Name = "label3";
            label3.Size = new Size(426, 140);
            label3.TabIndex = 2;
            label3.Text = "مرحباً بك في نظام تحويل العملات\n\nإدارة أسعار الصرف وتحويل العملات وتحليلها تاريخياً\n\nاختر إحدى الوظائف من القائمة الجانبية للبدء";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(339, 471);
            label4.Name = "label4";
            label4.Size = new Size(356, 50);
            label4.TabIndex = 3;
            label4.Text = "منطقة عرض النوافذ الفرعية (Panel Container)\r\n pnlContent.Controls.Add(childForm)";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.BackColor = SystemColors.ControlLight;
            label8.Font = new Font("Segoe UI", 10F);
            label8.Location = new Point(888, 244);
            label8.Name = "label8";
            label8.Size = new Size(139, 28);
            label8.TabIndex = 7;
            label8.Text = "تحويل العملات ";
            label8.Click += label8_Click_1;
            // 
            // pnlMenu
            // 
            pnlMenu.Dock = DockStyle.Right;
            pnlMenu.Location = new Point(793, 0);
            pnlMenu.Name = "pnlMenu";
            pnlMenu.Size = new Size(234, 588);
            pnlMenu.TabIndex = 1;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = SystemColors.ActiveCaption;
            label5.Font = new Font("Segoe UI", 16F);
            label5.Location = new Point(21, 9);
            label5.Name = "label5";
            label5.Size = new Size(118, 45);
            label5.TabIndex = 4;
            label5.Text = "القائمة ";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.BackColor = SystemColors.ControlLight;
            label6.Font = new Font("Segoe UI", 13F);
            label6.Location = new Point(21, 103);
            label6.Name = "label6";
            label6.Size = new Size(109, 36);
            label6.TabIndex = 5;
            label6.Text = "الرئيسية ";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.BackColor = SystemColors.ControlLight;
            label7.Font = new Font("Segoe UI", 10F);
            label7.Location = new Point(4, 181);
            label7.Name = "label7";
            label7.Size = new Size(135, 28);
            label7.TabIndex = 6;
            label7.Text = "اسعار العملات ";
            label7.Click += label7_Click;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.BackColor = SystemColors.ControlLight;
            label9.Font = new Font("Segoe UI", 10F);
            label9.Location = new Point(897, 302);
            label9.Name = "label9";
            label9.Size = new Size(88, 28);
            label9.TabIndex = 8;
            label9.Text = "المفضلة ";
            label9.Click += label9_Click;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.BackColor = SystemColors.ControlLight;
            label10.Font = new Font("Segoe UI", 10F);
            label10.Location = new Point(6, 351);
            label10.Name = "label10";
            label10.Size = new Size(133, 28);
            label10.TabIndex = 9;
            label10.Text = "تحليل التريخي ";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.BackColor = SystemColors.Highlight;
            label11.Font = new Font("Segoe UI", 10F);
            label11.Location = new Point(7, 541);
            label11.Name = "label11";
            label11.Size = new Size(132, 28);
            label11.TabIndex = 10;
            label11.Text = "تسجيل الخروج ";
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1027, 588);
            Controls.Add(label11);
            Controls.Add(label10);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(pnlMenu);
            Controls.Add(pnlContent);
            Name = "MainForm";
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            Text = "نظام تحويل العملات";
            Load += Form2_Load;
            pnlContent.ResumeLayout(false);
            pnlContent.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlContent;
        private Panel pnlMenu;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;
        private Label label9;
        private Label label10;
        private Label label11;
    }
}