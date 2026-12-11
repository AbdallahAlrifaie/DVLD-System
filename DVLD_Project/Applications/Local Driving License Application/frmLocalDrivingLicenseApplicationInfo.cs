using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_Project.Applications.LocalDrivingLicenseApplication
{
    public partial class frmLocalDrivingLicenseApplicationInfo : Form
    {
        int LocalDrivingLicenseApplicationID = -1;
        public frmLocalDrivingLicenseApplicationInfo(int localDrivingLicenseApplicationID)
        {
            InitializeComponent();
            LocalDrivingLicenseApplicationID = localDrivingLicenseApplicationID;
        }

        private void frmLocalDrivingLicenseApplicationInfo_Load(object sender, EventArgs e)
        {
            lblTitel.Text = "Local Driving License Application Info";
            this.Text = lblTitel.Text;

            
            ctrlLocalDrivingLicenseApplicationInfo1.LodeLocalDrivingLicenseAppInfo(LocalDrivingLicenseApplicationID);
        }

        private void ctrlLocalDrivingLicenseApplicationInfo1_Load(object sender, EventArgs e)
        {

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
