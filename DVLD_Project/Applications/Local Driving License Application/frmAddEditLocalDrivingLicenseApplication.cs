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

namespace DVLD_Project.Applications.LocalDrivingLicenseApplication
{
    public partial class frmAddEditLocalDrivingLicenseApplication : Form
    {

        enum enMode { AddNew = 0, Update = 1 }
        enMode Mode = enMode.AddNew;

        int LocalDrivingLicenseApplicationID = -1;
        int LicenseClassID = -1;
        clsLocalDrivingLicenseApplication obj;

        public frmAddEditLocalDrivingLicenseApplication()
        {
            this.AutoValidate = AutoValidate.EnableAllowFocusChange;
            InitializeComponent();
            Mode = enMode.AddNew;
        }

        public frmAddEditLocalDrivingLicenseApplication(int LocalDrivingLicenseApplicationID)
        {
            this.AutoValidate = AutoValidate.EnableAllowFocusChange;
            InitializeComponent();
            this.LocalDrivingLicenseApplicationID = LocalDrivingLicenseApplicationID;
            Mode = enMode.Update;
        }


        public void FillComboBox()
        {
            cbLicenseClass.DisplayMember = "ClassName";
            cbLicenseClass.ValueMember = "LicenseClassID";
            cbLicenseClass.DataSource = clsLicenseClass._GetClassName();
        }
        public void HandelFeeses()
        {
            
            switch (cbLicenseClass.SelectedIndex)
            {
                case 0:
                    lblApplicationFees.Text = 15.ToString();
                    break;

                case 1:
                    lblApplicationFees.Text = 30.ToString();
                    break;

                case 2:
                    lblApplicationFees.Text = 20.ToString();
                    break;

                case 3:
                    lblApplicationFees.Text = 200.ToString();
                    break;

                case 4:
                    lblApplicationFees.Text = 50.ToString();
                    break;

                case 5:
                    lblApplicationFees.Text = 250.ToString();
                    break;

                case 6:
                    lblApplicationFees.Text = 300.ToString();
                    break;
            }
        }
        public void DefulteData()
        {
            lblApplicationDate.Text = DateTime.Now.ToString();
            FillComboBox();
            if (cbLicenseClass.Items.Count > 0)
                cbLicenseClass.SelectedIndex = 0;
            lblCreatedBy.Text = clsGlobal.CurrentUser.UserName;    
            HandelFeeses();
        }


        public void LodeData()
        {
            tabPage2.Enabled = false;

            if (Mode == enMode.AddNew)
            {
                lblTitel.Text = "Add New Local Driving License Application";
                this.Text = "Add New Local Driving License Application";
                obj = new clsLocalDrivingLicenseApplication();
                DefulteData();
                return;
            }
            else
            {
                obj = clsLocalDrivingLicenseApplication.FindByLocalDrivingLicenseAppID(LocalDrivingLicenseApplicationID);
                lblTitel.Text = "Edit Local Driving License Application";
                this.Text = "Edit Local Driving License Application";
                btnSave.Enabled = true;
                tabPage2.Enabled = true;

                if (obj == null)
                {
                    AppMessageBox.Show("No local driving license application was found with ID " + obj.LocalDrivingLicenseApplicationID, "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    this.Close();
                    return;
                }
                ctrlPersonCardWithFilter1.FilterEnabel = false;
                ctrlPersonCardWithFilter1.LodePersonInfo(obj.ApplicantPersonID);


                lblD_L_ApplicationID.Text = obj.LocalDrivingLicenseApplicationID.ToString();
                lblCreatedBy.Text=clsGlobal.CurrentUser.UserName.ToString();
                lblApplicationDate.Text=obj.ApplicationDate.ToString();
                FillComboBox();
                cbLicenseClass.SelectedValue = obj.LicenseClassID;
                HandelFeeses();

            }

        }
        private void frmAddEditLocalDrivingLicenseApplication_Load(object sender, EventArgs e)
        {
            LodeData();
        }





        private void btnNext_Click(object sender, EventArgs e)
        {
            if (Mode == enMode.Update)
            {
                btnSave.Enabled = true;
                tabPage2.Enabled = true;
                tabControl1.SelectedTab = tabPage2;
                return;
            }


            if (ctrlPersonCardWithFilter1.PersonID != -1)
            {
                
                
                    btnSave.Enabled = true;
                    tabPage2.Enabled = true;
                    tabControl1.SelectedTab = tabPage2;
                    ctrlPersonCardWithFilter1.FilterEnabel = false;

                
            }
            else
            {
                AppMessageBox.Show("Please select a person first.", "Select a Person", MessageBoxButtons.OK, MessageBoxIcon.Information);

            }




        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (ctrlPersonCardWithFilter1.PersonID == null)
                return;

            LicenseClassID = (int)cbLicenseClass.SelectedValue;

            //Check Active application for license.
            int ActiveApplication = clsApplication._GetActiveApplicationIDForLicenseClass(ctrlPersonCardWithFilter1.PersonID, clsApplication.enApplicationType.NewLocalDrivingLicenseService, LicenseClassID);
            if (ActiveApplication != -1)
            {
                AppMessageBox.Show($"This person already has an active application for this license class. " + 
                    $"Application ID: {clsApplication._GetActiveApplicationID(ctrlPersonCardWithFilter1.PersonID, clsApplication.enApplicationType.NewLocalDrivingLicenseService)}. Please choose a different license class.",
                    "Application Exists", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            //check if have same license in license database.
            if (clsLicense._IsLicenseExistByPersonId(ctrlPersonCardWithFilter1.PersonID, LicenseClassID))
            {
                AppMessageBox.Show("This person already holds this license class. Please choose a different license class.",
                    "Application Exists", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }



            obj.LicenseClassID = LicenseClassID;
            obj.ApplicantPersonID = ctrlPersonCardWithFilter1.PersonID;
            obj.ApplicationDate= Convert.ToDateTime(lblApplicationDate.Text);
            obj.ApplicationTypeID = clsApplication.enApplicationType.NewLocalDrivingLicenseService;
            obj.ApplicationStatus = clsApplication.enApplicationStatus.New;
            obj.LastStatusDate= Convert.ToDateTime(lblApplicationDate.Text);
            obj.PaidFees=Convert.ToDecimal( lblApplicationFees.Text);
            obj.CreatedByUserID=clsGlobal.CurrentUser.UserID;


            if (obj.Save())
            {
                AppMessageBox.Show("Data saved successfully.", "Save", MessageBoxButtons.OK, MessageBoxIcon.Information);

                lblD_L_ApplicationID.Text = obj.LocalDrivingLicenseApplicationID.ToString();
                Mode = enMode.Update;
                lblTitel.Text = "Edit Local Driving License Application";
                this.Text = "Edit Local Driving License Application";
                ctrlPersonCardWithFilter1.FilterEnabel = false;

                
                // إرسال الـ ID بعد نجاح الحفظ
                //DataBack?.Invoke(this, Person.PersonID);
            }
            else
            {
                AppMessageBox.Show("The data could not be saved. Please try again.", "Save", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }


        private void cbLicenseClass_SelectedIndexChanged(object sender, EventArgs e)
        {
            HandelFeeses();
        }





    }
}
