using System;
using System.Collections.Generic;
using System.Text;

namespace Currency_ConverterApp
{
    partial class FavoritesForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.ListBox listBox1;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            listBox1 = new ListBox();
            label1 = new Label();
            button1 = new Button();
            button2 = new Button();
            SuspendLayout();
            // 
            // listBox1
            // 
            listBox1.FormattingEnabled = true;
            listBox1.Location = new Point(91, 200);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(600, 279);
            listBox1.TabIndex = 0;
            
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F);
            label1.Location = new Point(614, 31);
            label1.Name = "label1";
            label1.Size = new Size(165, 32);
            label1.TabIndex = 1;
            label1.Text = "الأزواج المفضلة";
            
            // 
            // button1
            // 
            button1.Font = new Font("Segoe UI", 12F);
            button1.Location = new Point(127, 125);
            button1.Name = "button1";
            button1.Size = new Size(223, 56);
            button1.TabIndex = 2;
            button1.Text = "لحذف زوج مفضّل";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.Font = new Font("Segoe UI", 12F);
            button2.Location = new Point(415, 125);
            button2.Name = "button2";
            button2.Size = new Size(224, 56);
            button2.TabIndex = 3;
            button2.Text = "لزوج في المحوّل";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // FavoritesForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(834, 529);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(label1);
            Controls.Add(listBox1);
            Name = "FavoritesForm";
            Text = "FavoritesForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Button button1;
        private Button button2;
    }
}
