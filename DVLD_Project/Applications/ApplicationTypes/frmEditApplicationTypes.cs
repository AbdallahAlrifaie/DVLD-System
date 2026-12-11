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
    public partial class frmEditApplicationTypes : Form
    {
        

        int ApplicationTypesID = -1;
        clsApplicationTypes objApplicationTypes;
        
        public frmEditApplicationTypes(int applicationTypesID)
        {
            InitializeComponent();
            ApplicationTypesID = applicationTypesID;
            this.AutoValidate = AutoValidate.EnableAllowFocusChange;

            
        }

        

        private void frmEditApplicationTypes_Load(object sender, EventArgs e)
        {
            objApplicationTypes=clsApplicationTypes._FindApplicationTypesByID(ApplicationTypesID);


            if (objApplicationTypes != null)
            {
                lblID.Text = objApplicationTypes.ApplicationTypeID.ToString();
                txtTitle.Text = objApplicationTypes.ApplicationTypeTitle;
                txtFees.Text = objApplicationTypes.ApplicationFees.ToString();
            }
            else
            {
                AppMessageBox.Show("The requested information could not be found.","Error",MessageBoxButtons.OK,MessageBoxIcon.Error);
                return;
            }

        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!this.ValidateChildren())
            {
                AppMessageBox.Show("Some fields need your attention. Hover over the red icons to see what needs to be fixed.",
                    "Please check the form", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            objApplicationTypes.ApplicationTypeTitle = txtTitle.Text;
            objApplicationTypes.ApplicationFees=int.Parse(txtFees.Text);



            if (objApplicationTypes.Save())
            {
                AppMessageBox.Show("Data saved successfully.", "Save", MessageBoxButtons.OK, MessageBoxIcon.Information);

               

                // إرسال الـ ID بعد نجاح الحفظ
               // DataBack?.Invoke(this, Person.PersonID);
            }
            else
            {
                AppMessageBox.Show("The data could not be saved. Please try again.", "Save", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }


        }
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void ValidateEmptyTextBoxses(object sender, CancelEventArgs e)
        {
            TextBox temp = ((TextBox)sender);
            if (string.IsNullOrEmpty(temp.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(temp, "This field is required.");

            }
            else
            {
                errorProvider1.SetError(temp, null);
            }
        }
        private void textBoxFees_KeyPress(object sender, KeyPressEventArgs e)
        {
            
                if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
                    e.Handled = true;
       
        }

        
    }
}
