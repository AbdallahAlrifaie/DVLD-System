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
    public partial class frmDetainLicense : Form
    {
        int _DetainID = -1;
        clsLicense _License;
        public frmDetainLicense()
        {
            InitializeComponent();
        }

        private void frmDetainLicense_Load(object sender, EventArgs e)
        {
            lblDetaineDate.Text = DateTime.Now.ToShortDateString();
            lblCreatedBy.Text = clsGlobal.CurrentUser.UserName;

            lblShowNewLicense.Enabled = false;   // يفتح بعد الحجز
            txtFineFees.Focus();
        }

        private bool _ValidateInputs()
        {
            _License = ctrlLicenseInfoWithFilter1.LicenseInfo;

            if (_License == null)
            {
                AppMessageBox.Show("No license is selected. Please choose a license first.", "Attention", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return false;
            }

            if (_License.IsActive == false)
            {
                AppMessageBox.Show("This license is not active.", "Attention", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            if (clsDetainedLicense.IsLicenseDetained(_License.LicenseID))
            {
                AppMessageBox.Show("This license is already detained.", "Attention", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            if (!decimal.TryParse(txtFineFees.Text.Trim(), out decimal fees) || fees < 0)
            {
                AppMessageBox.Show("Please enter a valid fine amount.", "Attention", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtFineFees.Focus();
                return false;
            }

            return true;
        }

        private void btnDetain_Click(object sender, EventArgs e)
        {
            if (!_ValidateInputs())
                return;

            if (AppMessageBox.Show("Are you sure you want to detain this license?", "Please confirm",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            _DetainID = clsDetainedLicense.DetainLicense(_License.LicenseID, decimal.Parse(txtFineFees.Text.Trim()));

            if (_DetainID == -1)
            {
                AppMessageBox.Show("The license could not be detained. Please try again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            AppMessageBox.Show("License detained successfully. Detain ID: " + _DetainID, "License Detained", MessageBoxButtons.OK, MessageBoxIcon.Information);

            lblDetaineID.Text = _DetainID.ToString();
            lblLicenseID.Text = _License.LicenseID.ToString();

            btnDetain.Enabled = false;
            txtFineFees.Enabled = false;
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
            frmLicenseInfo frm = new frmLicenseInfo(_License.LicenseID);
            frm.ShowDialog();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

