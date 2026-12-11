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

namespace DVLD_Project.ApplicationTypes
{
    public partial class frmListApplicationTypes : Form
    {

        DataTable dtList;

        public frmListApplicationTypes()
        {
            InitializeComponent();
        }

        private void frmListApplicationTypes_Load(object sender, EventArgs e)
        {
            RefreshForm();
        }

        public void RefreshForm()
        {
            dtList = clsApplicationTypes._GetAllApplicationTypes();

            dataGridView.DataSource = dtList;
            label4.Text = dataGridView.Rows.Count.ToString();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void toolStripMenuItem1_Click(object sender, EventArgs e)
        {
            frmEditApplicationTypes frm = new frmEditApplicationTypes((int)dataGridView.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
            RefreshForm();
        }
    }
}
