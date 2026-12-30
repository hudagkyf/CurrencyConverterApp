namespace Currency_ConverterApp
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            txtPassword = new TextBox();
            txtUsernaem = new TextBox();
            label3 = new Label();
            button1 = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Akhbar MT", 20F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 1, true);
            label1.Location = new Point(56, 186);
            label1.Margin = new Padding(6, 0, 6, 0);
            label1.Name = "label1";
            label1.Size = new Size(174, 68);
            label1.TabIndex = 0;
            label1.Text = "اسم المستخدم ";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Times New Roman", 18F, FontStyle.Bold, GraphicsUnit.Point, 0, true);
            label2.Location = new Point(56, 292);
            label2.Name = "label2";
            label2.Size = new Size(166, 41);
            label2.TabIndex = 1;
            label2.Text = "كلمة المرور ";
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(347, 313);
            txtPassword.Name = "txtPassword";
            txtPassword.PasswordChar = '*';
            txtPassword.Size = new Size(244, 49);
            txtPassword.TabIndex = 1;
            // 
            // txtUsernaem
            // 
            txtUsernaem.Location = new Point(347, 195);
            txtUsernaem.Name = "txtUsernaem";
            txtUsernaem.Size = new Size(244, 49);
            txtUsernaem.TabIndex = 0;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Times New Roman", 40F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = SystemColors.HotTrack;
            label3.Location = new Point(78, 45);
            label3.Name = "label3";
            label3.Size = new Size(581, 90);
            label3.TabIndex = 5;
            label3.Text = "نظا م تحويل العملات ";
            // 
            // button1
            // 
            button1.BackColor = SystemColors.GradientActiveCaption;
            button1.Font = new Font("Times New Roman", 20F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.Location = new Point(68, 413);
            button1.Name = "button1";
            button1.Size = new Size(523, 102);
            button1.TabIndex = 3;
            button1.Text = "تسجيل الدخول ";
            button1.UseVisualStyleBackColor = false;
            button1.UseWaitCursor = true;
            button1.Click += button1_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(21F, 41F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ButtonFace;
            ClientSize = new Size(1073, 943);
            Controls.Add(button1);
            Controls.Add(label3);
            Controls.Add(txtUsernaem);
            Controls.Add(txtPassword);
            Controls.Add(label2);
            Controls.Add(label1);
            Enabled = true;
            Font = new Font("Times New Roman", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Margin = new Padding(3, 7, 3, 7);
            MaximizeBox = false;
            MdiChildrenMinimizedAnchorBottom = false;
            MinimizeBox = false;
            Name = "Form1";
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "تسجيل الدخول ";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private TextBox txtPassword;
        private TextBox txtUsernaem;
        private Label label3;
        private Button button1; 
    }
}
