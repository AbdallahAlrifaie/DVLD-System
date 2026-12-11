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
    public partial class frmReplacmentForLostOrDamagedLicenses : Form
    {
        

        int NewLicenseID = -1;
        clsLicense objNewLicnese;
        clsLicense objOldLicense;



        public frmReplacmentForLostOrDamagedLicenses()
        {
            InitializeComponent();
        }


        //public bool IsLicenseExpired()
        //{
        //    objOldLicense = clsLicense.FindByLicenseID(ctrlLicenseInfoWithFilter1._LicenseId);
        //    if (objOldLicense != null)
        //    {
        //        if (objOldLicense.ExpirationDate < DateTime.Now && objOldLicense.IsActive == true)
        //            return true;
        //        else
        //            return false;
        //    }
        //    return false;



        //}

        
        public int HandelRepalecmentForDamagedOrLost()
        {
            int result = -1;
            if(rbDamagedLicence.Checked==true)
                return result = objOldLicense._ReplacmentForDamagedLocalDrivingLicense();
            else 
                return result = objOldLicense._ReplacmentForLostLocalDrivingLicense();

        }

        private void rbDamagedLicence_CheckedChanged(object sender, EventArgs e)
        {
            lblTitel.Text = "Replacement For Damaged License";
        }
        private void rbLostLicense_CheckedChanged(object sender, EventArgs e)
        {
            lblTitel.Text = "Replacement For Lost License";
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
            
            lblApplicationFees.Text = objNewLicnese.ApplicationInfo.ApplicationTypesInfo.ApplicationFees.ToString();
            
            lblOldLicenseID.Text = objOldLicense.LicenseID.ToString();
            lblCreatedBy.Text = clsGlobal.CurrentUser.UserName;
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

            objOldLicense = clsLicense.FindByLicenseID(ctrlLicenseInfoWithFilter1._LicenseId);
            if (objOldLicense == null)
            {
                
                return;
            }





            NewLicenseID = HandelRepalecmentForDamagedOrLost();
            if (NewLicenseID == -1)
            {
                AppMessageBox.Show("The license could not be issued. Please try again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }



            objNewLicnese = clsLicense.FindByLicenseID(NewLicenseID);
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
                groupBox1.Enabled=false;
                
            }

        }


        private void lblShowNewLicense_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmLicenseInfo frm = new frmLicenseInfo(objNewLicnese.LicenseID);
            frm.ShowDialog();
        }
    }
}
