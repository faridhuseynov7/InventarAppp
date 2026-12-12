using System;
using System.Windows.Forms;
using InventarApp.DataAccess;

namespace InventarApp.Forms
{
    public partial class LoginForm : Form
    {
        private readonly IUserRepository _userRepo = new UserRepository();

        public LoginForm()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("İstifadəçi adı və şifrə daxil edin.", "Xəbərdarlıq", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var user = _userRepo.Authenticate(username, password);
                if (user == null)
                {
                    MessageBox.Show("İstifadəçi adı və ya şifrə yanlışdır!", "Giriş Xətası", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                SessionContext.CurrentUser = user;
                this.Hide();
                using (var mainForm = new MainDashboardForm())
                {
                    mainForm.ShowDialog();
                }
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Verilənlər bazası bağlantı xətası:\n" + ex.Message, "Xəta", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
