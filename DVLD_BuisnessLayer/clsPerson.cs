using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DVLD_DataAccessLayer;

namespace DVLD_BuisnessLayer
{
    public class clsPerson
    {

        enum enMode {AddNew = 0, Update = 1}
        enMode Mode = enMode.AddNew;

        public int PersonID { get; set; }
        public string NationalNo { get; set; }
        public string FirstName { get; set; }
        public string SecondName { get; set; }
        public string ThirdName { get; set; }
        public string LastName { get; set; }
        public DateTime DateOfBirth { get; set; }
        public short Gendor {  get; set; }
        public string Address { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public int NationalityCountryID { get; set; }
        public string ImagePath { get; set; }

        public clsCountry Countryinfo { get; set; }



        public clsPerson() {
            PersonID = -1;
            NationalNo = "";
            FirstName = "";
            SecondName = "";
            ThirdName = "";
            LastName = "";
            DateOfBirth = DateTime.Now ;
            Gendor = -1;
            Address = "";
            Phone = "";
            Email = "";
            NationalityCountryID = -1;
            ImagePath = "";

            Mode = enMode.AddNew;
        }



        public clsPerson(int PersonID, string NationalNo, string FirstName, string SecondName, string ThirdName, string LastName
            , DateTime DateOfBirth, short Gendor, string Address, string Phone, string Email, int NationalityCountryID, string ImagePath) { 
        


            this.PersonID = PersonID;
            this.NationalNo = NationalNo;
            this.FirstName = FirstName;
            this.SecondName = SecondName;
            this.ThirdName = ThirdName;
            this.LastName = LastName;
            this.DateOfBirth = DateOfBirth;
            this.Gendor = Gendor;
            this.Address = Address;
            this.Phone = Phone;
            this.Email = Email;
            this. NationalityCountryID = NationalityCountryID;
            this.ImagePath = ImagePath;

            this.Countryinfo = clsCountry.Find(NationalityCountryID); 

               Mode = enMode.Update;
        }



        public static DataTable _GetAllPeople()
        {
            return clsPersonData.GetAllPeople();
        }

        public static clsPerson Find(int PersonID)
        {

            string NationalNo = "";
            string FirstName = "";
            string SecondName = "";
            string ThirdName = "";
            string LastName = "";
            DateTime DateOfBirth = DateTime.Now;
            short Gendor = -1;
            string Address = "";
            string Phone = "";
            string Email = "";
            int NationalityCountryID = -1;
            string ImagePath = "";
            

            if (clsPersonData.GetPersonInfoByID( PersonID, ref  NationalNo, ref  FirstName,
            ref  SecondName, ref  ThirdName, ref  LastName,
            ref  DateOfBirth, ref  Gendor, ref  Address, ref  Phone, ref
             Email, ref  NationalityCountryID, ref  ImagePath))

                return new clsPerson(PersonID,  NationalNo,  FirstName,  SecondName,  ThirdName,  LastName
            ,DateOfBirth,  Gendor,  Address,  Phone,  Email,  NationalityCountryID,  ImagePath);

            else
                return null;
        }

        public static clsPerson Find(string NationalNo)
        {

            int PersonID = -1;
            string FirstName = "";
            string SecondName = "";
            string ThirdName = "";
            string LastName = "";
            DateTime DateOfBirth = DateTime.Now;
            short Gendor = -1;
            string Address = "";
            string Phone = "";
            string Email = "";
            int NationalityCountryID = -1;
            string ImagePath = "";


            if (clsPersonData.GetPersonInfoByNationalNo(NationalNo, ref PersonID, ref FirstName,
            ref SecondName, ref ThirdName, ref LastName,
            ref DateOfBirth, ref Gendor, ref Address, ref Phone, ref
             Email, ref NationalityCountryID, ref ImagePath))

                return new clsPerson(PersonID, NationalNo, FirstName, SecondName, ThirdName, LastName
            , DateOfBirth, Gendor, Address, Phone, Email, NationalityCountryID, ImagePath);

            else
                return null;
        }

        private bool _AddNewPerson()
        { 

            this.PersonID = clsPersonData.AddNewPerson(this.NationalNo, this.FirstName,this.SecondName,
                this.ThirdName, this.LastName, this.DateOfBirth,this.Gendor, this.Address,
                this.Phone, this.Email,this.NationalityCountryID,this.ImagePath);

            return (this.PersonID != -1);
        }

        private bool _UpdatePerson()
        {

            return clsPersonData.UpdatePerson(this.PersonID,this.NationalNo, this.FirstName, this.SecondName,
                this.ThirdName, this.LastName, this.DateOfBirth, this.Gendor, this.Address,
                this.Phone, this.Email, this.NationalityCountryID, this.ImagePath);

        }

        public static bool _DeletePerson(int PersonID)
        {
            return clsPersonData.DeletePerson(PersonID);
        }

        public static bool _IsPersonExistById(int PersonID)
        {
            return clsPersonData.IsPersonExistById(PersonID);
        }

        public static bool _IsPersonExistByNationalNo(string NationalNo)
        {
            return clsPersonData.IsPersonExistByNationalNo(NationalNo);
        }

        public bool Save()
        {


            switch (Mode) {

                case enMode.AddNew:
                    if (_AddNewPerson())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }


                case enMode.Update:
                    return _UpdatePerson();

            }



            return false;
        }






    }
}
