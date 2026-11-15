using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Shopmanagement
{
    public partial class login : Form
    {
        public login()
        {
            InitializeComponent();
            txtUsername.Text = "admin";
            txtPassword.Text = String.Empty;
            btnSignIn.Click += SignIn_Click;
            btnTogglePassword.Click += (sender, args) => txtPassword.UseSystemPasswordChar = !txtPassword.UseSystemPasswordChar;
            txtPassword.KeyDown += (sender, args) => { if (args.KeyCode == Keys.Enter) SignIn_Click(sender, EventArgs.Empty); };
            BackendApiClient.AttachNavigation(this);
        }

        private async void SignIn_Click(object sender, EventArgs e)
        {
            if (String.IsNullOrWhiteSpace(txtUsername.Text) || String.IsNullOrEmpty(txtPassword.Text))
            {
                MessageBox.Show("Nhập tên đăng nhập và mật khẩu.", "Đăng nhập", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            btnSignIn.Enabled = false;
            try
            {
                await BackendApiClient.LoginAsync(txtUsername.Text.Trim(), txtPassword.Text);
                var dashboard = new Dashboard();
                dashboard.FormClosed += (dashboardSender, dashboardArgs) => Application.Exit();
                dashboard.Show();
                Hide();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Không đăng nhập được", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally { btnSignIn.Enabled = true; }
        }

       

        private void login_Load(object sender, EventArgs e)
        {

        }

        private void pnlLoginContent_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
