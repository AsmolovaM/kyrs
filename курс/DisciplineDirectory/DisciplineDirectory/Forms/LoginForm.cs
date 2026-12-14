using System;
using System.Windows.Forms;
using DisciplineDirectory.Data;
using DisciplineDirectory.Models;

namespace DisciplineDirectory.Forms
{
    /// <summary>
    /// Форма авторизации. После успешной проверки логина и пароля
    /// заполняет UserSession.Current и закрывается с DialogResult.OK.
    /// </summary>
    public partial class LoginForm : Form
    {
        private readonly UserRepository _users = new UserRepository();

        public LoginForm()
        {
            InitializeComponent();
            txtPassword.Text = string.Empty;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            lblError.Text = string.Empty;

            try
            {
                string error;
                UserSession session = _users.Authenticate(txtLogin.Text, txtPassword.Text, out error);

                if (session == null)
                {
                    lblError.Text = error;
                    txtPassword.SelectAll();
                    txtPassword.Focus();
                    return;
                }

                UserSession.Current = session;

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                lblError.Text = "Ошибка подключения к БД: " + ex.Message;
            }
        }

        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            txtLogin.Focus();
            txtLogin.SelectAll();
        }
    }
}
