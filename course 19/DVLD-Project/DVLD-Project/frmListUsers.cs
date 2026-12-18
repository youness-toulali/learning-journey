using DVLD_Business;
using DVLD_Project.Controls;
using System;
using System.Windows.Forms;

namespace DVLD_Project
{
    public partial class frmListUsers : Form
    {
        public frmListUsers()
        {
            InitializeComponent();
        }

        private void dgvUsers_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void frmListUsers_Load(object sender, EventArgs e)
        {
            dgvUsers.DataSource = clsDVLD_Business.GetAllUsers();
        }
        private int _ShowPersonInfoAndGetPersonID()
        {
            //frmListPeople frmListPeople = new frmListPeople();
            //frmListPeople.ShowDialog();
            if (dgvUsers.CurrentRow == null)
            {
                return -1;
            }
            int PersonID = (int)dgvUsers.CurrentRow.Cells[1].Value;
            frmPersonInfo frm = new frmPersonInfo(PersonID);
            frm.ShowDialog();
            return PersonID;
        }
        private void _ShowPersonInfo()
        {
            if (dgvUsers.CurrentRow == null)
            {
                return;
            }
            int PersonID = (int)dgvUsers.CurrentRow.Cells[1].Value;
            frmPersonInfo frm = new frmPersonInfo(PersonID);
            frm.ShowDialog();
        }

        private void dgvUsers_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            _ShowPersonInfo();
        }

        private void dgvUsers_CellDoubleClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            _ShowPersonInfo();
        }

        private void PersonInfoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            _ShowPersonInfo();
        }

        private void FromPeopleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int PersonID = _ShowPersonInfoAndGetPersonID();

        }
    }
}
