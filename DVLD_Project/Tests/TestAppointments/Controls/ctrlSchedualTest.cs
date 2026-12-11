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
using DVLD_Project.Applications.LocalDrivingLicenseApplication.Controls;
using DVLD_Project.People.Controls;
using DVLD_Project.Properties;

namespace DVLD_Project.TestAppointments.Controls
{
    public partial class ctrlSchedualTest : UserControl
    {

        enum enMode { AddNew = 0, Update = 1 }
        enMode Mode = enMode.AddNew;

        enum enCreationMode { FirstAppointment = 0, ReTackAppointment = 1 }
        enCreationMode CreationMode = enCreationMode.FirstAppointment;

        int TestAppointmentID = -1;
        clsTestAppointment objTestAppointment;
        int LocalDrivingLicenseApplicationID = -1;
        clsLocalDrivingLicenseApplication objLocalDrivingLicenseApplication;
        

        private clsTestTypes.enTestType _TestTypeID;
        public clsTestTypes.enTestType TestTypeID {  
            get { return _TestTypeID; } 
        
            set { _TestTypeID = value;
                

                switch (_TestTypeID)
                {
                    case clsTestTypes.enTestType.VisionTest:
                        this.Text = "Vision Test";
                        pictureBox1.Image = Resources.Vision_512;
                        break;

                    case clsTestTypes.enTestType.StreetTest:
                        this.Text = "Street Test";
                        pictureBox1.Image = Resources.driving_test_512;
                        break;

                    case clsTestTypes.enTestType.WrittenTest:
                        this.Text = "Written Test";
                        pictureBox1.Image = Resources.Written_Test_512;
                        break;

                    default:
                        break;


                  
                }

            }
        }

        public ctrlSchedualTest()
        {
            InitializeComponent();
            
        }


