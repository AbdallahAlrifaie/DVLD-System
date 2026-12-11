using DVLD_BuisnessLayer;
using DVLD_Project.People.Controls;
using DVLD_Project.Properties;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_Project.Tests
{
    public partial class frmTackTests : Form
    {
        enum enMode { FirstTest = 0, AnotherTest = 1 }
        enMode Mode = enMode.FirstTest;

        
        int TestAppointmentID=-1;

        clsTests objTest;
        clsTestAppointment objAppointment;

        clsTestTypes.enTestType TestType;

        public frmTackTests(int TestAppointmentID, clsTestTypes.enTestType TestType)
        {
            InitializeComponent();
            this.TestAppointmentID = TestAppointmentID;
            this.TestType = TestType;
        }


        public void HandelImage()
        {
            switch (TestType)
            {
                case clsTestTypes.enTestType.VisionTest:
                    this.Text = "Vision Test";
                    groupBox1.Text = "Vision Test";
                    pictureBox1.Image = Resources.Vision_512;
                    break;

                case clsTestTypes.enTestType.StreetTest:
                    this.Text = "Street Test";
                    groupBox1.Text = "Street Test";
                    pictureBox1.Image = Resources.driving_test_512;
                    break;

                case clsTestTypes.enTestType.WrittenTest:
                    this.Text = "Written Test";
                    groupBox1.Text = "Written Test";
                    pictureBox1.Image = Resources.Written_Test_512;
                    break;

                default:
                    AppMessageBox.Show("Image not found", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    break;




            }
        }
        public void LodeData()
        {
            objAppointment = clsTestAppointment.Find(TestAppointmentID);

            if (objAppointment == null)
            {
                AppMessageBox.Show("Appointment not found","Attention",MessageBoxButtons.OK,MessageBoxIcon.Error);
                return;
            }

            lblD_L_ApplicationID.Text = objAppointment.LocalDrivingLicenseApplicationID.ToString();
            lbllicenseClass.Text = objAppointment.LocalDrivingLicenseApplicationinfo.licenseClassInfo.ClassName.ToString();
            lblTrial.Text = clsLocalDrivingLicenseApplication._TotalTrialsPerTest(objAppointment.LocalDrivingLicenseApplicationID, (int)TestType).ToString();
            lblName.Text = objAppointment.LocalDrivingLicenseApplicationinfo.FullName.ToString();
            lblDate.Text=objAppointment.AppointmentDate.ToString();
            lblFees.Text = clsTestTypes._FindTestTypesByID(TestType).TestTypeFees.ToString();


            if (Mode == enMode.FirstTest)
            {
                lblTestID.Text = "Not Taken Yet";
                objTest = new clsTests();
            }
            else
            {
                objTest = clsTests.FindByTestAppointmentID(TestAppointmentID);

                if (objTest == null)
                {
                    AppMessageBox.Show("Test not found", "Attention", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                lblTestID.Text = objTest.TestID.ToString();


            }


        }




        private void frmTackTests_Load(object sender, EventArgs e)
        {
            

            HandelImage();

            if (!clsTests._IsTestExistByTestAppointmentID(TestAppointmentID))
                Mode = enMode.FirstTest;
            else
                Mode = enMode.AnotherTest;



            LodeData();
        }



        private void btnSave_Click(object sender, EventArgs e)
        {

            if (Mode == enMode.AnotherTest)
                objTest.TestID = int.Parse(lblTestID.Text);

            objTest.TestAppointmentID = TestAppointmentID;

            if (rbPass.Checked)
                objTest.TestResult = true;
            else
                objTest.TestResult = false;

            objTest.Notes = txtNote.Text;
            objTest.CreatedByUserID = clsGlobal.CurrentUser.UserID;




            DialogResult Result = AppMessageBox.Show("Are you sure you want to save this operation?", "Please confirm", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning);
            if (Result == System.Windows.Forms.DialogResult.OK)
            {

                if (objTest.Save())
                {

                    objAppointment._UpdateLockedToTrue();
                    AppMessageBox.Show("Data saved successfully.", "Save", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close();
                }
                else
                {
                    AppMessageBox.Show("The data could not be saved. Please try again.", "Save", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

            }
        }
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }











    }
}
