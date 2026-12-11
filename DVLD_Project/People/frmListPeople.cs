using DVLD_BuisnessLayer;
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

namespace DVLD_Project
{
    public partial class frmListPeople : Form
    {
        public frmListPeople()
        {
            InitializeComponent();
            
        }


        private void Test_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;
            comboBoxFilterBy.SelectedIndex = 0;

            RefreshForm();

        }

        public void RefreshForm()
        {
            
            dataGridView.DataSource = clsPerson._GetAllPeople();
            label4.Text=dataGridView.RowCount.ToString();
        }
        public void Filter()
        { 
            DataTable dt = clsPerson._GetAllPeople();

            if(comboBoxFilterBy.Text == "PersonID")
                dt.DefaultView.RowFilter = $"{comboBoxFilterBy.Text} = {textBoxFilterBy.Text}";
 
            else
                dt.DefaultView.RowFilter = string.Format(" [{0}] LIKE '{1}%' ", comboBoxFilterBy.Text, textBoxFilterBy.Text);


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
            if (comboBoxFilterBy.SelectedIndex==0)
            {
                textBoxFilterBy.Visible = false;
                RefreshForm();
                return ;
            }
            else textBoxFilterBy.Visible=true;
        }
        private void textBoxFilterBy_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (comboBoxFilterBy.Text == "PersonID" )
            {
                if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
                    e.Handled = true;
            }
            
        }

        private void button1_Click(object sender, EventArgs e)
        {
            frmAddUpdatePerson form = new frmAddUpdatePerson();
            form.ShowDialog();
            RefreshForm();
        }
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void editToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            frmAddUpdatePerson form = new frmAddUpdatePerson((int)dataGridView.CurrentRow.Cells[0].Value);
            form.ShowDialog();
            RefreshForm();

        }
        private void ToolStripAddNewPerson_Click(object sender, EventArgs e)
        {
            frmAddUpdatePerson form = new frmAddUpdatePerson();
            form.ShowDialog();
            RefreshForm();
        }
        private void toolStripDeletePerson_Click(object sender, EventArgs e)
        {
            if (dataGridView.CurrentRow == null)
                return;

            int personID = (int)dataGridView.CurrentRow.Cells[0].Value;

            if (AppMessageBox.Show("Are you sure you want to delete this person?", "Please confirm",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;



            if (clsPerson._DeletePerson(personID))
            {
                AppMessageBox.Show("Person deleted successfully.", "Delete",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                // حدّث الجريد
                RefreshForm();
            }
            else
            {
               
                AppMessageBox.Show("This person can't be deleted because they are linked to other records (user, driver or application).", "Delete",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void toolStripShowDetailse_Click(object sender, EventArgs e)
        {
            frmShowPersonInfo form = new frmShowPersonInfo((int)dataGridView.CurrentRow.Cells[0].Value);
            form.ShowDialog();
            RefreshForm();
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }
    }
}
