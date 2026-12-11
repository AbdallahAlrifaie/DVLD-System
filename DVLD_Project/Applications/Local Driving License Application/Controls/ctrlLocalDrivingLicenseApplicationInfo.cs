using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DVLD_BuisnessLayer;
using DVLD_Project.People;

namespace DVLD_Project.Applications.LocalDrivingLicenseApplication.Controls
{
    public partial class ctrlLocalDrivingLicenseApplicationInfo : UserControl
    {
        int LocalDrivingLicenseApplicationID = -1;
        clsLocalDrivingLicenseApplication obj;

        public ctrlLocalDrivingLicenseApplicationInfo()
        {
            InitializeComponent();
        }

        public int _LocalDrivingLicenseApplicationID
        {
            get { return LocalDrivingLicenseApplicationID; }
        }

        public clsLocalDrivingLicenseApplication LocalDrivingLicenseAppInfo
        {
            get { return obj; }
        }


        private void FillCardWithData()
        {
            int PassTest = 0;

            lblD_L_ApplicationID.Text = obj.LocalDrivingLicenseApplicationID.ToString();
            lblAppliedeforlicense.Text = clsLicenseClass._FindById(obj.LicenseClassID).ClassName;

            if (clsLocalDrivingLicenseApplication._DosePassTestType(obj.LocalDrivingLicenseApplicationID,
                (int)clsTestTypes.enTestType.VisionTest))
            {
                PassTest += 1;
            }
                    if (clsLocalDrivingLicenseApplication._DosePassTestType(obj.LocalDrivingLicenseApplicationID,
                    (int)clsTestTypes.enTestType.WrittenTest))
                    {
                        PassTest += 1;
                    }
                        if (clsLocalDrivingLicenseApplication._DosePassTestType(obj.LocalDrivingLicenseApplicationID,
                        (int)clsTestTypes.enTestType.StreetTest))
                        {
                            PassTest += 1;
                        }

                
            
            lblPassedTest.Text = $"3/{PassTest}";

            lblApplicationID.Text=obj.ApplicationID.ToString();
            lblStatus.Text=obj.ApplicationStatus.ToString();
            lblApplicationFees.Text= ((float)obj.PaidFees).ToString();
            lblType.Text=obj.ApplicationTypeID.ToString();
            lblApplicant.Text=obj.PersonFullName.ToString();
            lblApplicationDate.Text=obj.ApplicationDate.ToString();
            lbllblApplicationStatusDate.Text= obj.ApplicationDate.ToString();
            lblCreatedBy.Text=clsGlobal.CurrentUser.UserName;


        }


        public void LodeLocalDrivingLicenseAppInfo(int LocalDrivingLicenseApplicationID)
        {
            obj = clsLocalDrivingLicenseApplication.FindByLocalDrivingLicenseAppID(LocalDrivingLicenseApplicationID);

            if (obj == null)
            {
                AppMessageBox.Show("No local driving license application information was found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            else
                LocalDrivingLicenseApplicationID = obj.LocalDrivingLicenseApplicationID;
            

            FillCardWithData();

        }

        private void lblViewPersonInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmShowPersonInfo frm =new frmShowPersonInfo(obj.ApplicantPersonID);
            frm.ShowDialog();
        }

        private void ctrlLocalDrivingLicenseApplicationInfo_Load(object sender, EventArgs e)
        {

        }
    }
}
