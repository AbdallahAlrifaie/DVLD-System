using DVLD_DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlTypes;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_BuisnessLayer
{
    public class clsApplicationTypes
    {
        enum enMode { AddNew = 0, Update = 1 }
        enMode Mode = enMode.AddNew;
        public int ApplicationTypeID { get; set; }
        public string ApplicationTypeTitle { get; set; }
        public float ApplicationFees { get; set; }

        public clsApplicationTypes()
        {
            ApplicationTypeID = -1;
            ApplicationTypeTitle = "";
            ApplicationFees = 0;

            Mode= enMode.AddNew;
        }

        public clsApplicationTypes(int applicationTypeID, string ApplicationTypeTitle, float ApplicationFees)
        {
            this.ApplicationTypeID = applicationTypeID;
            this.ApplicationTypeTitle = ApplicationTypeTitle;
            this.ApplicationFees = ApplicationFees;

            Mode= enMode.Update;
        }


        public static DataTable _GetAllApplicationTypes()
        {
            return clsApplicationTypesData.GetAllApplicationTypes();
        }

        private bool _UpdateApplicationTypes()
        {
            return clsApplicationTypesData.UpdateApplicationTypes(this.ApplicationTypeID,this.ApplicationTypeTitle,this.ApplicationFees);
        }

        public static clsApplicationTypes _FindApplicationTypesByID(int applicationTypeID)
        {
            string ApplicationTypeTitle = "";
            float ApplicationFees= 0;

            if (clsApplicationTypesData.GetApplicationTypesInfoByID(applicationTypeID,ref ApplicationTypeTitle,ref ApplicationFees))
            {
                return new clsApplicationTypes(applicationTypeID, ApplicationTypeTitle, ApplicationFees);
            }
            else
            {
                return null;
            }
        }

        private bool _AddNewApplicationTypes()
        {
            this.ApplicationTypeID = clsApplicationTypesData.AddNewApplicationTypes(this.ApplicationTypeTitle, this.ApplicationFees);

            if (this.ApplicationTypeID != -1)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public bool Save()
        {


            switch (Mode)
            {

                case enMode.AddNew:
                    if (_AddNewApplicationTypes())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }


                case enMode.Update:
                    return _UpdateApplicationTypes();

            }



            return false;
        }

    }
}
