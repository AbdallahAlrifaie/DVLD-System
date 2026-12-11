using DVLD_BuisnessLayer;
using DVLD_Project.Properties;
using DVLD_Project.Tests;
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
    public partial class frmListTestAppointments : Form
    {
        int LocalDrivingID = -1;
        clsTestTypes.enTestType TestType;
        public frmListTestAppointments(int LocalDrivingID, clsTestTypes.enTestType TestType)
        {
            InitializeComponent();
            this.LocalDrivingID=LocalDrivingID;
            this.TestType = TestType;
        }


        public void HandelImage()
        {
            switch (TestType)
            {
                case clsTestTypes.enTestType.VisionTest:
                    this.Text = "Vision Test";
                    lblTitel.Text= "Vision Test";
                    pictureBox1.Image = Resources.Vision_512;
                    break;

                case clsTestTypes.enTestType.StreetTest:
                    this.Text = "Street Test";
                    lblTitel.Text = "Street Test";
                    pictureBox1.Image = Resources.driving_test_512;
                    break;

                case clsTestTypes.enTestType.WrittenTest:
                    this.Text = "Written Test";
                    lblTitel.Text = "Written Test";
                    pictureBox1.Image = Resources.Written_Test_512;
                    break;

                default:
                    AppMessageBox.Show("Image not found","Error",MessageBoxButtons.OK, MessageBoxIcon.Error);
                    break;




            }
        }
        public void RefreshForm()
        {

            dataGridView.DataSource = clsTestAppointment._GetViewFromTestAppointmentsByLocalDrivingAppIDAndTestType(LocalDrivingID, (int)TestType);
            label4.Text = dataGridView.RowCount.ToString();
        }


        private void frmListTestAppointments_Load(object sender, EventArgs e)
        {
            HandelImage();
            ctrlLocalDrivingLicenseApplicationInfo1.LodeLocalDrivingLicenseAppInfo(LocalDrivingID);

            RefreshForm();



        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (clsLocalDrivingLicenseApplication._DosePassTestType(LocalDrivingID, (int)TestType))
            {
                AppMessageBox.Show("This person has already passed this test.", "Attention", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            else
            {
                frmScheduleTest frm = new frmScheduleTest(LocalDrivingID, TestType);
                frm.ShowDialog();
                frmListTestAppointments_Load(null, null);
            }
  
        }

        private void ToolStripMenuEditAppointment_Click(object sender, EventArgs e)
        {
            frmScheduleTest frm = new frmScheduleTest((int)dataGridView.CurrentRow.Cells[0].Value, LocalDrivingID, TestType);
            frm.ShowDialog();
            frmListTestAppointments_Load(null, null);
        }

        private void toolStripTakeTest_Click(object sender, EventArgs e)
        {
            

            frmTackTests frm =new frmTackTests((int)dataGridView.CurrentRow.Cells[0].Value, TestType);
            frm.ShowDialog();
            frmListTestAppointments_Load(null, null);
        }

        private void contextMenuStrip2_Opening(object sender, CancelEventArgs e)
        {
            


            if (dataGridView == null || dataGridView.Rows.Count == 0)
            {
                contextMenuStrip2.Enabled = false;
                return;
            }
            else
                contextMenuStrip2.Enabled = true;


            if ((bool)dataGridView.CurrentRow.Cells[3].Value == true)
            {
                toolStripTakeTest.Enabled = false;
                ToolStripMenuEditAppointment.Enabled = false;
            }
            else
            {
                toolStripTakeTest.Enabled = true;
                ToolStripMenuEditAppointment.Enabled = true;
            }
                
            
        }

        private void contextMenuStrip2_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {
            
        }

        private void contextMenuStrip2_Opened(object sender, EventArgs e)
        {
            
        }

        private void contextMenuStrip2_Click(object sender, EventArgs e)
        {
            
        }
    }
}
