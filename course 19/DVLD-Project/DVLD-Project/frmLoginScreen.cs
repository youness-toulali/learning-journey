
using DVLD_Project.UserControls;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DVLD_Business;


namespace DVLD_Project
{
    public partial class frmLoginScreen : Form
    {
        public frmLoginScreen()
        {
            InitializeComponent();
        }

        private void ctrlLoginScreen1_OnLogin(string Username, string Password)
        {
            if (Username == null)
            {
                this.Close();
            }
            clsDVLD_Business clsDVLD_Business1 = clsDVLD_Business.FindUser(Username, Password);
            //clsDVLD_Business1.FindUser(Username, Password);
            if (clsDVLD_Business1 != null)
            {
                if (clsDVLD_Business1.CurrentUserInfo.IsActive == false)
                {
                    MessageBox.Show("User is not active");
                    return;
                }
            }
            else
            {
                MessageBox.Show("User not found","",MessageBoxButtons.OK,MessageBoxIcon.Error);
                return;
            }
            frmMain frm = new frmMain(clsDVLD_Business1.CurrentUserInfo);
            
            frm.ShowDialog();
        }

        private void frmLoginScreen_Load(object sender, EventArgs e)
        {
            ctrlLoginScreen1.Username = "user4";
            ctrlLoginScreen1.Password = "1234";
        }
    }
}
