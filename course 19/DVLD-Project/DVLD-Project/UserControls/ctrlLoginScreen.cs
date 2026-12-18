using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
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
            string Username = tbUsername.Text;
            string Password = tbPassword.Text;
            if (string.IsNullOrEmpty(Username) || string.IsNullOrEmpty(Password))
            {
                lblUserPassNull.Visible = true;
                return;
            }
            else
            {
                lblUserPassNull.Visible = false;
                Login(Username, Password);
            }
        }

        private void tbUsername_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
