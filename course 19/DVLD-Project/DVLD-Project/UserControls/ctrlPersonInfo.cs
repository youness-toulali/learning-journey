using DVLD_Business;
using DVLD_Project.Properties;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_Project.Controls
{
    public partial class ctrlPersonInfo : UserControl
    {
        public ctrlPersonInfo()
        {
            InitializeComponent();
        }
        public void SetPersonInfo(int personID)
        {
            clsDVLD_Business PersonInfo = clsDVLD_Business.FindPerson(personID);
            if (PersonInfo == null)
            {
                return;
            }
            stPerson_Business ptrPersonInfo = PersonInfo.CurrentPersonInfo;
            lblPersonID.Text = personID.ToString();
            lblNationalNo.Text = ptrPersonInfo.NationalNo;
            lblFullName.Text = ptrPersonInfo.FirtsName + " " + ptrPersonInfo.SecondName + " " + ptrPersonInfo.ThirdName + " " + ptrPersonInfo.ThirdName + " " + ptrPersonInfo.LastName;
            lblGendor.Text = ptrPersonInfo.Gendor == 1 ? "Female" : "Male";
            lblBithDate.Text = ptrPersonInfo.DateOfBirth.ToString();
            lblAddress.Text = ptrPersonInfo.Address;
            lblPhone.Text = ptrPersonInfo.Phone;
            lblEmail.Text = ptrPersonInfo.Email;
            lblNationalCountryID.Text = ptrPersonInfo.NationalityCountryID.ToString();
            if (!string.IsNullOrEmpty(ptrPersonInfo.ImagePath))
            {
                if (File.Exists(ptrPersonInfo.ImagePath))
                {
                    pbImagePath.Load(ptrPersonInfo.ImagePath);
                    //return;
                }

            }
            //pbImagePath.Image = Resources.icons8_user_96;
        }
        private void ctrlPersonInfo_Load(object sender, EventArgs e)
        {

        }

        private void lblGendor_Click(object sender, EventArgs e)
        {

        }
    }
}
