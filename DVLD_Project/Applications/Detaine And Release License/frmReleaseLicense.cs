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

namespace DVLD_Project.Applications.DetaineAndReleaseLicense
{
    public partial class frmReleaseLicense : Form
    {
        clsDetainedLicense _DetainedLicense;
        int _ApplicationID = -1;
        int LicenseID = -1;
        public frmReleaseLicense()
        {
            InitializeComponent();
        }

        public frmReleaseLicense(int LicenseID)
        {
            InitializeComponent();
            this.LicenseID = LicenseID;
            ctrlLicenseInfoWithFilter1.LodeLicenseInfo(LicenseID);
            
        }

        private void frmReleaseDetainedLicense_Load(object sender, EventArgs e)
        {
            if (LicenseID == -1)
            {
                btnRelease.Enabled = false;
                lblShowNewLicense.Enabled = false;
            }
           
        }

        // يُستدعى عندما يختار المستخدم رخصة في الكنترول
        private void ctrlLicenseInfoWithFilter1_OnLicenseSelected(int LicenseID)
        {
            _DetainedLicense = null;
            btnRelease.Enabled = false;

            if (LicenseID == -1 || ctrlLicenseInfoWithFilter1.LicenseInfo == null)
                return;

            if (!clsDetainedLicense.IsLicenseDetained(LicenseID))
            {
                AppMessageBox.Show("This license is not detained.", "Attention", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            _DetainedLicense = clsDetainedLicense.FindByLicenseID(LicenseID);
            if (_DetainedLicense == null)
                return;

            decimal ApplicationFees = Convert.ToDecimal(clsApplicationTypes._FindApplicationTypesByID(
                (int)clsApplication.enApplicationType.ReleaseDetainedDrivingLicsense).ApplicationFees);

            lblDetaineID.Text = _DetainedLicense.DetainID.ToString();
            lblLicenseID.Text = _DetainedLicense.LicenseID.ToString();
            lblDetaineDate.Text = _DetainedLicense.DetainDate.ToShortDateString();
            lblCreatedBy.Text = _DetainedLicense.CreatedByUserInfo.UserName;
            lblFineFees.Text = _DetainedLicense.FineFees.ToString("0.##");
            lblApplicationFees.Text = ApplicationFees.ToString("0.##");
            lblTotalFees.Text = (_DetainedLicense.FineFees + ApplicationFees).ToString("0.##");

            btnRelease.Enabled = true;
        }



        private void btnRelease_Click(object sender, EventArgs e)
        {
            if (_DetainedLicense == null)
            {
                AppMessageBox.Show("No detained license is selected.", "Attention", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (AppMessageBox.Show("Are you sure you want to release this license?", "Please confirm",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            if (!clsDetainedLicense.ReleaseDetainedLicense(_DetainedLicense.LicenseID, ref _ApplicationID))
            {
                AppMessageBox.Show("The license could not be released. Please try again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            AppMessageBox.Show("The detained license was released successfully.", "License Released", MessageBoxButtons.OK, MessageBoxIcon.Information);

            lblApplicationID.Text = _ApplicationID.ToString();

            btnRelease.Enabled = false;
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
            frmLicenseInfo frm = new frmLicenseInfo(_DetainedLicense.LicenseID);
            frm.ShowDialog();
        }
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmReleaseLicense_Load(object sender, EventArgs e)
        {

        }
    }
}

