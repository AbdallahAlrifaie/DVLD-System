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
using DVLD_Project.License;
using DVLD_Project.TestAppointments;
using DVLD_Project.Users;

namespace DVLD_Project.Applications.LocalDrivingLicenseApplication
{
    public partial class frmListLocalDrivingLicenseApplications : Form
    {
        public frmListLocalDrivingLicenseApplications()
        {
            InitializeComponent();
        }

        private void frmListLocalDrivingLicenseApplications_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;
            comboBoxFilterBy.SelectedIndex = 0;
            //cbIsActiveFilter.SelectedIndex = 0;
            RefreshForm();
        }

        public void RefreshForm()
        {

            dataGridView.DataSource = clsLocalDrivingLicenseApplication._GetAllLocalDrivingLicenseApplications();
            label4.Text = dataGridView.RowCount.ToString();
        }



        public void Filter()
        {
            DataTable dt = clsLocalDrivingLicenseApplication._GetAllLocalDrivingLicenseApplications();

            string StatusFilter=cbStatusFilter.Text;
            string FiltetTixt = comboBoxFilterBy.Text;
            switch (FiltetTixt)
            {
                case "Local App ID":
                    FiltetTixt = "LocalAppID";
                    break;
                case "National No":
                    FiltetTixt = "NationalNo";
                    break;
                case "Full name":
                    FiltetTixt = "FullName";
                    break;
                case "Status":
                    FiltetTixt = "Status";
                    //switch()
                    break;
                default:

                    break;
            }

            if (FiltetTixt == "LocalAppID")
                dt.DefaultView.RowFilter = $"{FiltetTixt} = {textBoxFilterBy.Text}";

            else if (FiltetTixt == "Status" && cbStatusFilter.Text!="All")
                dt.DefaultView.RowFilter = string.Format(" [{0}] LIKE '{1}%' ", FiltetTixt, cbStatusFilter.Text);

            else
                dt.DefaultView.RowFilter = string.Format(" [{0}] LIKE '{1}%' ", FiltetTixt, textBoxFilterBy.Text);


            dataGridView.DataSource = dt;
        }

