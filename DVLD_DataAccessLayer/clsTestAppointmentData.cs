using System;
using System.Data;
using System.Data.SqlClient;
using ContactsDataAccessLayer;

public class clsTestAppointmentData
{
    public static DataTable GetViewFromTestAppointmentsByLocalDrivingAppIDAndTestType(int LocalDrivingLicenseApplicationID,int TestType)
    {

        DataTable dt = new DataTable();
        SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

        string query = @"SELECT        TestAppointmentID, AppointmentDate, PaidFees, IsLocked
                        FROM            dbo.TestAppointments
                        where TestAppointments.LocalDrivingLicenseApplicationID=@LocalDrivingLicenseApplicationID and TestAppointments.TestTypeID=@TestType";

        SqlCommand command = new SqlCommand(query, connection);


        command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplicationID);
        command.Parameters.AddWithValue("@TestType", TestType);

        try
        {
            connection.Open();

            SqlDataReader reader = command.ExecuteReader();

            if (reader.HasRows)
            {
                dt.Load(reader);
            }

            reader.Close();
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
        finally
        {
            connection.Close();
        }

        return dt;
    }

    public static DataTable GetApplicationTestAppointmentsPerTestType(int LocalDrivingLicenseApplicationID, int TestTypeID)
    {

        DataTable dt = new DataTable();
        SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

        string query = @"SELECT TestAppointmentID, AppointmentDate, PaidFees, IsLocked
                         FROM TestAppointments
                         WHERE LocalDrivingLicenseApplicationID = @LocalDrivingLicenseApplicationID
                         AND TestTypeID = @TestTypeID
                         ORDER BY TestAppointmentID DESC";

        SqlCommand command = new SqlCommand(query, connection);

        command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplicationID);
        command.Parameters.AddWithValue("@TestTypeID", TestTypeID);

        try
        {
            connection.Open();

            SqlDataReader reader = command.ExecuteReader();

            if (reader.HasRows)
            {
                dt.Load(reader);
            }

            reader.Close();
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
        finally
        {
            connection.Close();
        }

        return dt;
    }

    public static bool GetTestAppointmentInfoByAppointmentID(int TestAppointmentID, ref int TestTypeID,
        ref int LocalDrivingLicenseApplicationID, ref DateTime AppointmentDate,
        ref float PaidFees, ref int CreatedByUserID, ref bool IsLocked,ref int RetakeTestApplicationID)
    {
        bool isFound = false;

        using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
        using (SqlCommand command = new SqlCommand("SELECT * FROM TestAppointments WHERE TestAppointmentID = @TestAppointmentID", connection))
        {
            command.Parameters.AddWithValue("@TestAppointmentID", TestAppointmentID);

            try
            {
                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        isFound = true;

                        TestTypeID = (int)reader["TestTypeID"];
                        LocalDrivingLicenseApplicationID = (int)reader["LocalDrivingLicenseApplicationID"];
                        AppointmentDate = (DateTime)reader["AppointmentDate"];
                        PaidFees = Convert.ToSingle( reader["PaidFees"]);
                        CreatedByUserID = (int)reader["CreatedByUserID"];
                        IsLocked = (bool)reader["IsLocked"];

                        if (reader["RetakeTestApplicationID"] == DBNull.Value)
                            RetakeTestApplicationID = -1;
                        else
                            RetakeTestApplicationID = (int)reader["RetakeTestApplicationID"];
                        
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
                isFound = false;
            }
        }

        return isFound;
    }



    public static int AddNewTestAppointment(int TestTypeID, int LocalDrivingLicenseApplicationID,
        DateTime AppointmentDate, float PaidFees, int CreatedByUserID, int RetakeTestApplicationID)
    {
        //this function will return the new TestAppointmentID if succeeded and -1 if not.
        int TestAppointmentID = -1;

        SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

        string query = @"INSERT INTO TestAppointments (TestTypeID, LocalDrivingLicenseApplicationID,
                                                       AppointmentDate, PaidFees, CreatedByUserID, IsLocked,RetakeTestApplicationID)
                         VALUES (@TestTypeID, @LocalDrivingLicenseApplicationID,
                                 @AppointmentDate, @PaidFees, @CreatedByUserID,0,@RetakeTestApplicationID);
                         SELECT SCOPE_IDENTITY();";

