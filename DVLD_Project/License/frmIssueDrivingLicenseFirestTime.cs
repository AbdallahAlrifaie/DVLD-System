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
    public partial class frmIssueDrivingLicenseFirestTime : Form
    {
        int LocalDrivingLicenseID = 1;

        clsLocalDrivingLicenseApplication objLocalDrivingLicense;
        clsLicense objLicense = new clsLicense();
        clsDriver objDriver = new clsDriver();

        public frmIssueDrivingLicenseFirestTime(int LocalDrivingLicenseID)
        {
            InitializeComponent();
            this.LocalDrivingLicenseID= LocalDrivingLicenseID;
        }




        private void frmIssueDrivingLicenseFirestTime_Load(object sender, EventArgs e)
        {
            ctrlLocalDrivingLicenseApplicationInfo1.LodeLocalDrivingLicenseAppInfo(LocalDrivingLicenseID);
        }



        private void btnSave_Click(object sender, EventArgs e)
        {
            objLocalDrivingLicense=clsLocalDrivingLicenseApplication.FindByLocalDrivingLicenseAppID(this.LocalDrivingLicenseID);


            DialogResult Result = AppMessageBox.Show("Are you sure you want to save this operation?", "Please confirm", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning);
            if (Result == System.Windows.Forms.DialogResult.OK)
            {
                if (!clsDriver._IsDriverExistByPersonId(objLocalDrivingLicense.ApplicantPersonID))
                {
                    objDriver.PersonID = objLocalDrivingLicense.ApplicantPersonID;
                    objDriver.CreatedByUserID = clsGlobal.CurrentUser.UserID;
                    objDriver.CreatedDate = DateTime.Now;

                    if (objDriver.Save())
                    {
                        objLicense.ApplicationID = objLocalDrivingLicense.ApplicationID;
                        objLicense.DriverID = objDriver.DriverID;
                        objLicense.LicenseClass = objLocalDrivingLicense.LicenseClassID;
                        objLicense.IssueDate = DateTime.Now;
                        //objLicense.ExpirationDate = DateTime.Now;
                        objLicense.ExpirationDate = DateTime.Now.AddYears(clsLicenseClass._FindById(objLocalDrivingLicense.LicenseClassID).DefaultValidityLength);
                        objLicense.Notes = txtNote.Text;
                        objLicense.PaidFees = (decimal)clsLicenseClass._FindById(objLocalDrivingLicense.LicenseClassID).ClassFees;
                        objLicense.IsActive = true;
                        objLicense.IssueReason = clsLicense.enIssueReason.FirstTime;
                        objLicense.CreatedByUserID = clsGlobal.CurrentUser.UserID;

                        if (objLicense.Save())
                        {
                            AppMessageBox.Show("Data saved successfully.", "Save", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            clsLocalDrivingLicenseApplication._SetStatusComplete(objLocalDrivingLicense.ApplicationID);
                            frmIssueDrivingLicenseFirestTime_Load(null, null);
                            btnIssue.Enabled = false;
                            
                        }
                        else
                        {
                            AppMessageBox.Show("The data could not be saved. Please try again.", "Save", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }


                    }
                    else
                    {
                        AppMessageBox.Show("The data could not be saved. Please try again.", "Save", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }



                }
                else
                {
                    

                    objLicense.ApplicationID = objLocalDrivingLicense.ApplicationID;
                    objLicense.DriverID = clsDriver.FindByPersonID(objLocalDrivingLicense.ApplicantPersonID).DriverID;
                    objLicense.LicenseClass = objLocalDrivingLicense.LicenseClassID;
                    objLicense.IssueDate = DateTime.Now;
                    //objLicense.ExpirationDate = DateTime.Now;
                    objLicense.ExpirationDate = DateTime.Now.AddYears(clsLicenseClass._FindById(objLocalDrivingLicense.LicenseClassID).DefaultValidityLength);
                    objLicense.Notes = txtNote.Text;
                    objLicense.PaidFees = (decimal)clsLicenseClass._FindById(objLocalDrivingLicense.LicenseClassID).ClassFees;
                    objLicense.IsActive = true;
                    objLicense.IssueReason = clsLicense.enIssueReason.FirstTime;
                    objLicense.CreatedByUserID = clsGlobal.CurrentUser.UserID;

                    if (objLicense.Save())
                    {
                        AppMessageBox.Show("Data saved successfully.", "Save", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        clsLocalDrivingLicenseApplication._SetStatusComplete(objLocalDrivingLicense.ApplicationID);
                        frmIssueDrivingLicenseFirestTime_Load(null, null);
                        btnIssue.Enabled = false;


                    }
                    else
                    {
                        AppMessageBox.Show("The data could not be saved. Please try again.", "Save", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }


                

            }
        }
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }



    }
}
