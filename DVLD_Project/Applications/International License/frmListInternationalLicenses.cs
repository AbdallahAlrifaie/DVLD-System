using DVLD_BuisnessLayer;
using DVLD_Project.Applications.DetaineAndReleaseLicense;
using DVLD_Project.License;
using DVLD_Project.People;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_Project.Applications.International_License
{
    public partial class frmListInternationalLicenses : Form
    {
        public frmListInternationalLicenses()
        {
            InitializeComponent();
            this.WindowState = FormWindowState.Maximized;
            //comboBoxFilterBy.SelectedIndex = 0;
            //cbIsActiveFilter.SelectedIndex = 0;
            RefreshForm();
        }
        public void RefreshForm()
        {

            dataGridView.DataSource = clsInternationalLicense.GetAllInternationalLicenses();
            label4.Text = dataGridView.RowCount.ToString();
        }
        private void frmListInternationalLicenses_Load(object sender, EventArgs e)
        {
            RefreshForm();
        }



        private void button1_Click(object sender, EventArgs e)
        {
            frmNewInternationalLicense form = new frmNewInternationalLicense();
            form.ShowDialog();
            RefreshForm();
        }
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }



        private void toolStripShowDetailse_Click(object sender, EventArgs e)
        {
            frmShowPersonInfo frm = new frmShowPersonInfo(clsInternationalLicense.Find((int)dataGridView.CurrentRow.Cells[0].Value).DriverInfo.PersonID);
            frm.ShowDialog();
        }

        private void ToolStripShowLicenseInfo_Click(object sender, EventArgs e)
        {

            frmInternationalLicenseInfo frm = new frmInternationalLicenseInfo((int)dataGridView.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
        }



    }
}
