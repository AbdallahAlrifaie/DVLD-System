using DVLD_DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_BuisnessLayer
{
    public class clsTestTypes
    {
        public enum enMode { AddNew = 0, Update = 1 }
        public enMode Mode = enMode.AddNew;

        public enum enTestType { VisionTest=1, WrittenTest=2, StreetTest=3 }

        public clsTestTypes.enTestType TestTypeID { get; set; }
        public string TestTypeTitle { get; set; }
        public string TestTypeDescription { get; set; }
        public float TestTypeFees { get; set; }

        public clsTestTypes()
        {
            TestTypeID = enTestType.VisionTest;
            TestTypeTitle = "";
            TestTypeDescription = "";
            TestTypeFees = 0;

            Mode = enMode.AddNew;
        }

        public clsTestTypes(clsTestTypes.enTestType TestTypeID, string TestTypeTitle, string TestTypeDescription, float TestTypeFees)
        {
            this.TestTypeID = TestTypeID;
            this.TestTypeTitle = TestTypeTitle;
            this.TestTypeDescription = TestTypeDescription;
            this.TestTypeFees = TestTypeFees;

            Mode = enMode.Update;
        }


        public static DataTable _GetAllTestTypes()
        {
            return clsTestTypesData.GetAllTestTypes();
        }

        private bool _UpdateTestTypes()
        {
            return clsTestTypesData.UpdateTestTypes((int)this.TestTypeID,this.TestTypeTitle,this.TestTypeDescription,this.TestTypeFees);
        }

        public static clsTestTypes _FindTestTypesByID(clsTestTypes.enTestType TestTypeID)
        {
            string TestTypeTitle = "";
            string TestTypeDescription = "";
            float TestTypeFees = 0;

            if (clsTestTypesData.GetTestTypesInfoByID((int)TestTypeID, ref TestTypeTitle, ref TestTypeDescription,ref TestTypeFees))
            {
                return new clsTestTypes(TestTypeID, TestTypeTitle, TestTypeDescription, TestTypeFees);
            }
            else
            {
                return null;
            }
        }

        private bool _AddNewTestTypes()
        {
            this.TestTypeID =(clsTestTypes.enTestType)clsTestTypesData.AddNewTestTypes(this.TestTypeTitle, this.TestTypeDescription,this.TestTypeFees);

            if (this.TestTypeID != null)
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
                    if (_AddNewTestTypes())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }


                case enMode.Update:
                    return _UpdateTestTypes();

            }



            return false;
        }

    }
}
