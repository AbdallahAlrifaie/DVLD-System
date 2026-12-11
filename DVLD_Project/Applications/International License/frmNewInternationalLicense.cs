using DVLD_BuisnessLayer;
using DVLD_Project.License;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_Project.Applications.International_License
{
    public partial class frmNewInternationalLicense : Form
    {
        clsInternationalLicense objInternationalLicense;
        clsLicense objLocalLicense;
        
        public frmNewInternationalLicense()
        {
            InitializeComponent();
        }

        private void frmNewInternationalLicense_Load(object sender, EventArgs e)
        {
            btnIssue.Enabled = false;
            lblShowNewLicense.Enabled = false;
        }
        

        private void ctrlLicenseInfoWithFilter1_OnLicenseSelected(int LicenseID)
        {
            btnIssue.Enabled = false;
            objLocalLicense = ctrlLicenseInfoWithFilter1.LicenseInfo;

            if (LicenseID == -1 || objLocalLicense == null)
            {
                AppMessageBox.Show("Please enter a license ID.", "Attention", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (!objLocalLicense.IsActive)
            {
                AppMessageBox.Show("This license is not active.", "Attention", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (objLocalLicense.ExpirationDate < DateTime.Now)
            {
                AppMessageBox.Show("This license has expired.", "Attention", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (clsDetainedLicense.IsLicenseDetained(LicenseID))
            {
                AppMessageBox.Show("This license is currently detained.", "Attention", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (objLocalLicense.LicenseClass != 3)
            {
                AppMessageBox.Show("This license is not an ordinary driving license.", "Attention", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (clsInternationalLicense.GetActiveInternationalLicenseIDByDriverID(objLocalLicense.DriverID) != -1)
            {
                AppMessageBox.Show("This driver already has an active international license.", "Attention", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            decimal ApplicationFees = Convert.ToDecimal(clsApplicationTypes._FindApplicationTypesByID(
                (int)clsApplication.enApplicationType.NewInternationalLicense).ApplicationFees);

            lblCreatedBy.Text = clsGlobal.CurrentUser.UserName;
            lblApplicationFees.Text = ApplicationFees.ToString("0.##");
            lblIssueDate.Text = DateTime.Now.ToShortDateString();
            lblExpirationDate.Text = DateTime.Now.AddYears(1).ToShortDateString();

            btnIssue.Enabled = true;
        }

        private void btnIssue_Click(object sender, EventArgs e)
        {
            if (objLocalLicense == null)
                return;

            if (AppMessageBox.Show("Are you sure you want to issue this license?", "Please confirm",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            int NewID = clsInternationalLicense.IssueInternationalLicense(objLocalLicense);

            if (NewID == -1)
            {
                AppMessageBox.Show("The international license could not be issued. Please try again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            objInternationalLicense = clsInternationalLicense.Find(NewID);

            AppMessageBox.Show("International license issued successfully.", "Issue License", MessageBoxButtons.OK, MessageBoxIcon.Information);

            lbl_I_L_ApplicationID.Text = objInternationalLicense.ApplicationID.ToString();
            lblI_L_LicenseID.Text = objInternationalLicense.InternationalLicenseID.ToString();
            lblL_LicenseID.Text = objLocalLicense.LicenseID.ToString();
            lblApplicationDate.Text = objInternationalLicense.ApplicationInfo.ApplicationDate.ToShortDateString().ToString();

            btnIssue.Enabled = false;
            ctrlLicenseInfoWithFilter1.FilterEnabled = false;
            lblShowNewLicense.Enabled = true;
        }




        private void linkShowLicenseHistory_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            if (ctrlLicenseInfoWithFilter1.LicenseInfo == null)
                return;

            frmLicensesHistory frm = new frmLicensesHistory(ctrlLicenseInfoWithFilter1.LicenseInfo.DriverInfo.PersonID);
            frm.ShowDialog();
        }
        private void linkShowLicenseInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmInternationalLicenseInfo frm = new frmInternationalLicenseInfo(objInternationalLicense.InternationalLicenseID);
            frm.ShowDialog();
        }
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }


    }
}
