using DVLD_BuisnessLayer;
using DVLD_Project.License;
using DVLD_Project.People;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_Project.Driver
{
    public partial class frmListDrivers : Form
    {
        public frmListDrivers()
        {
            InitializeComponent();
        }

        private void frmListDrivers_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;
            comboBoxFilterBy.SelectedIndex = 0;
            //cbIsActiveFilter.SelectedIndex = 0;
            RefreshForm();
        }



        public void RefreshForm()
        {

            dataGridView.DataSource = clsDriver._GetViewFromDrivers();
            label4.Text = dataGridView.RowCount.ToString();
        }

        public void Filter()
        {
            DataTable dt = clsDriver._GetViewFromDrivers();

            
            string FiltetTixt = comboBoxFilterBy.Text;
            switch (FiltetTixt)
            {
                case "Driver ID":
                    FiltetTixt = "DriverID";
                    break;
                case "National No":
                    FiltetTixt = "NationalNo";
                    break;
                case "Full Name":
                    FiltetTixt = "FullName";
                    break;
                case "Person ID":
                    FiltetTixt = "PersonID";
                    //switch()
                    break;
                default:

                    break;
            }

            if (FiltetTixt == "DriverID" || FiltetTixt == "PersonID")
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
                
                textBoxFilterBy.Visible = false;
                RefreshForm();
                return;
            }
            else
            {
                textBoxFilterBy.Text = "";
                textBoxFilterBy.Visible = true;
               
            }

        }
        private void textBoxFilterBy_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (comboBoxFilterBy.Text == "Driver ID" || comboBoxFilterBy.Text == "Person ID")
            {
                if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
                    e.Handled = true;
            }

        }


        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void toolStripShowDetailse_Click(object sender, EventArgs e)
        {
            frmShowPersonInfo frm=new frmShowPersonInfo((int)dataGridView.CurrentRow.Cells[1].Value);
            frm.ShowDialog();

        }

        private void ToolStripShowPersonLicenseHistory_Click(object sender, EventArgs e)
        {
            frmLicensesHistory frm = new frmLicensesHistory((int)dataGridView.CurrentRow.Cells[1].Value);
            frm.ShowDialog();
        }
    }
}