        SqlCommand command = new SqlCommand(query, connection);

        command.Parameters.AddWithValue("@TestTypeID", TestTypeID);
        command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplicationID);
        command.Parameters.AddWithValue("@AppointmentDate", AppointmentDate);
        command.Parameters.AddWithValue("@PaidFees", PaidFees);
        command.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);
       
        if (RetakeTestApplicationID != -1)
            command.Parameters.AddWithValue("@RetakeTestApplicationID", RetakeTestApplicationID);
        else
            command.Parameters.AddWithValue("@RetakeTestApplicationID", System.DBNull.Value);



        try
        {
            connection.Open();

            object result = command.ExecuteScalar();

            if (result != null && int.TryParse(result.ToString(), out int insertedID))
            {
                TestAppointmentID = insertedID;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
        finally
        {
            connection.Close();
        }

        return TestAppointmentID;
    }

    public static bool UpdateTestAppointment(int TestAppointmentID, int TestTypeID,
        int LocalDrivingLicenseApplicationID, DateTime AppointmentDate,
        float PaidFees, int CreatedByUserID, bool IsLocked,int RetakeTestApplicationID)
    {
        int rowsAffected = 0;
        SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

        string query = @"Update TestAppointments
                         set TestTypeID = @TestTypeID,
                             LocalDrivingLicenseApplicationID = @LocalDrivingLicenseApplicationID,
                             AppointmentDate = @AppointmentDate,
                             PaidFees = @PaidFees,
                             CreatedByUserID = @CreatedByUserID,
                             IsLocked = @IsLocked,
                             RetakeTestApplicationID=@RetakeTestApplicationID
                         where TestAppointmentID = @TestAppointmentID";

        SqlCommand command = new SqlCommand(query, connection);

        command.Parameters.AddWithValue("@TestAppointmentID", TestAppointmentID);
        command.Parameters.AddWithValue("@TestTypeID", TestTypeID);
        command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplicationID);
        command.Parameters.AddWithValue("@AppointmentDate", AppointmentDate);
        command.Parameters.AddWithValue("@PaidFees", PaidFees);
        command.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);
        command.Parameters.AddWithValue("@IsLocked", IsLocked);

        if(RetakeTestApplicationID!=-1)
            command.Parameters.AddWithValue("@RetakeTestApplicationID", RetakeTestApplicationID);
        else
            command.Parameters.AddWithValue("@RetakeTestApplicationID", System.DBNull.Value);

        try
        {
            connection.Open();
            rowsAffected = command.ExecuteNonQuery();
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
            return false;
        }
        finally
        {
            connection.Close();
        }

        return (rowsAffected > 0);
    }

    public static bool UpdateLockedToTrue(int LocalDrivingLicenseApplicationID, int TestTypeID)
    {
        int rowsAffected = 0;
        SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

        string query = @"Update TestAppointments
                         set IsLocked=1
                         where LocalDrivingLicenseApplicationID=@LocalDrivingLicenseApplicationID and TestTypeID=@TestTypeID";

        SqlCommand command = new SqlCommand(query, connection);

        command.Parameters.AddWithValue("@TestTypeID", TestTypeID);
        command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplicationID);


        try
        {
            connection.Open();
            rowsAffected = command.ExecuteNonQuery();
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
            return false;
        }
        finally
        {
            connection.Close();
        }

        return (rowsAffected > 0);
    }
    public static bool UpdateLockedToFalse(int LocalDrivingLicenseApplicationID, int TestTypeID)
    {
        int rowsAffected = 0;
        SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

        string query = @"Update TestAppointments
                         set IsLocked=0
                         where LocalDrivingLicenseApplicationID=@LocalDrivingLicenseApplicationID and TestTypeID=@TestTypeID";

        SqlCommand command = new SqlCommand(query, connection);

        command.Parameters.AddWithValue("@TestTypeID", TestTypeID);
        command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplicationID);


        try
        {
            connection.Open();
            rowsAffected = command.ExecuteNonQuery();
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
            return false;
        }
        finally
        {
            connection.Close();
        }

        return (rowsAffected > 0);
    }
}