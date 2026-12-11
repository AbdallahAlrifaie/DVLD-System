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

namespace DVLD_Project.License
{
    public partial class ctrlLicenseInfo : UserControl
    {

        int LocalDrivingID=-1;
        clsLocalDrivingLicenseApplication objLocalDiriving;
        clsLicense objLicense;
        int LicenseID = -1;
        clsDriver objDriver;
        public ctrlLicenseInfo()
        {
            InitializeComponent();
        }

        public int _LicenseID
        {
            get { return this.LicenseID; }
        }

        public clsLicense objLicenseInfo
        {
            get { return objLicense; }
        }


        private void FillCardWithData()
        {
            lbllicenseClass.Text = objLocalDiriving.licenseClassInfo.ClassName;
            lblName.Text = objLocalDiriving.FullName;
            lblLicenseID.Text = objLicense.LicenseID.ToString();
            lblNathionalNo.Text = objLocalDiriving.PersonInfo.NationalNo;
            lblDateOfBarth.Text = objLocalDiriving.PersonInfo.DateOfBirth.ToString();

            if (objLocalDiriving.PersonInfo.Gendor == 1)
                lblGendor.Text = "Male";
            else
                lblGendor.Text = "Female";

            lblIssueDate.Text = objLicense.IssueDate.ToString();
            lblExpirationDate.Text = objLicense.ExpirationDate.ToString();
            lblIssueReasune.Text = clsLicense.enIssueReason.FirstTime.ToString();
            lblNotes.Text = objLicense.Notes;

            if (objLicense.IsActive == true)
                lblisActive.Text = "Yes";
            else
                lblisActive.Text = "No";

            if(clsDetainedLicense.IsLicenseDetained(objLicense.LicenseID))
                lblIsDetaind.Text = "Yes";
            else
                lblIsDetaind.Text = "No";

            lblDeriverID.Text = objDriver.DriverID.ToString();





            LodeImageInfo();
        }
        private void FillCardWithLicenseData()
        {
            lbllicenseClass.Text =clsLicenseClass._FindById(objLicense.LicenseClass).ClassName.ToString();
            lblName.Text = objLicense.ApplicationInfo.FullName;
            lblLicenseID.Text = objLicense.LicenseID.ToString();
            lblNathionalNo.Text = objLicense.DriverInfo.PersonInfo.NationalNo.ToString();
            lblDateOfBarth.Text = objLicense.DriverInfo.PersonInfo.DateOfBirth.ToString();

            if (objLicense.DriverInfo.PersonInfo.Gendor == 1)
                lblGendor.Text = "Male";
            else
                lblGendor.Text = "Female";

            lblIssueDate.Text = objLicense.IssueDate.ToShortDateString().ToString();
            lblExpirationDate.Text = objLicense.ExpirationDate.ToShortDateString().ToString();
            lblIssueReasune.Text = objLicense.IssueReason.ToString();
            lblNotes.Text = objLicense.Notes;

            if (objLicense.IsActive == true)
                lblisActive.Text = "Yes";
            else
                lblisActive.Text = "No";

            if (clsDetainedLicense.IsLicenseDetained(objLicense.LicenseID))
                lblIsDetaind.Text = "Yes";
            else
                lblIsDetaind.Text = "No";

            lblDeriverID.Text = objLicense.DriverInfo.DriverID.ToString();





            LodeImageInfo();
        }
        private void LodeImageInfo()
        {
            string Image = objLicense.DriverInfo.PersonInfo.ImagePath;
            if (Image != "")

                if (File.Exists(Image))
                {
                    pbPersonImage.ImageLocation = Image;
                }
                else
                    AppMessageBox.Show("The image file could not be found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);



            if (objLicense.DriverInfo.PersonInfo.Gendor == 1)
                pbPersonImage.Image = Properties.Resources.Male_512;
            else if (objLicense.DriverInfo.PersonInfo.Gendor == 0)
                pbPersonImage.Image = Properties.Resources.Female_512;

        }

        public void LodeLicenseInfoWithLicenseID(int LicenseID)
        {
            objLicense = clsLicense.FindByLicenseID(LicenseID);
            

            if (objLicense == null)
            {
                AppMessageBox.Show("No license information was found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            else


                FillCardWithLicenseData();

        }
        public void LodeLicenseInfoWithLocalAppID(int LocalDrivingID)
        {
            objLocalDiriving = clsLocalDrivingLicenseApplication.FindByLocalDrivingLicenseAppID(LocalDrivingID);
            objLicense = clsLicense.FindByApplicationID(objLocalDiriving.ApplicationID);
            objDriver=clsDriver.FindByPersonID(objLocalDiriving.ApplicantPersonID);


            if (objLocalDiriving == null)
            {
                AppMessageBox.Show("No local driving license information was found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            else
                

            FillCardWithData();

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void ctrlLicenseInfo_Load(object sender, EventArgs e)
        {

        }
    }
}
