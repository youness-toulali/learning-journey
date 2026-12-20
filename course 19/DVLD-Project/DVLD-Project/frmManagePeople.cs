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
    public partial class frmManagePeople : Form
    {
        public frmManagePeople()
        {
            InitializeComponent();
        }

        private void frmListPeople_Load(object sender, EventArgs e)
        {
            dgvPeople.DataSource = clsDVLD_Business.GetAllPeople();
            dgvPeople.ContextMenuStrip = cmsManagePeople;
        }

        private void btnCloseListPeople_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnAddNewPerson_ManagePeople_Click(object sender, EventArgs e)
        {
            frmAddOrUpdatePersonInfo frm = new frmAddOrUpdatePersonInfo();
            frm.ShowDialog();
        }
    }
}
