using DVLD_Project.Applications.International_License;
using DVLD_Project.License;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_Project.Driver.Controls
{
    public partial class ctrlLicenseHistory : UserControl
    {
        public ctrlLicenseHistory()
        {
            InitializeComponent();
        }
        public void ListLocalLicensesForDrivers(int DriverID)
        {

            dataGridView.DataSource = clsDriver._GetAllLocalLicensesForDrivers(DriverID);
            label4.Text = dataGridView.RowCount.ToString();
        }
        public void ListInternationalLicensesForDrivers(int DriverID)
        {

            dataGridView1.DataSource = clsDriver._GetAllInternationalLicensesForDrivers(DriverID);
            label4.Text = dataGridView.RowCount.ToString();
        }

        private void dataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void toolStripShowDetailse_Click(object sender, EventArgs e)
        {
            frmLicenseInfo frm =new frmLicenseInfo((int)dataGridView.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void contextMenuStrip1_Opening(object sender, CancelEventArgs e)
        {
            if (dataGridView.Rows.Count <= 0)
            {
                toolStripShowDetailse.Enabled = false;
            }
        }

        private void toolStripShowInternationalLicenseInfo_Click(object sender, EventArgs e)
        {
            frmInternationalLicenseInfo frm = new frmInternationalLicenseInfo((int)dataGridView1.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
        }

        private void contextMenuStrip2_Opening(object sender, CancelEventArgs e)
        {
            if (dataGridView.Rows.Count <= 0)
            {
                toolStripShowDetailse.Enabled = false;
            }
        }
    }
}
