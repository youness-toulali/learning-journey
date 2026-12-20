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

namespace DVLD_Project.UserControls
{
    public partial class ctrlAddOrEditPersonInfo : UserControl
    {
        public ctrlAddOrEditPersonInfo()
        {
            InitializeComponent();
        }

        private void ctrlAddOrEditPersonInfo_Load(object sender, EventArgs e)
        {

        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void tbNationalNo_Leave(object sender, EventArgs e)
        {
           
        }

        private void tbNationalNo_Validating(object sender, CancelEventArgs e)
        {
            string nationalNo = tbNationalNo.Text.Trim();
            if (string.IsNullOrWhiteSpace(nationalNo))
            {
                e.Cancel = true;
                errorProvider1.SetError(tbNationalNo, "National No is required");
                return;
            }
            if (clsDVLD_Business.isNationalNumberExist(nationalNo))
            {
                e.Cancel = true;
                errorProvider1.SetError(tbNationalNo, "National No already exists!");
                return;
            }
            errorProvider1.SetError(tbNationalNo, "");
        }
       
    }
}
