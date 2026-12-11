using DVLD_BuisnessLayer;
using DVLD_Project.People;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_Project.Users
{
    public partial class frmListUsers : Form
    {
        public frmListUsers()
        {
            InitializeComponent();
        }




        private void frmListUsers_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;
            comboBoxFilterBy.SelectedIndex = 0;
            //cbIsActiveFilter.SelectedIndex = 0;
            RefreshForm();

        }

        public void RefreshForm()
        {

            dataGridView.DataSource = clsUsers._GetAllUsers();
            label4.Text = dataGridView.RowCount.ToString();
        }
        public void IsActiveFilter()
        {
            DataTable dt = clsUsers._GetAllUsers();

            if (cbIsActiveFilter.SelectedItem == "All")
            {
                RefreshForm();
            }
            else if (cbIsActiveFilter.SelectedItem == "Yes")
            {
                dt.DefaultView.RowFilter = $"IsActive = {true}";
            }
            else
                dt.DefaultView.RowFilter = $"IsActive = {false}";

            dataGridView.DataSource = dt;
        }
        public void Filter()
        {
            DataTable dt = clsUsers._GetAllUsers();

            string FiltetTixt = comboBoxFilterBy.Text;
            switch (FiltetTixt)
            {
                case "Person id":
                    FiltetTixt = "PersonID";
                    break;
                case "User id":
                    FiltetTixt = "UserID";
                    break;
                case "User name":
                    FiltetTixt = "UserName";
                    break;
                case "Full name":
                    FiltetTixt = "FullName";
                    break;
                case "Is active":
                    FiltetTixt = "IsActive";
                    break;
                default:
                    
                    break;
            }

            if (FiltetTixt == "PersonID" || FiltetTixt == "UserID")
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

            if (comboBoxFilterBy.SelectedItem == "Is active")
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
            if (comboBoxFilterBy.Text == "Person id" || comboBoxFilterBy.Text == "User id")
            {
                if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
                    e.Handled = true;
            }

        }
        private void cbIsActiveFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            IsActiveFilter();



        }

        private void button1_Click(object sender, EventArgs e)
        {
            frmAddUpdateUser form = new frmAddUpdateUser();
            form.ShowDialog();
            RefreshForm();
        }
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }


        private void toolStripShowDetailse_Click(object sender, EventArgs e)
        {
            frmShowUserInfo form = new frmShowUserInfo((int)dataGridView.CurrentRow.Cells[0].Value);
            form.ShowDialog();
            RefreshForm();
        }
        private void ToolStripAddNewUser_Click(object sender, EventArgs e)
        {
            frmAddUpdateUser frm = new frmAddUpdateUser();
            frm.ShowDialog();
            RefreshForm();
        }
        private void toolStripMenuChangePass_Click(object sender, EventArgs e)
        {
            frmCheangePassword form = new frmCheangePassword((int)dataGridView.CurrentRow.Cells[0].Value);
            form.ShowDialog();
        }
        private void ToolStripMenuEditUser_Click(object sender, EventArgs e)
        {
            frmAddUpdateUser form = new frmAddUpdateUser((int)dataGridView.CurrentRow.Cells[0].Value);
            form.ShowDialog();
            RefreshForm();
        }
        private void toolStripMenuDeleteUser_Click(object sender, EventArgs e)
        {
            if (dataGridView.CurrentRow == null)
                return;

            int UserID = (int)dataGridView.CurrentRow.Cells[0].Value;

            if (AppMessageBox.Show("Are you sure you want to delete this user?", "Please confirm",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;



            if (clsUsers._DeleteUser(UserID))
            {
                AppMessageBox.Show("User deleted successfully.", "Delete",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                // حدّث الجريد
                RefreshForm();
            }
            else
            {

                AppMessageBox.Show("This user can't be deleted because they are linked to other records.", "Delete",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
