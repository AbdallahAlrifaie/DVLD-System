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

namespace DVLD_Project.TestAppointments
{
    public partial class frmScheduleTest : Form
    {


        enum enMode { AddNew = 0, Update = 1 }
        enMode Mode = enMode.AddNew;

        int TestAppointmentID = -1;
        int LocalDrivingLicenseApplicationID = -1;
        clsTestTypes.enTestType TestType;

        public frmScheduleTest(int testAppointmentID, int localDrivingLicenseApplicationID, clsTestTypes.enTestType TestType)
        {
            InitializeComponent();
            TestAppointmentID = testAppointmentID;
            LocalDrivingLicenseApplicationID = localDrivingLicenseApplicationID;
            this.TestType = TestType;
            Mode = enMode.Update;
        }

        public frmScheduleTest(int localDrivingLicenseApplicationID, clsTestTypes.enTestType TestType)
        {
            InitializeComponent();
            LocalDrivingLicenseApplicationID = localDrivingLicenseApplicationID;
            this.TestType= TestType;
            Mode = enMode.AddNew;
        }



        private void frmScheduleTest_Load(object sender, EventArgs e)
        {
            if (Mode == enMode.AddNew)
            {
                ctrlSchedualTest1.TestTypeID= TestType;
                ctrlSchedualTest1.LodeInfo(LocalDrivingLicenseApplicationID, TestAppointmentID);
            }
            else
            {
                ctrlSchedualTest1.TestTypeID = TestType;
                ctrlSchedualTest1.LodeInfo(LocalDrivingLicenseApplicationID, TestAppointmentID);

            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        
    }
}
