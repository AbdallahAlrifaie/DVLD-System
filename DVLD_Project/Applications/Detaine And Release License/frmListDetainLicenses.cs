using DVLD_BuisnessLayer;
using DVLD_Project.License;
using DVLD_Project.People;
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

namespace DVLD_Project.Applications.DetaineAndReleaseLicense
{
    public partial class frmListDetainLicenses : Form
    {
        public frmListDetainLicenses()
        {
            InitializeComponent();
        }

        private void frmManageDetainLicenses_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;
            comboBoxFilterBy.SelectedIndex = 0;
            //cbIsActiveFilter.SelectedIndex = 0;
            RefreshForm();
        }


        public void RefreshForm()
        {

            dataGridView.DataSource = clsDetainedLicense._GetDetainedLicensesView();
            label4.Text = dataGridView.RowCount.ToString();
        }

        public void IsReleasedFilter()
        {
            DataTable dt = clsDetainedLicense._GetDetainedLicensesView();

            if (cbIsActiveFilter.SelectedItem == "All")
            {
                RefreshForm();
            }
            else if (cbIsActiveFilter.SelectedItem == "Yes")
            {
                dt.DefaultView.RowFilter = $"IsReleased = {true}";
            }
            else
                dt.DefaultView.RowFilter = $"IsReleased = {false}";

            dataGridView.DataSource = dt;
        }
        public void Filter()
        {
            DataTable dt = clsDetainedLicense._GetDetainedLicensesView();

            string FiltetTixt = comboBoxFilterBy.Text;
            switch (FiltetTixt)
            {
                case "Detain id":
                    FiltetTixt = "DetainID";
                    break;
                case "License id":
                    FiltetTixt = "LicenseID";
                    break;
                case "Full name":
                    FiltetTixt = "FullName";
                    break;
                case "Is Released":
                    FiltetTixt = "IsReleased";
                    break;
                default:

                    break;
            }

            if (FiltetTixt == "DetainID" || FiltetTixt == "LicenseID")
                dt.DefaultView.RowFilter = $"{FiltetTixt} = {textBoxFilterBy.Text}";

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
                cbIsActiveFilter.Visible = false;
                textBoxFilterBy.Visible = false;
                RefreshForm();
                return;
            }
            else
            {
                textBoxFilterBy.Text = "";
                textBoxFilterBy.Visible = true;
                cbIsActiveFilter.Visible = false;
            }

            if (comboBoxFilterBy.SelectedItem == "Is Released")
            {
                textBoxFilterBy.Visible = false;
                cbIsActiveFilter.Visible = true;
                cbIsActiveFilter.SelectedIndex = 0;
                RefreshForm();
                return;
            }
        }
        private void textBoxFilterBy_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (comboBoxFilterBy.Text == "Detain id" || comboBoxFilterBy.Text == "License id")
            {
                if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
                    e.Handled = true;
            }

        }
        private void cbIsActiveFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            IsReleasedFilter();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            frmDetainLicense form = new frmDetainLicense();
            form.ShowDialog();
            RefreshForm();
        }
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void toolStripShowDetailse_Click(object sender, EventArgs e)
        {
            frmShowPersonInfo frm =new frmShowPersonInfo(clsLicense.FindByLicenseID((int)dataGridView.CurrentRow.Cells[1].Value).DriverInfo.PersonID);
            frm.ShowDialog();
        }

        private void ToolStripShowLicenseInfo_Click(object sender, EventArgs e)
        {
            
            frmLicenseInfo frm = new frmLicenseInfo((int)dataGridView.CurrentRow.Cells[1].Value);
            frm.ShowDialog();
        }

        private void ToolStripReleaseLicense_Click(object sender, EventArgs e)
        {
            frmReleaseLicense frm = new frmReleaseLicense((int)dataGridView.CurrentRow.Cells[1].Value);
            frm.ShowDialog();
            RefreshForm();
        }

        private void contextMenuStrip1_Opening(object sender, CancelEventArgs e)
        {
            if (!clsDetainedLicense.IsLicenseDetained((int)dataGridView.CurrentRow.Cells[1].Value))
                ToolStripReleaseLicense.Enabled = false;
            else
                ToolStripReleaseLicense.Enabled = true;
        }

        private void contextMenuStrip1_Opened(object sender, EventArgs e)
        {
            

        }
    }
}
