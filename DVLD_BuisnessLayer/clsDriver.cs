using DVLD_BuisnessLayer;
using System;
using System.Data;

public class clsDriver
{
    public enum enMode { AddNew = 0, Update = 1 }
    public enMode Mode = enMode.AddNew;

    public int DriverID { get; set; }
    public int PersonID { get; set; }
    public clsPerson PersonInfo;
    public int CreatedByUserID { get; set; }
    public clsUsers UserInfo;
    public DateTime CreatedDate { get; set; }

    // كونستركتر عادي (وضع الإضافة)
    public clsDriver()
    {
        this.DriverID = -1;
        this.PersonID = -1;
        this.CreatedByUserID = -1;
        this.CreatedDate = DateTime.Now;

        Mode = enMode.AddNew;
    }

    // كونستركتر بالمتغيرات (وضع التحديث)
    private clsDriver(int DriverID, int PersonID, int CreatedByUserID, DateTime CreatedDate)
    {
        this.DriverID = DriverID;
        this.PersonID = PersonID;
        PersonInfo = clsPerson.Find(PersonID);
        this.CreatedByUserID = CreatedByUserID;
        UserInfo = clsUsers._FindByUserId(CreatedByUserID);
        this.CreatedDate = CreatedDate;

        Mode = enMode.Update;
    }

    private bool _AddNewDriver()
    {
        this.DriverID = clsDriverData.AddNewDriver(this.PersonID, this.CreatedByUserID, this.CreatedDate);

        return (this.DriverID != -1);
    }

    private bool _UpdateDriver()
    {
        return clsDriverData.UpdateDriver(this.DriverID, this.PersonID, this.CreatedByUserID);
    }

    public bool Save()
    {
        switch (Mode)
        {
            case enMode.AddNew:
                if (_AddNewDriver())
                {
                    Mode = enMode.Update;
                    return true;
                }
                return false;

            case enMode.Update:
                return _UpdateDriver();
        }
        return false;
    }

    public static clsDriver FindByDriverID(int DriverID)
    {
        int PersonID = -1, CreatedByUserID = -1;
        DateTime CreatedDate = DateTime.Now;

        if (clsDriverData.GetDriverInfoByID(DriverID, ref PersonID,
            ref CreatedByUserID, ref CreatedDate))
        {
            return new clsDriver(DriverID, PersonID, CreatedByUserID, CreatedDate);
        }
        else
            return null;
    }

    public static clsDriver FindByPersonID(int PersonID)
    {
        int DriverID = -1, CreatedByUserID = -1;
        DateTime CreatedDate = DateTime.Now;

        if (clsDriverData.GetDriverInfoByPersonID(PersonID, ref DriverID,
            ref CreatedByUserID, ref CreatedDate))
        {
            return new clsDriver(DriverID, PersonID, CreatedByUserID, CreatedDate);
        }
        else
            return null;
    }

    public static DataTable _GetViewFromDrivers()
    {
        return clsDriverData.GetViewFromDrivers();
    }
    public static DataTable _GetAllLocalLicensesForDrivers(int DriverID)
    {
        return clsDriverData.GetAllLocalLicensesForDrivers(DriverID);
    }
    public static DataTable _GetAllInternationalLicensesForDrivers(int DriverID)
    {
        return clsDriverData.GetAllInternationalLicensesForDrivers(DriverID);
    }
    public static bool _IsDriverExistByPersonId(int PersonID)
    {
        return clsDriverData.IsDriverExistByPersonId(PersonID);
    }


}