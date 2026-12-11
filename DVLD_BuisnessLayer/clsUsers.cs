using DVLD_DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_BuisnessLayer
{
    public class clsUsers
    {

        enum enMode { AddNew = 0, Update = 1 }
        enMode Mode = enMode.AddNew;

        public int UserID { get; set; }
        public int PersonID { get; set; }

        public clsPerson PersonInfo;
        public string UserName { get; set; }
        public string Password { get; set; }
        public bool IsActive { get; set; }

        public clsUsers()
        {
            UserID = -1;
            PersonID = -1;
            UserName = "";
            Password = "";
            IsActive = true;

            Mode = enMode.AddNew;
        }

        public clsUsers(int UserID, int PersonID, string UserName,string Password, bool IsActive)
        {
            this.UserID = UserID;
            this.PersonID = PersonID;
            this.UserName = UserName;
            this.Password = Password;
            this.IsActive = IsActive;
            this.PersonInfo = clsPerson.Find(PersonID);

            Mode = enMode.Update;
        }

        public static DataTable _GetAllUsers()
        {
            return clsUsersData.GetAllUsers();
        }

        public static clsUsers _FindByUserId(int UserID)
        {

            
            int PersonID = -1;
            string UserName = "";
            string Password = "";
            bool IsActive = false;

            if (clsUsersData.GetUserInfoByUserID(UserID, ref PersonID, ref UserName, ref Password ,ref IsActive))

                return new clsUsers(UserID, PersonID, UserName, Password, IsActive);

            else
                return null;
        }
        public static clsUsers _FindByPersonId(int PersonID)
        {


            int UserID = -1;
            string UserName = "";
            string Password = "";
            bool IsActive = false;

            if (clsUsersData.GetUserInfoByPersonID(PersonID, ref UserID, ref UserName, ref Password, ref IsActive))

                return new clsUsers(UserID, PersonID, UserName, Password, IsActive);

            else
                return null;
        }
        public static clsUsers _FindByUserNameAndPassword(string UserName,string Password)
        {

            int UserID = -1;
            int PersonID = -1;
            bool IsActive = false;

            if (clsUsersData.GetUserInfoByUserNameAndPassword( UserName, Password , ref UserID, ref PersonID, ref IsActive))

                return new clsUsers(UserID, PersonID, UserName, Password, IsActive);

            else
                return null;
        }


        private bool _AddNewUser()
        {
            this.UserID=clsUsersData.AddNewUser(this.PersonID, this.UserName, this.Password,this.IsActive);

            if(UserID == -1)
                return false;
            else 
                return true;
            
        }
        private bool _UpdateUser()
        {
            return clsUsersData.UpdateUser(this.UserID, this.PersonID, this.UserName, this.Password, this.IsActive);
               
        }
        public static bool _DeleteUser(int UserID)
        {
            return clsUsersData.DeleteUser(UserID);

        }
        public bool Save()
        {


            switch (Mode)
            {

                case enMode.AddNew:
                    if (_AddNewUser())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }


                case enMode.Update:
                    return _UpdateUser();

            }



            return false;
        }

        public static bool _IsUserExistByUserId(int UserID)
        {
            return clsUsersData.IsUserExistByUserId(UserID);
        }
        public static bool _IsUserExistByUserName(string UsarName)
        {
            return clsUsersData.IsUserExistByUserName(UsarName);
        }
        public static bool _IsUserExistForPersonId(int PersonID)
        {
            return clsUsersData.IsUserExistForPersonId(PersonID);
        }

        public static bool _ChangePassword(int UserID,string NewPassword)
        {
            return clsUsersData.ChangePassword(UserID, NewPassword);
        }

    }
}
