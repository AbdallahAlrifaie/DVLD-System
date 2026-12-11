using DVLD_BuisnessLayer;
using DVLD_Project.ApplicationTypes;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_Project.Test_Types
{
    public partial class frmListTestTypes : Form
    {
        DataTable dtList;

        public frmListTestTypes()
        {
            InitializeComponent();
        }

        private void frmListTestTypes_Load(object sender, EventArgs e)
        {
            RefreshForm();
        }

        public void RefreshForm()
        {
            dtList = clsTestTypes._GetAllTestTypes();

            dataGridView.DataSource = dtList;
            label4.Text = dataGridView.Rows.Count.ToString();
        }


        private void toolStripMenuItem1_Click(object sender, EventArgs e)
        {
            
        }

        private void toolStripMenuItem1_Click_1(object sender, EventArgs e)
        {
            frmEditTestTypes frm = new frmEditTestTypes((clsTestTypes.enTestType)dataGridView.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
            RefreshForm();
        }

        private void btnClose_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
