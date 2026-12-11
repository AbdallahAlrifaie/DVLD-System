using System;
using System.Data;
using DVLD_BuisnessLayer;

public class clsTestAppointment
{
    public enum enMode { AddNew = 0, Update = 1 }
    public enMode Mode = enMode.AddNew;

    public int TestAppointmentID { get; set; }
    public clsTestTypes.enTestType TestTypeID { get; set; }
    public int LocalDrivingLicenseApplicationID { get; set; }
    public clsLocalDrivingLicenseApplication LocalDrivingLicenseApplicationinfo;
    public DateTime AppointmentDate { get; set; }
    public float PaidFees { get; set; }
    public int CreatedByUserID { get; set; }
    public clsUsers UserInfo;
    public bool IsLocked { get; set; }

    public int RetakeTestApplicationID { get; set; }
    public clsApplication RetakeTestApplicationInfo;

    // كونستركتر عادي (وضع الإضافة)
    public clsTestAppointment()
    {
        this.TestAppointmentID = -1;
        this.TestTypeID = clsTestTypes.enTestType.VisionTest;
        this.LocalDrivingLicenseApplicationID = -1;
        this.AppointmentDate = DateTime.Now;
        this.PaidFees = 0;
        this.CreatedByUserID = -1;
        this.IsLocked = false;
        this.RetakeTestApplicationID= -1;

        Mode = enMode.AddNew;
    }

    // كونستركتر بالمتغيرات (وضع التحديث)
    private clsTestAppointment(int TestAppointmentID, clsTestTypes.enTestType TestTypeID,
        int LocalDrivingLicenseApplicationID, DateTime AppointmentDate,
        float PaidFees, int CreatedByUserID, bool IsLocked, int RetakeTestApplicationID)
    {
        this.TestAppointmentID = TestAppointmentID;
        this.TestTypeID = TestTypeID;
        this.LocalDrivingLicenseApplicationID = LocalDrivingLicenseApplicationID;
        this.LocalDrivingLicenseApplicationinfo=clsLocalDrivingLicenseApplication.FindByLocalDrivingLicenseAppID(this.LocalDrivingLicenseApplicationID);
        this.AppointmentDate = AppointmentDate;
        this.PaidFees = PaidFees;
        this.CreatedByUserID = CreatedByUserID;
        this.UserInfo=clsUsers._FindByUserId(this.CreatedByUserID);
        this.IsLocked = IsLocked;
        this.RetakeTestApplicationID = RetakeTestApplicationID;
        this.RetakeTestApplicationInfo = clsApplication._FindBaseApplication(RetakeTestApplicationID);

        Mode = enMode.Update;
    }

    private bool _AddNewTestAppointment()
    {
        this.TestAppointmentID = clsTestAppointmentData.AddNewTestAppointment(
            (int)this.TestTypeID, this.LocalDrivingLicenseApplicationID,
            this.AppointmentDate, this.PaidFees, this.CreatedByUserID,this.RetakeTestApplicationID);

        return (this.TestAppointmentID != -1);
    }

    private bool _UpdateTestAppointment()
    {
        return clsTestAppointmentData.UpdateTestAppointment(
            this.TestAppointmentID, (int)this.TestTypeID, this.LocalDrivingLicenseApplicationID,
            this.AppointmentDate, this.PaidFees, this.CreatedByUserID, this.IsLocked,this.RetakeTestApplicationID);
    }

    public bool Save()
    {
        switch (Mode)
        {
            case enMode.AddNew:
                if (_AddNewTestAppointment())
                {
                    Mode = enMode.Update;
                    return true;
                }
                return false;

            case enMode.Update:
                return _UpdateTestAppointment();
        }
        return false;
    }

    public static clsTestAppointment Find(int TestAppointmentID)
    {
        int TestTypeID = 1;
        int RetakeTestApplicationID = -1;
        int LocalDrivingLicenseApplicationID = -1;
        int CreatedByUserID = -1;
        DateTime AppointmentDate = DateTime.Now;
        float PaidFees = 0;
        bool IsLocked = false;

        if (clsTestAppointmentData.GetTestAppointmentInfoByAppointmentID(TestAppointmentID, ref TestTypeID,
            ref LocalDrivingLicenseApplicationID, ref AppointmentDate,
            ref PaidFees, ref CreatedByUserID, ref IsLocked, ref RetakeTestApplicationID))
        {
            return new clsTestAppointment(TestAppointmentID, (clsTestTypes.enTestType)TestTypeID,
                LocalDrivingLicenseApplicationID, AppointmentDate,
                PaidFees, CreatedByUserID, IsLocked, RetakeTestApplicationID);
        }
        else
            return null;
    }

    public static DataTable _GetViewFromTestAppointmentsByLocalDrivingAppIDAndTestType(int LocalDrivingLicenseApplicationID,int TestType)
    {
        return clsTestAppointmentData.GetViewFromTestAppointmentsByLocalDrivingAppIDAndTestType(LocalDrivingLicenseApplicationID, TestType);
    }

    public static DataTable GetApplicationTestAppointmentsPerTestType(int LocalDrivingLicenseApplicationID, int TestTypeID)
    {
        return clsTestAppointmentData.GetApplicationTestAppointmentsPerTestType(LocalDrivingLicenseApplicationID, TestTypeID);
    }

    public bool _UpdateLockedToTrue()
    {
        return clsTestAppointmentData.UpdateLockedToTrue(this.LocalDrivingLicenseApplicationID,(int)this.TestTypeID);
    }
    public bool _UpdateLockedToFalse()
    {
        return clsTestAppointmentData.UpdateLockedToFalse(this.LocalDrivingLicenseApplicationID, (int)this.TestTypeID);
    }
}