using DVLD_BuisnessLayer;
using DVLD_Project.Applications.DetaineAndReleaseLicense;
using DVLD_Project.Applications.International_License;
using DVLD_Project.Applications.LocalDrivingLicenseApplication;
using DVLD_Project.ApplicationTypes;
using DVLD_Project.Driver;
using DVLD_Project.License;
using DVLD_Project.Login;
using DVLD_Project.Test_Types;
using DVLD_Project.Users;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_Project
{
    public partial class MainForm : Form
    {
        frmLogin _LoginForm;
        public MainForm(frmLogin frm)
        {
            InitializeComponent();
            _LoginForm = frm;
        }

        

        private void peopleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frm = new frmListPeople();
            frm.ShowDialog();
        }
        private void UsersToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmListUsers frm = new frmListUsers();
            frm.ShowDialog();
        }
      

       

        private void tsAccountSettingsChangePass_Click(object sender, EventArgs e)
        {
            frmCheangePassword frm= new frmCheangePassword(clsGlobal.CurrentUser.UserID);
            frm.ShowDialog();
        }
        private void tsAccountSetting_CurrentUserInfo_Click(object sender, EventArgs e)
        {
            frmShowUserInfo frm = new frmShowUserInfo(clsGlobal.CurrentUser.UserID);
            frm.ShowDialog();
        }
        private void tsAccountSettings_SignOut_Click(object sender, EventArgs e)
        {
            clsGlobal.CurrentUser = null;
            this.Close();
            _LoginForm.Show();
        }

        private void toolStripMenuManageApplicationTypes_Click(object sender, EventArgs e)
        {
            frmListApplicationTypes frm = new frmListApplicationTypes();
            frm.ShowDialog();
        }

        private void toolStripMenuItem1_Click(object sender, EventArgs e)
        {
            frmListTestTypes frm = new frmListTestTypes();
            frm.ShowDialog();
        }

        private void toolStripMenuItem4_Click(object sender, EventArgs e)
        {

        }

        private void toolStripLocalLicense_Click(object sender, EventArgs e)
        {
            frmAddEditLocalDrivingLicenseApplication frm = new frmAddEditLocalDrivingLicenseApplication();
            frm.ShowDialog();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {

        }

        private void toolStripMangeLocalDrivingLicenseApplication_Click(object sender, EventArgs e)
        {
            frmListLocalDrivingLicenseApplications frm= new frmListLocalDrivingLicenseApplications();
            frm.ShowDialog();
        }

        private void toolStripRetakeTest_Click(object sender, EventArgs e)
        {
            frmListLocalDrivingLicenseApplications frm =new frmListLocalDrivingLicenseApplications();
            frm.ShowDialog();
        }

        private void toolStripRenewDrivingLicense_Click(object sender, EventArgs e)
        {
            frmRenewLocalLicense frm = new frmRenewLocalLicense();
            frm.ShowDialog();
        }

        private void toolStripReplacementForDamagedOrLostLicense_Click(object sender, EventArgs e)
        {
            frmReplacmentForLostOrDamagedLicenses frm =new frmReplacmentForLostOrDamagedLicenses();
            frm.ShowDialog();
        }

        private void driversToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmListDrivers frm= new frmListDrivers();
            frm.ShowDialog();
        }

        private void toolStripDetainLicense_Click(object sender, EventArgs e)
        {
            frmDetainLicense frm= new frmDetainLicense();
            frm.ShowDialog();
        }

        private void toolStripReleaseLisenses_Click(object sender, EventArgs e)
        {
            frmReleaseLicense frm= new frmReleaseLicense();
            frm.ShowDialog();
        }

        private void toolStripManageDetainLicenses_Click(object sender, EventArgs e)
        {
            frmListDetainLicenses frm = new frmListDetainLicenses();
            frm.ShowDialog();
        }

        private void toolStripMenuItem7_Click(object sender, EventArgs e)
        {
            frmNewInternationalLicense frm= new frmNewInternationalLicense();
            frm.ShowDialog();
        }

        private void toolStripInternationalLicenseApplication_Click(object sender, EventArgs e)
        {
            frmListInternationalLicenses frm= new frmListInternationalLicenses();
            frm.ShowDialog();
        }
    }
}
