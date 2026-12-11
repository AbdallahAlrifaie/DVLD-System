using ContactsDataAccessLayer;
using System;
using System.Data;
using System.Data.SqlClient;

public class clsDriverData
{
    public static DataTable GetViewFromDrivers()
    {

        DataTable dt = new DataTable();
        SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

        string query = @"SELECT        dbo.Drivers.DriverID, dbo.Drivers.PersonID, dbo.People.NationalNo, dbo.People.FirstName + ' ' + dbo.People.SecondName + ' ' + ISNULL(dbo.People.ThirdName, '') + ' ' + dbo.People.LastName AS FullName, 
                         dbo.Drivers.CreatedDate,
                             (SELECT        COUNT(LicenseID) AS NumberOfActiveLicenses
                                FROM            dbo.Licenses
                                WHERE        (IsActive = 1) AND (DriverID = dbo.Drivers.DriverID)) AS NumberOfActiveLicenses
FROM            dbo.Drivers INNER JOIN
                         dbo.People ON dbo.Drivers.PersonID = dbo.People.PersonID";

        SqlCommand command = new SqlCommand(query, connection);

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
    public static DataTable GetAllLocalLicensesForDrivers(int DriverID)
    {

        DataTable dt = new DataTable();
        SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

        string query = @"SELECT        dbo.Licenses.LicenseID, dbo.Applications.ApplicationID, dbo.Licenses.LicenseClass, dbo.Licenses.IssueDate, dbo.Licenses.ExpirationDate, dbo.Licenses.IsActive
FROM            dbo.Licenses INNER JOIN
                         dbo.Applications ON dbo.Licenses.ApplicationID = dbo.Applications.ApplicationID
where Licenses.DriverID=@DriverID";

        SqlCommand command = new SqlCommand(query, connection);
        command.Parameters.AddWithValue("@DriverID", DriverID);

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
    public static DataTable GetAllInternationalLicensesForDrivers(int DriverID)
    {

        DataTable dt = new DataTable();
        SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

        string query = @"SELECT        InternationalLicenseID, ApplicationID, DriverID, IssuedUsingLocalLicenseID as LocalLicense, IssueDate, ExpirationDate, IsActive
FROM            InternationalLicenses
where InternationalLicenses.DriverID=@DriverID";

        SqlCommand command = new SqlCommand(query, connection);
        command.Parameters.AddWithValue("@DriverID", DriverID);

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

    public static bool GetDriverInfoByID(int DriverID, ref int PersonID,
        ref int CreatedByUserID, ref DateTime CreatedDate)
    {
        bool isFound = false;

        using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
        using (SqlCommand command = new SqlCommand("SELECT * FROM Drivers WHERE DriverID = @DriverID", connection))
        {
            command.Parameters.AddWithValue("@DriverID", DriverID);

            try
            {
                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        isFound = true;

                        PersonID = (int)reader["PersonID"];
                        CreatedByUserID = (int)reader["CreatedByUserID"];
                        CreatedDate = (DateTime)reader["CreatedDate"];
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

    public static bool GetDriverInfoByPersonID(int PersonID, ref int DriverID,
        ref int CreatedByUserID, ref DateTime CreatedDate)
    {
        bool isFound = false;

        using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
        using (SqlCommand command = new SqlCommand("SELECT * FROM Drivers WHERE PersonID = @PersonID", connection))
        {
            command.Parameters.AddWithValue("@PersonID", PersonID);

            try
            {
                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        isFound = true;

                        DriverID = (int)reader["DriverID"];
                        CreatedByUserID = (int)reader["CreatedByUserID"];
                        CreatedDate = (DateTime)reader["CreatedDate"];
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

    public static int AddNewDriver(int PersonID, int CreatedByUserID, DateTime CreatedDate)
    {
        //this function will return the new DriverID if succeeded and -1 if not.
        int DriverID = -1;

        SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

        string query = @"INSERT INTO Drivers (PersonID, CreatedByUserID, CreatedDate)
                         VALUES (@PersonID, @CreatedByUserID, @CreatedDate);
                         SELECT SCOPE_IDENTITY();";

        SqlCommand command = new SqlCommand(query, connection);

        command.Parameters.AddWithValue("@PersonID", PersonID);
        command.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);
        command.Parameters.AddWithValue("@CreatedDate", CreatedDate);

        try
        {
            connection.Open();

            object result = command.ExecuteScalar();

            if (result != null && int.TryParse(result.ToString(), out int insertedID))
            {
                DriverID = insertedID;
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

        return DriverID;
    }

    public static bool UpdateDriver(int DriverID, int PersonID, int CreatedByUserID)
    {
        int rowsAffected = 0;
        SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

        string query = @"Update Drivers
                         set PersonID = @PersonID,
                             CreatedByUserID = @CreatedByUserID
                         where DriverID = @DriverID";

        SqlCommand command = new SqlCommand(query, connection);

        command.Parameters.AddWithValue("@DriverID", DriverID);
        command.Parameters.AddWithValue("@PersonID", PersonID);
        command.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);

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

    public static bool IsDriverExistByPersonId(int personId)
    {
        bool isFound = false;

        SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

        string query = "select found=1 from Drivers\r\nwhere Drivers.PersonID=@personId";

        SqlCommand command = new SqlCommand(query, connection);

        command.Parameters.AddWithValue("@personId", personId);

        try
        {
            connection.Open();
            SqlDataReader reader = command.ExecuteReader();

            isFound = reader.HasRows;

            reader.Close();
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
            isFound = false;
        }
        finally
        {
            connection.Close();
        }

        return isFound;
    }
}