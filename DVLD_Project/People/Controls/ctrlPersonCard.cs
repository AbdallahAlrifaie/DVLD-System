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

namespace DVLD_Project.People.Controls
{
    public partial class ctrlPersonCard : UserControl
    {
        int PersonID=-1;
        clsPerson Person;
        public ctrlPersonCard()
        {
            InitializeComponent();
        }

        public int PersonId
        {
            get { return PersonID; }
        }

        public clsPerson PersonInfo
        {
            get {  return Person; }
        }





        public void LodePersonInfo(int PersonId)
        {
            Person = clsPerson.Find(PersonId);
            
            if (Person == null)
            {
                AppMessageBox.Show("No person information was found.","Error",MessageBoxButtons.OK,MessageBoxIcon.Error);
                return;
            }
            else
                PersonID = Person.PersonID;
                llEditPerson.Visible = true;

            FillCardWithData();

        }
        public void LodePersonInfo(string NationalNo)
        {
            Person = clsPerson.Find(NationalNo);

            if (Person == null)
            {
                AppMessageBox.Show("No person information was found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                
                return;
            }
            else
                PersonID = Person.PersonID;
                llEditPerson.Visible = true;

            FillCardWithData();

        }
        private void FillCardWithData()
        {
            lblPersonId.Text = Person.PersonID.ToString();

            string c;
            if (string.IsNullOrEmpty(Person.ThirdName))
                 c="";
            else
                c = " ";

            lblName.Text = Person.FirstName + " " + Person.SecondName + c + Person.ThirdName + " " + Person.LastName;

            lblEmail.Text = Person.Email;
            lblPhone.Text = Person.Phone;
            lblAdresses.Text = Person.Address;
            lblNathionalNo.Text = Person.NationalNo;

            if (Person.Gendor == 1)
                lblGendor.Text = "Male";
            else if (Person.Gendor == 0)
                lblGendor.Text = "Female";

            lblCountry.Text = clsCountry.Find(Person.NationalityCountryID).CountryName;

            lblDateOfBarth.Text = Person.DateOfBirth.ToShortDateString().ToString();

            LodeImageInfo();
        }
        private void LodeImageInfo()
        {
            string Image = Person.ImagePath;
            if (Image != "")

                if(File.Exists(Image))
                    {
                        pbPersonImage.ImageLocation = Image;
                    }
                else
                    AppMessageBox.Show("The image file could not be found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

           

                if (Person.Gendor == 1)
                    pbPersonImage.Image = Properties.Resources.Male_512;
                else if (Person.Gendor == 0)
                    pbPersonImage.Image = Properties.Resources.Female_512;
            
        }


        private void llEditPerson_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmAddUpdatePerson form = new frmAddUpdatePerson(PersonId);
            form.ShowDialog();
            LodePersonInfo(PersonId);
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void groupBox1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
