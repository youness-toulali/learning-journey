using DVLD_Business;
using System;
using System.Windows.Forms;

namespace DVLD_Project.UserControls
{
    public partial class ctrlLoginScreen : UserControl
    {
        public event Action<string, string> OnLogin;
        protected virtual void Login(string Username, string Password)
        {
            Action<string, string> Handler = OnLogin;
            if (Handler != null)
            {
                Handler(Username, Password);
            }
        }
        public ctrlLoginScreen()
        {
            InitializeComponent();
        }

        private void btnCloseLoginScreen_Click(object sender, EventArgs e)
        {
            Login(null, null);
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
           // string Username = tbUsername.Text;
            //string Password = tbPassword.Text;
            if (string.IsNullOrWhiteSpace(Username) || string.IsNullOrWhiteSpace(Password))
            {
                return;
            }
            else
            {
                Login(Username, Password);
            }
        }

        private void tbUsername_TextChanged(object sender, EventArgs e)
        {

        }
        public string Username
        {
            get { return tbUsername.Text; }
            set { tbUsername.Text = value; }
        }
        public string Password
        {
            get { return tbPassword.Text; }
            set { tbPassword.Text = value; }
        }

        private void tbUsername_Validating(object sender, System.ComponentModel.CancelEventArgs e)
        {
            //string username = tbUsername.Text.Trim();
            if (string.IsNullOrWhiteSpace(Username))
            {
                e.Cancel = true;
                errorProvider1.SetError(tbUsername, "Username required.");
                return;
            }
            errorProvider1.SetError(tbUsername, "");
        }

        private void tbPassword_Validating(object sender, System.ComponentModel.CancelEventArgs e)
        {
            //string password = tbPassword.Text.Trim();
            if (string.IsNullOrWhiteSpace(Password))
            {
                e.Cancel = true;
                errorProvider1.SetError(tbPassword, "Password required.");
                return;
            }
            errorProvider1.SetError(tbPassword, "");
        }

        private void ctrlLoginScreen_Load(object sender, EventArgs e)
        {

        }
    }
}
