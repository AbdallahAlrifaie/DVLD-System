using DVLD_BuisnessLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_Project.License
{
    public partial class frmRenewLocalLicense : Form
    {


        int NewLicenseID = -1;
        clsLicense objNewLicnese;
        clsLicense objOldLicense;
        public frmRenewLocalLicense()
        {
            InitializeComponent();
        }

        
        public bool IsLicenseExpired()
        {
            objOldLicense=clsLicense.FindByLicenseID(ctrlLicenseInfoWithFilter1._LicenseId);
            if (objOldLicense != null)
            {
                if (objOldLicense.ExpirationDate < DateTime.Now && objOldLicense.IsActive==true)
                    return true;
                else
                    return false;
            }
            return false;
                

            
        }
        public bool IsActive()
        {
            objOldLicense = clsLicense.FindByLicenseID(ctrlLicenseInfoWithFilter1._LicenseId);
            if (objOldLicense != null)
            {
                if (objOldLicense.IsActive == true)
                    return true;
                else
                    return false;
            }
            return false;
        }
        private void FillCardWithData()
        {
            lblRenewedLicenseID.Text = objNewLicnese.LicenseID.ToString();
            lblRe_ApplicationID.Text = objNewLicnese.ApplicationInfo.ApplicationID.ToString();
            lblApplicationDate.Text = objNewLicnese.ApplicationInfo.ApplicationDate.ToString();
            lblIssueDate.Text = objNewLicnese.IssueDate.ToString();
            lblExpirationDate.Text = objNewLicnese.ExpirationDate.ToString();
            lblApplicationFees.Text = clsApplicationTypes._FindApplicationTypesByID((int)objNewLicnese.ApplicationInfo.ApplicationTypeID).ApplicationFees.ToString();
            lblLicenseFees.Text = clsLicenseClass._FindById(objNewLicnese.LicenseClass).ClassFees.ToString();
            txtNote.Text = objNewLicnese.Notes.ToString();
            lblOldLicenseID.Text = objOldLicense.LicenseID.ToString();
            lblCreatedBy.Text = clsGlobal.CurrentUser.UserName;
            lblTotalFees.Text = (int.Parse(lblLicenseFees.Text) + int.Parse(lblApplicationFees.Text)).ToString();
        }


        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnIssue_Click(object sender, EventArgs e)
        {
            if (ctrlLicenseInfoWithFilter1.LicenseInfo == null)
                AppMessageBox.Show("No license is selected. Please choose a license first.", "Attention", MessageBoxButtons.OK, MessageBoxIcon.Information);


            if (!IsActive())
            {
                AppMessageBox.Show("This license is not active.", "Attention", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
                
            }


            if (!IsLicenseExpired())
            {
                AppMessageBox.Show("This license has not expired yet.", "Attention", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            


            NewLicenseID = objOldLicense._RenewLocalDrivingLicense(txtNote.Text);

            if (NewLicenseID == -1)
            {
                AppMessageBox.Show("The license could not be issued. Please try again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
                


            objNewLicnese=clsLicense.FindByLicenseID(NewLicenseID);
            if (objNewLicnese == null)
            {
                AppMessageBox.Show("The new license could not be found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            else
            {
                AppMessageBox.Show("New license issued successfully.", "License Issued", MessageBoxButtons.OK, MessageBoxIcon.Information);
                FillCardWithData();
                btnIssue.Enabled = false;
                ctrlLicenseInfoWithFilter1.FilterEnabled = false;
                lblShowNewLicense.Enabled = true;
                txtNote.Enabled = false;
            }

        }




        private void ShowNewlicenseinformation_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmLicenseInfo frm =new frmLicenseInfo(objNewLicnese.LicenseID);
            frm.ShowDialog();
        }

        private void frmRenewLocalLicense_Load(object sender, EventArgs e)
        {
           
            
        }

        private void ctrlLicenseInfoWithFilter1_Load(object sender, EventArgs e)
        {

        }
    }
}
