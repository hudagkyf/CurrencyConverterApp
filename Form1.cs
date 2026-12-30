using static System.Windows.Forms.VisualStyles.VisualStyleElement;

using System;
using System.Windows.Forms;

namespace Currency_ConverterApp
{
    public partial class Form1 : Form
    {
        private readonly AuthService _authService = new AuthService();

        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string username = txtUsernaem.Text;
            string password = txtPassword.Text;

            if (!_authService.ValidateLogin(username, password))
            {
                MessageBox.Show("اسم المستخدم أو كلمة المرور غير صحيحة", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPassword.Clear();
                txtPassword.Focus();
                return;
            }

            this.Hide();
            using (var mainForm = new MainForm()) // إذا طلع خط أحمر تحت MainForm غيّريها إلى Form2
            {
                mainForm.ShowDialog();
            }

            txtPassword.Clear();
            txtUsernaem.Clear();
            this.Show();
            txtUsernaem.Focus();
        }
    }
}