        private bool _LoadTestAppointmentData()
        {
            objTestAppointment = clsTestAppointment.Find(TestAppointmentID);

            if (objTestAppointment == null)
            {
                AppMessageBox.Show("No appointment was found with ID " + TestAppointmentID
                    ,"Error",MessageBoxButtons.OK, MessageBoxIcon.Error );
                btnSave.Enabled = false;
                return false;
            }

            lblFees.Text=objTestAppointment.PaidFees.ToString();

            if(DateTime.Compare(DateTime.Now,objTestAppointment.AppointmentDate) <0 )
                dateTimePicker1.MinDate=DateTime.Now;
            else
                dateTimePicker1.MinDate=objTestAppointment.AppointmentDate;

            dateTimePicker1.Value= objTestAppointment.AppointmentDate;



            if (objTestAppointment.RetakeTestApplicationID == -1)
            {
                lblRetackAppFees.Text = "0";
                lblRetackTestApplicationID.Text = "N/A";
                groupBox2.Enabled = false;
            }
            else
            {
                lblRetackAppFees.Text =((float)objTestAppointment.RetakeTestApplicationInfo.PaidFees).ToString();
                groupBox2.Enabled = true;
                lblTitel.Text = "Schedule Retake Test";
                lblRetackTestApplicationID.Text = objTestAppointment.RetakeTestApplicationID.ToString();

            }

            return true;


        }
        private bool _HandelActiveTestAppointmentConstraint()
        {
            if (Mode == enMode.AddNew && clsLocalDrivingLicenseApplication._IsThereAnActiveScheduledTest(LocalDrivingLicenseApplicationID, (int)_TestTypeID))
            {
                //AppMessageBox.Show("This person already has an active appointment for this test.", "Attention",MessageBoxButtons.OK,MessageBoxIcon.Error);
                lblUserMessage.Visible = true;
                lblUserMessage.Text = "This person already has an active appointment for this test.";
                btnSave.Enabled = false;
                dateTimePicker1.Enabled = false;
                return false;
                
            }
            return true;
        }
        private bool _HandelAppointmentLockedConstraint()
        {
            if (objTestAppointment.IsLocked)
            {
                lblUserMessage.Visible = true;
                lblUserMessage.Text = "This person has already passed this test.";
                btnSave.Enabled = false;
                dateTimePicker1.Enabled = false;
                return false;
            }
            else
                lblUserMessage.Visible= false;

            return true;
        }
        private bool _HandelPreviousTestConstraint()
        {
            switch (_TestTypeID)
            {

                case clsTestTypes.enTestType.VisionTest:
                    lblUserMessage.Visible=false;
                    return false;



                case clsTestTypes.enTestType.WrittenTest:

                    if (!objLocalDrivingLicenseApplication._DosePassTestType((int)clsTestTypes.enTestType.VisionTest))
                    {
                        lblUserMessage.Text = "Cannot schedule: the vision test must be passed first.";
                        lblUserMessage.Visible=true;
                        btnSave.Enabled=false;
                        dateTimePicker1.Enabled=false;
                        return false;
                    }
                    else
                    {
                        lblUserMessage.Visible = false;
                        btnSave.Enabled = true;
                        dateTimePicker1.Enabled=true;
                       
                    }

                    return true;


                case clsTestTypes.enTestType.StreetTest:

                    if (!objLocalDrivingLicenseApplication._DosePassTestType((int)clsTestTypes.enTestType.WrittenTest))
                    {
                        lblUserMessage.Text = "Cannot schedule: the written test must be passed first.";
                        lblUserMessage.Visible = true;
                        btnSave.Enabled = false;
                        dateTimePicker1.Enabled = false;
                        return false;
                    }
                    else
                    {
                        lblUserMessage.Visible = false;
                        btnSave.Enabled = true;
                        dateTimePicker1.Enabled = true;

                    }

                    return true;
            }

            return true;
        }
        private bool _HandelRetakeTestApplication()
        {
            if (Mode == enMode.AddNew && CreationMode == enCreationMode.ReTackAppointment)
            {
                clsApplication application = new clsApplication();

                application.ApplicantPersonID = objLocalDrivingLicenseApplication.ApplicantPersonID;
                application.ApplicationDate = DateTime.Now;
                application.ApplicationTypeID = clsApplication.enApplicationType.RetakeTest;
                application.ApplicationStatus=clsApplication.enApplicationStatus.Completed;
                application.LastStatusDate = DateTime.Now;
                application.PaidFees =Convert.ToDecimal( clsApplicationTypes._FindApplicationTypesByID((int)clsApplication.enApplicationType.RetakeTest).ApplicationFees);
                application.CreatedByUserID=clsGlobal.CurrentUser.UserID;

                if (!application._Save())
                {
                    objTestAppointment.RetakeTestApplicationID = -1;
                    AppMessageBox.Show("The application could not be created. Please try again.","Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }

                objTestAppointment.RetakeTestApplicationID = application.ApplicationID;
            }
            return true;
        }





        public void LodeInfo(int LocalDrivingLicenseApplicationID, int TestAppointmentID)
        {
            if (TestAppointmentID==-1)
                Mode=enMode.AddNew;
            else
                Mode = enMode.Update;

             this.TestAppointmentID = TestAppointmentID;
             this.LocalDrivingLicenseApplicationID= LocalDrivingLicenseApplicationID;
            this.objLocalDrivingLicenseApplication = clsLocalDrivingLicenseApplication.FindByLocalDrivingLicenseAppID(LocalDrivingLicenseApplicationID);

            if (objLocalDrivingLicenseApplication == null)
            {
                AppMessageBox.Show("No local driving license application ID was provided.","check",MessageBoxButtons.OK, MessageBoxIcon.Error);
                btnSave.Enabled = false;
                return;
            }



            if(objLocalDrivingLicenseApplication._DoseAttendTestType(_TestTypeID))
                CreationMode=enCreationMode.ReTackAppointment;
            else
                CreationMode = enCreationMode.FirstAppointment;



            if (CreationMode== enCreationMode.ReTackAppointment)
            {
                lblRetackAppFees.Text = clsApplicationTypes._FindApplicationTypesByID((int)clsApplication.enApplicationType.RetakeTest).ApplicationFees.ToString();
                groupBox2.Enabled = true;
                lblTitel.Text = "Schedule Retake Test";
                lblRetackTestApplicationID.Text = "0";
            }
            else
            {
                groupBox2.Enabled = false;
                lblRetackAppFees.Text = "0";
                lblTitel.Text = "Schedule Test";
                lblRetackTestApplicationID.Text = "N/A";
            }


            lblD_L_ApplicationID.Text=objLocalDrivingLicenseApplication.LocalDrivingLicenseApplicationID.ToString();
            lbllicenseClass.Text=objLocalDrivingLicenseApplication.licenseClassInfo.ClassName.ToString();
            lblTrial.Text = clsLocalDrivingLicenseApplication._TotalTrialsPerTest(objLocalDrivingLicenseApplication.LocalDrivingLicenseApplicationID,(int)_TestTypeID).ToString();
            lblName.Text=objLocalDrivingLicenseApplication.FullName.ToString();


            if (Mode == enMode.AddNew)
            {
                lblFees.Text = clsTestTypes._FindTestTypesByID(_TestTypeID).TestTypeFees.ToString();
                dateTimePicker1.MinDate = DateTime.Now;
                lblRetackTestApplicationID.Text = "N/A";

                objTestAppointment = new clsTestAppointment();
            }

            else
            {
                if (!_LoadTestAppointmentData())
                   return;
            }

            lblTotalFees.Text = ((Convert.ToSingle(lblFees.Text)) + (Convert.ToSingle(lblRetackAppFees.Text))).ToString();


            if (!_HandelActiveTestAppointmentConstraint())
                return;

            if (!_HandelAppointmentLockedConstraint())
                return;

            if (!_HandelPreviousTestConstraint())
                return;






        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!_HandelRetakeTestApplication())
                return;


            objTestAppointment.TestTypeID=_TestTypeID;
            objTestAppointment.LocalDrivingLicenseApplicationID = objLocalDrivingLicenseApplication.LocalDrivingLicenseApplicationID;
            objTestAppointment.AppointmentDate = dateTimePicker1.Value;
            objTestAppointment.PaidFees=Convert.ToSingle( lblFees.Text);
            objTestAppointment.CreatedByUserID=clsGlobal.CurrentUser.UserID;

            if (objTestAppointment.Save())
            {
                Mode = enMode.Update;
                AppMessageBox.Show("Data saved successfully.", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);

            }
            else
                AppMessageBox.Show("The data could not be saved. Please try again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);



        }

      
    }
}
