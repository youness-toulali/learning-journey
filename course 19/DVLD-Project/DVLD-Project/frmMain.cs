using DVLD_Business;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_Project
{
    public partial class frmMain : Form
    {      
        private stUser_Business _UserInfo = new stUser_Business();
        public frmMain(stUser_Business UserInfo)
        {
            InitializeComponent();
            _UserInfo = UserInfo;
        }

        private void frmMain_Load(object sender, EventArgs e)
        {
            lblLoginUsername.Text = _UserInfo.UserName + " Logged in.";
        }

        private void menuListUsers_Click(object sender, EventArgs e)
        {
            //clsDVLD_Business
            //DataGrid dgUsers = new DataGrid();
            frmListUsers frm = new frmListUsers();
            frm.ShowDialog();
        }

        private void lblLoginUsername_Click(object sender, EventArgs e)
        {

        }

        private void listPeopleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmManagePeople frm = new frmManagePeople();
            frm.ShowDialog();
        }

        private void usersToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void peopleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmManagePeople frm = new frmManagePeople();
            frm.ShowDialog();
        }
    }
}
