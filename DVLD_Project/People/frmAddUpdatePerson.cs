using DVLD_BuisnessLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_Project
{
    public partial class frmAddUpdatePerson : Form
    {

        // تعريف الـ delegate: أي دالة تستقبل (sender, int) ولا ترجع شيئاً
        public delegate void DataBackEventHandler(object sender, int personID);

        // الحدث الذي سيشترك فيه الفورم الآخر
        public event DataBackEventHandler DataBack;

        enum enMode { AddNew = 0, Update = 1 }
        enMode Mode = enMode.AddNew;

        int PersonID;
        clsPerson Person;

        public frmAddUpdatePerson()
        {
            this.AutoValidate = AutoValidate.EnableAllowFocusChange;
            InitializeComponent();
            Mode = enMode.AddNew;
        }
        public frmAddUpdatePerson(int PersonID)
        {
            this.AutoValidate = AutoValidate.EnableAllowFocusChange;
            this.PersonID = PersonID;
            Mode = enMode.Update;
            InitializeComponent();
        }


        private void FillComboBoxWithCountries()
        {
            cbCountry.DisplayMember = "CountryName";
            cbCountry.ValueMember = "CountryID";
            cbCountry.DataSource = clsCountry.GetAllCountries();

            // دولة افتراضية
            cbCountry.SelectedIndex = cbCountry.FindStringExact("Syria");
        }
        private void DateTimeBeckerSetting()
        {
            // أصغر عمر مسموح 18 سنة
            dateTimePicker1.MaxDate = DateTime.Now.AddYears(-18);

            // أكبر عمر مسموح 100 سنة
            dateTimePicker1.MinDate = DateTime.Now.AddYears(-100);

            // القيمة الافتراضية عند الإضافة
            dateTimePicker1.Value = dateTimePicker1.MaxDate;
        }

        private void llSetImage_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            openFileDialog1.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.gif;*.bmp";
            openFileDialog1.FilterIndex = 1;
            openFileDialog1.RestoreDirectory = true;

            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                pbPersonImage.ImageLocation = openFileDialog1.FileName;
                llRemoveImage.Visible = true;
            }
        }
        private void llRemoveImage_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            pbPersonImage.ImageLocation = null;

            // الصورة الافتراضية حسب الجنس
            pbPersonImage.Image = rdoMale.Checked
                ? Properties.Resources.Male_512
                : Properties.Resources.Female_512;

            llRemoveImage.Visible = false;
        }
        private bool HandlePersonImage()
        {
            // إذا تغيّرت الصورة عن القديمة
            if (Person.ImagePath != pbPersonImage.ImageLocation)
            {
                // احذف الصورة القديمة إن وُجدت
                if (!string.IsNullOrEmpty(Person.ImagePath))
                {
                    try { System.IO.File.Delete(Person.ImagePath); }
                    catch (IOException) { }
                }

                if (!string.IsNullOrEmpty(pbPersonImage.ImageLocation))
                {
                    string sourceFile = pbPersonImage.ImageLocation;
                    string folder = @"C:\DVLD-People-Images\";

                    if (!Directory.Exists(folder))
                        Directory.CreateDirectory(folder);

                    string newFile = folder + Guid.NewGuid().ToString() + Path.GetExtension(sourceFile);

                    try
                    {
                        File.Copy(sourceFile, newFile, true);
                    }
                    catch (IOException)
                    {
                        AppMessageBox.Show("Failed to copy the image.");
                        return false;
                    }

                    pbPersonImage.ImageLocation = newFile;
                }
            }
            return true;
        }




        public void LodeData()
        {
            FillComboBoxWithCountries();
            DateTimeBeckerSetting();
            pbPersonImage.Image = rdoMale.Checked
                ? Properties.Resources.Male_512
                : Properties.Resources.Female_512;


            if (Mode == enMode.AddNew)
            {
                lblTitel.Text = "Add New Person";
                pictureBox11.Image = Properties.Resources.Add_Person_72;
                Person = new clsPerson();
                return;
            }
            else
            {
                Person = clsPerson.Find(PersonID);

                lblTitel.Text = "Edit Person";
                pictureBox11.Image = Properties.Resources.Application_Types_64;


                lblPersonID.Text=PersonID.ToString();
                txtFirest.Text = Person.FirstName;
                txtScound.Text= Person.SecondName;
                txtThird.Text= Person.ThirdName;
                txtLast.Text= Person.LastName;
                txtEmail.Text= Person.Email;
                txtPhone.Text= Person.Phone;
                txtAdresses.Text=Person.Address;
                txtNationalNo.Text= Person.NationalNo;

                if (Person.Gendor == 1)
                    rdoMale.Checked=true;
                else if (Person.Gendor == 0)
                    rdoFemale.Checked=true;

                cbCountry.SelectedValue = Person.NationalityCountryID;

                if (Person.ImagePath != "")
                {
                    pbPersonImage.ImageLocation = Person.ImagePath;
                    llRemoveImage.Visible = true;
                }
                else
                {
                    llRemoveImage.Visible = false;
                }

                dateTimePicker1.Value = Person.DateOfBirth;






            }




        }
        private void Add_Edit_PersonInfo_Load(object sender, EventArgs e)
        {
            LodeData();
        }


        private void btnSave_Click(object sender, EventArgs e)
        {

            if (!this.ValidateChildren())
            {
                AppMessageBox.Show("Some fields need your attention. Hover over the red icons to see what needs to be fixed.",
                    "Please check the form", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }


            Person.FirstName=txtFirest.Text;
            Person.SecondName=txtScound.Text;
            Person.ThirdName=txtThird.Text;
            Person.LastName=txtLast.Text;
            Person.Email=txtEmail.Text;
            Person.Phone=txtPhone.Text;
            Person.NationalNo=txtNationalNo.Text;
            Person.Address = txtAdresses.Text;

            if (rdoMale.Checked)
                Person.Gendor = 1;
            else if (rdoFemale.Checked)
                Person.Gendor = 0;

            Person.NationalityCountryID = (int)cbCountry.SelectedValue;

            if (!HandlePersonImage())
                return;

            Person.ImagePath = pbPersonImage.ImageLocation ?? "";

            Person.DateOfBirth = dateTimePicker1.Value;


            if (Person.Save())
            {
                AppMessageBox.Show("Data saved successfully.","Save", MessageBoxButtons.OK, MessageBoxIcon.Information);
                
                lblPersonID.Text = Person.PersonID.ToString();
                Mode=enMode.Update;
                lblTitel.Text = "Edit Person";
                pictureBox11.Image = Properties.Resources.Application_Types_64;

                // إرسال الـ ID بعد نجاح الحفظ
                DataBack?.Invoke(this, Person.PersonID);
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






        private void txtEmail_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtEmail.Text))
                return;

            if (!clsValidation.IsValidEmail(txtEmail.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtEmail, "Please enter a valid email address (e.g. name@example.com).");
            }
            else {
                errorProvider1.SetError(txtEmail, null);
            }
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
        private void txtNationalNo_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtNationalNo.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtNationalNo, "This field is required.");
                return;
            }
            else
                errorProvider1.SetError (txtNationalNo, null);


            if(txtNationalNo.Text != Person.NationalNo && clsPerson._IsPersonExistByNationalNo(txtNationalNo.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtNationalNo, "This national number is already used by another person.");
            }
            else
                errorProvider1.SetError(txtNationalNo,null);




        }
        private void txtPhone_Validating(object sender, CancelEventArgs e)
        {
            if (!clsValidation.IsValidPhone(txtPhone.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtPhone, "Please enter a valid phone number (7 to 15 digits).");
            }
            else
            {
                errorProvider1.SetError(txtPhone, "");
            }
        }


        private void rdoMale_CheckedChanged(object sender, EventArgs e)
        {
            if(rdoMale.Checked && llRemoveImage.Visible==false)
            pbPersonImage.Image = Properties.Resources.Male_512;
                
        }
        private void rdoFemale_CheckedChanged(object sender, EventArgs e)
        {
            if(rdoFemale.Checked && llRemoveImage.Visible == false)
            pbPersonImage.Image = Properties.Resources.Female_512;
        }

        


    }
}
