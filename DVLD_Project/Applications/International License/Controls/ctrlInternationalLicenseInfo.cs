using DVLD_BuisnessLayer;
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

namespace DVLD_Project.Applications.International_License.Controls
{
    public partial class ctrlInternationalLicenseInfo : UserControl
    {


        clsInternationalLicense objInternationalLicense;
        int LicenseID = -1;
        

        public ctrlInternationalLicenseInfo()
        {
            InitializeComponent();
        }

        


        public int _LicenseID
        {
            get { return this.LicenseID; }
        }

        public clsInternationalLicense objLicenseInfo
        {
            get { return objInternationalLicense; }
        }



        private void LodeImageInfo()
        {
            string Image = objInternationalLicense.DriverInfo.PersonInfo.ImagePath;
            if (Image != "")

                if (File.Exists(Image))
                {
                    pbPersonImage.ImageLocation = Image;
                }
                else
                    AppMessageBox.Show("The image file could not be found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);



            if (objInternationalLicense.DriverInfo.PersonInfo.Gendor == 1)
                pbPersonImage.Image = Properties.Resources.Male_512;
            else if (objInternationalLicense.DriverInfo.PersonInfo.Gendor == 0)
                pbPersonImage.Image = Properties.Resources.Female_512;

        }

        private void FillCardWithData()
        {
            lblApplicationID.Text =objInternationalLicense.ApplicationInfo.ApplicationID.ToString();
            lblLocallicensID.Text =objInternationalLicense.IssuedUsingLocalLicenseID.ToString();
            lblName.Text = objInternationalLicense.ApplicationInfo.FullName;
            lblInternationallicenseID.Text = objInternationalLicense.InternationalLicenseID.ToString();
            lblNathionalNo.Text = objInternationalLicense.DriverInfo.PersonInfo.NationalNo;
            lblDateOfBarth.Text = objInternationalLicense.DriverInfo.PersonInfo.DateOfBirth.ToString();

            if (objInternationalLicense.DriverInfo.PersonInfo.Gendor == 1)
                lblGendor.Text = "Male";
            else
                lblGendor.Text = "Female";

            lblIssueDate.Text = objInternationalLicense.IssueDate.ToString();
            lblExpirationDate.Text = objInternationalLicense.ExpirationDate.ToString();
            

            if (objInternationalLicense.IsActive == true)
                lblisActive.Text = "Yes";
            else
                lblisActive.Text = "No";


            lblDeriverID.Text = objInternationalLicense.DriverInfo.DriverID.ToString();





            LodeImageInfo();
        }
        

        public void LodeLicenseInfoWithInternationalLicenseID(int InternationalLicenseID)
        {
            objInternationalLicense = clsInternationalLicense.Find(InternationalLicenseID);


            if (objInternationalLicense == null)
            {
                AppMessageBox.Show("No license information was found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            else


                FillCardWithData();

        }
        


    }
}
