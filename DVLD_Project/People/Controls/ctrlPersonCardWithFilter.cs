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

namespace DVLD_Project.People.Controls
{
    public partial class ctrlPersonCardWithFilter : UserControl
    {

        
        public int PersonID
        {
            get { return ctrlPersonInCard1.PersonId; }
        }

        public clsPerson SelectedPersonInfo
        {
            get { return ctrlPersonInCard1.PersonInfo; }
        }


        private bool _FilterEnabel=true;
        public bool FilterEnabel
        {
            get { return _FilterEnabel; }

            set
            {
                _FilterEnabel = value;
                groupBox1.Enabled = _FilterEnabel;
                btnSearch.Visible = _FilterEnabel;
                btnAddPerson.Visible = _FilterEnabel;
                
            }
        }

        







        public ctrlPersonCardWithFilter()
        {
            InitializeComponent();
        }

        public void LodePersonInfo(int PersonID)
        {
            ctrlPersonInCard1.LodePersonInfo(PersonID);
            txtFilterBy.Text = PersonID.ToString();
        }

        private void ctrlPersonInfoWithFilterCard_Load(object sender, EventArgs e)
        {
            comboBoxFilterBy.SelectedIndex = 0;
        }

        public void Filter()
        {
            if (comboBoxFilterBy.Text == "PersonID")
            {
                if (!string.IsNullOrEmpty(txtFilterBy.Text))
                {
                    ctrlPersonInCard1.LodePersonInfo(int.Parse(txtFilterBy.Text));
                    
                }
                else
                    AppMessageBox.Show("Enter the person ID you want to find.", "Please confirm", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            else if (comboBoxFilterBy.Text == "NationalNo")
            {
                if (!string.IsNullOrEmpty(txtFilterBy.Text))
                {
                    ctrlPersonInCard1.LodePersonInfo(txtFilterBy.Text);
                    
                }
                else
                    AppMessageBox.Show("Enter the national number you want to find.", "Please confirm", MessageBoxButtons.OK, MessageBoxIcon.Information);

            }
        }
        private void btnSearch_Click(object sender, EventArgs e)
        {
            Filter();
        }


        private void txtFilterBy_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (comboBoxFilterBy.Text == "PersonID")
            {
                if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
                    e.Handled = true;
            }

            if (e.KeyChar == (char)13)
            {
                btnSearch.PerformClick();
            }



        }
        private void comboBoxFilterBy_SelectedValueChanged(object sender, EventArgs e)
        {
            txtFilterBy.Text = "";
        }

        private void btnAddPerson_Click(object sender, EventArgs e)
        {
            frmAddUpdatePerson form = new frmAddUpdatePerson();
            // الاشتراك في الحدث: عند وصول الـ ID سيُنفَّذ Frm_DataBack
            form.DataBack += form_DataBack;
            form.ShowDialog();
        }
        private void form_DataBack(object sender, int personID)
        {
            txtFilterBy.Text = personID.ToString();
            comboBoxFilterBy.SelectedIndex = 0;
            ctrlPersonInCard1.LodePersonInfo(personID);
            
        }



    }
}