        private void textBoxFilterBy_TextChanged(object sender, EventArgs e)
        {

            if (string.IsNullOrWhiteSpace(textBoxFilterBy.Text))
            {
                RefreshForm();
                return;
            }
            else
            {
                Filter();
            }

        }
        private void comboBoxFilterBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBoxFilterBy.SelectedIndex == 0)
            {
                cbStatusFilter.Visible = false;
                textBoxFilterBy.Visible = false;
                RefreshForm();
                return;
            }
            else
            {
                textBoxFilterBy.Text = "";
                textBoxFilterBy.Visible = true;
                cbStatusFilter.Visible = false;
            }

            if (comboBoxFilterBy.SelectedItem == "Status")
            {
                textBoxFilterBy.Visible = false;
                cbStatusFilter.Visible = true;
                cbStatusFilter.SelectedIndex = 0;
                RefreshForm();
                return;
            }
        }
        private void textBoxFilterBy_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (comboBoxFilterBy.Text == "Local App ID")
            {
                if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
                    e.Handled = true;
            }

        }
        private void cbStatusFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            Filter();
        }



        private void button1_Click(object sender, EventArgs e)
        {
            frmAddEditLocalDrivingLicenseApplication form = new frmAddEditLocalDrivingLicenseApplication();
            form.ShowDialog();
            RefreshForm();
        }
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }


        private void cmsAplication_Opening(object sender, CancelEventArgs e)
        {
            if (dataGridView.CurrentRow == null)
                return;

            int LocalApplicationID = (int)dataGridView.CurrentRow.Cells[0].Value;
            clsLocalDrivingLicenseApplication obj = clsLocalDrivingLicenseApplication.FindByLocalDrivingLicenseAppID(LocalApplicationID);
            if (obj == null) return;

            int TotalPassdTest = (int)dataGridView.CurrentRow.Cells[5].Value;
            bool LicenseExist = obj._IsLicenseIssued();




            //Enable issue license onle person passed all test and dose not have license.
            toolStripIssueDrivingLicense.Enabled = !LicenseExist && (TotalPassdTest == 3);

            //Enabel show license if exists.
            toolStripShowLicense.Enabled = LicenseExist;

            //Enabel edit if not have license and status new.
            ToolStripMenuEditAplication.Enabled = !LicenseExist && (obj.ApplicationStatus == clsApplication.enApplicationStatus.New);

            //Enabel Schudeld test if not have license yet.
            toolStripShowPersonLicenseHistory.Enabled = !LicenseExist;

            //Enabel cansel if statuss only new.
            ToolStripCancelApplication.Enabled = obj.ApplicationStatus == clsApplication.enApplicationStatus.New;

            //Enabel delete if status only new or cancel.
            toolStripMenuDeleteApplication.Enabled = obj.ApplicationStatus == clsApplication.enApplicationStatus.New ||
                obj.ApplicationStatus == clsApplication.enApplicationStatus.Cancelled; ;


            //Enabled Schedule test if status new end not complet all tests.

            bool VisionTest = clsLocalDrivingLicenseApplication._DosePassTestType(obj.LocalDrivingLicenseApplicationID, (int)clsTestTypes.enTestType.VisionTest);
            bool WrittenTest = clsLocalDrivingLicenseApplication._DosePassTestType(obj.LocalDrivingLicenseApplicationID, (int)clsTestTypes.enTestType.WrittenTest);
            bool StreetTest = clsLocalDrivingLicenseApplication._DosePassTestType(obj.LocalDrivingLicenseApplicationID, (int)clsTestTypes.enTestType.StreetTest);


            toolStripMenuSechduleTest.Enabled = (!VisionTest || !WrittenTest || !StreetTest) &&
                obj.ApplicationStatus == clsApplication.enApplicationStatus.New;

            if (toolStripMenuSechduleTest.Enabled)
            {
                toolStripSechduleVisionTest.Enabled = !VisionTest;

                toolStripSechduleWrittenTest.Enabled = !WrittenTest && VisionTest;

                toolStripSechduleStreetTest.Enabled = !StreetTest && WrittenTest;
            }

            toolStripShowPersonLicenseHistory.Enabled = true;
        }



        private void toolStripShowDetailse_Click(object sender, EventArgs e)
        {
            frmLocalDrivingLicenseApplicationInfo frm =
            new frmLocalDrivingLicenseApplicationInfo((int)dataGridView.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
        }
        private void ToolStripMenuEditAplication_Click(object sender, EventArgs e)
        {
            frmAddEditLocalDrivingLicenseApplication frm =new frmAddEditLocalDrivingLicenseApplication((int)dataGridView.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
            RefreshForm();
        }
        private void toolStripMenuDeleteApplication_Click(object sender, EventArgs e)
        {
            if (dataGridView.CurrentRow == null)
                return;

            int LocalApplicationID = (int)dataGridView.CurrentRow.Cells[0].Value;
           clsLocalDrivingLicenseApplication obj = clsLocalDrivingLicenseApplication.FindByLocalDrivingLicenseAppID(LocalApplicationID);
            if (obj == null) return;    

            if (AppMessageBox.Show($"Are you sure you want to delete application #" +
                $"{obj.ApplicationID}?", "Please confirm",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;



            if (obj._DeleteApplicationForLocalLicens())
            {
                AppMessageBox.Show("Application deleted successfully.", "Delete",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                // حدّث الجريد
                RefreshForm();
            }
            else
            {

                AppMessageBox.Show("This application can't be deleted because other records depend on it.", "Delete",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void ToolStripCancelApplication_Click(object sender, EventArgs e)
        {

            if (dataGridView.CurrentRow == null)
                return;

            int LocalApplicationID = (int)dataGridView.CurrentRow.Cells[0].Value;
            clsLocalDrivingLicenseApplication obj = clsLocalDrivingLicenseApplication.FindByLocalDrivingLicenseAppID(LocalApplicationID);
            if (obj == null) return;


            if (AppMessageBox.Show($"Are you sure you want to cancel application #" +
                $"{obj.ApplicationID}?", "Please confirm",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;



            if (clsApplication._SetStatusCancel(obj.ApplicationID))
            {
                AppMessageBox.Show("Application cancelled successfully.", "Cancel Application",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                // حدّث الجريد
                RefreshForm();
            }
            else
            {

                AppMessageBox.Show("The application could not be cancelled. Please try again.", "Cancel Application",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }


        private void toolStripSechduleVisionTest_Click(object sender, EventArgs e)
        {
            if (dataGridView.CurrentRow == null)
                return;
            frmListTestAppointments frm =new frmListTestAppointments((int)dataGridView.CurrentRow.Cells[0].Value,clsTestTypes.enTestType.VisionTest);
            frm.ShowDialog();
            RefreshForm();
        }
        private void toolStripSechduleWrittenTest_Click(object sender, EventArgs e)
        {
            if (dataGridView.CurrentRow == null)
                return;
            frmListTestAppointments frm = new frmListTestAppointments((int)dataGridView.CurrentRow.Cells[0].Value, clsTestTypes.enTestType.WrittenTest);
            frm.ShowDialog();
            RefreshForm();
        }
        private void toolStripSechduleStreetTest_Click(object sender, EventArgs e)
        {
            if (dataGridView.CurrentRow == null)
                return;
            frmListTestAppointments frm = new frmListTestAppointments((int)dataGridView.CurrentRow.Cells[0].Value, clsTestTypes.enTestType.StreetTest);
            frm.ShowDialog();
            RefreshForm();
        }




        private void dataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void toolStripIssueDrivingLicense_Click(object sender, EventArgs e)
        {
            frmIssueDrivingLicenseFirestTime frm=new frmIssueDrivingLicenseFirestTime((int)dataGridView.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
            RefreshForm();
        }

        private void toolStripShowLicense_Click(object sender, EventArgs e)
        {
            frmLicenseInfo frm=new frmLicenseInfo(clsLicense.FindByApplicationID(clsLocalDrivingLicenseApplication.FindByLocalDrivingLicenseAppID((int)dataGridView.CurrentRow.Cells[0].Value).ApplicationID).LicenseID );
            frm.ShowDialog();
        }

        private void toolStripShowPersonLicenseHistory_Click(object sender, EventArgs e)
        {
            frmLicensesHistory frm = new frmLicensesHistory(clsLocalDrivingLicenseApplication.FindByLocalDrivingLicenseAppID((int)dataGridView.CurrentRow.Cells[0].Value).PersonInfo.PersonID);
            frm.ShowDialog();
        }
    }
}
