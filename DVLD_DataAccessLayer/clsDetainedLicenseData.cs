using ContactsDataAccessLayer;
using System;
using System.Data;
using System.Data.SqlClient;

public class clsDetainedLicenseData
{
    public static DataTable GetDetainedLicensesView()
    {

        DataTable dt = new DataTable();
        SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

        string query = @"select * from DetainedLicenses_View
                         ORDER BY IsReleased, DetainID DESC";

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

    public static bool GetDetainedLicenseInfoByID(int DetainID, ref int LicenseID,
        ref DateTime DetainDate, ref decimal FineFees, ref int CreatedByUserID,
        ref bool IsReleased, ref DateTime ReleaseDate,
        ref int ReleasedByUserID, ref int ReleaseApplicationID)
    {
        bool isFound = false;

        using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
        using (SqlCommand command = new SqlCommand("SELECT * FROM DetainedLicenses WHERE DetainID = @DetainID", connection))
        {
            command.Parameters.AddWithValue("@DetainID", DetainID);

            try
            {
                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        isFound = true;

                        LicenseID = (int)reader["LicenseID"];
                        DetainDate = (DateTime)reader["DetainDate"];
                        FineFees = (decimal)reader["FineFees"];
                        CreatedByUserID = (int)reader["CreatedByUserID"];
                        IsReleased = (bool)reader["IsReleased"];

                        // الأعمدة الثلاثة الأخيرة تقبل NULL
                        if (reader["ReleaseDate"] == DBNull.Value)
                            ReleaseDate = DateTime.MaxValue;
                        else
                            ReleaseDate = (DateTime)reader["ReleaseDate"];

                        if (reader["ReleasedByUserID"] == DBNull.Value)
                            ReleasedByUserID = -1;
                        else
                            ReleasedByUserID = (int)reader["ReleasedByUserID"];

                        if (reader["ReleaseApplicationID"] == DBNull.Value)
                            ReleaseApplicationID = -1;
                        else
                            ReleaseApplicationID = (int)reader["ReleaseApplicationID"];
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

    // آخر احتجاز لرخصة معينة
    public static bool GetDetainedLicenseInfoByLicenseID(int LicenseID, ref int DetainID,
        ref DateTime DetainDate, ref decimal FineFees, ref int CreatedByUserID,
        ref bool IsReleased, ref DateTime ReleaseDate,
        ref int ReleasedByUserID, ref int ReleaseApplicationID)
    {
        bool isFound = false;

        using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
        using (SqlCommand command = new SqlCommand(
            "SELECT TOP 1 * FROM DetainedLicenses WHERE LicenseID = @LicenseID ORDER BY DetainID DESC", connection))
        {
            command.Parameters.AddWithValue("@LicenseID", LicenseID);

            try
            {
                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        isFound = true;

                        DetainID = (int)reader["DetainID"];
                        DetainDate = (DateTime)reader["DetainDate"];
                        FineFees = (decimal)reader["FineFees"];
                        CreatedByUserID = (int)reader["CreatedByUserID"];
                        IsReleased = (bool)reader["IsReleased"];

                        if (reader["ReleaseDate"] == DBNull.Value)
                            ReleaseDate = DateTime.MaxValue;
                        else
                            ReleaseDate = (DateTime)reader["ReleaseDate"];

                        if (reader["ReleasedByUserID"] == DBNull.Value)
                            ReleasedByUserID = -1;
                        else
                            ReleasedByUserID = (int)reader["ReleasedByUserID"];

                        if (reader["ReleaseApplicationID"] == DBNull.Value)
                            ReleaseApplicationID = -1;
                        else
                            ReleaseApplicationID = (int)reader["ReleaseApplicationID"];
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

    public static int AddNewDetainedLicense(int LicenseID, DateTime DetainDate,
        decimal FineFees, int CreatedByUserID)
    {
        //this function will return the new DetainID if succeeded and -1 if not.
        int DetainID = -1;

        SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

        // الاحتجاز الجديد يبدأ غير مُفرج عنه، فأعمدة الإفراج تبقى NULL
        string query = @"INSERT INTO DetainedLicenses (LicenseID, DetainDate, FineFees, CreatedByUserID, IsReleased)
                         VALUES (@LicenseID, @DetainDate, @FineFees, @CreatedByUserID, 0);
                         SELECT SCOPE_IDENTITY();";

        SqlCommand command = new SqlCommand(query, connection);

        command.Parameters.AddWithValue("@LicenseID", LicenseID);
        command.Parameters.AddWithValue("@DetainDate", DetainDate);
        command.Parameters.AddWithValue("@FineFees", FineFees);
        command.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);

        try
        {
            connection.Open();

            object result = command.ExecuteScalar();

            if (result != null && int.TryParse(result.ToString(), out int insertedID))
            {
                DetainID = insertedID;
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

        return DetainID;
    }

    public static bool UpdateDetainedLicense(int DetainID, int LicenseID, DateTime DetainDate,
        decimal FineFees, int CreatedByUserID, bool IsReleased, DateTime ReleaseDate,
        int ReleasedByUserID, int ReleaseApplicationID)
    {
        int rowsAffected = 0;
        SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

        string query = @"Update DetainedLicenses
                         set LicenseID = @LicenseID,
                             DetainDate = @DetainDate,
                             FineFees = @FineFees,
                             CreatedByUserID = @CreatedByUserID,
                             IsReleased = @IsReleased,
                             ReleaseDate = @ReleaseDate,
                             ReleasedByUserID = @ReleasedByUserID,
                             ReleaseApplicationID = @ReleaseApplicationID
                         where DetainID = @DetainID";

        SqlCommand command = new SqlCommand(query, connection);

        command.Parameters.AddWithValue("@DetainID", DetainID);
        command.Parameters.AddWithValue("@LicenseID", LicenseID);
        command.Parameters.AddWithValue("@DetainDate", DetainDate);
        command.Parameters.AddWithValue("@FineFees", FineFees);
        command.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);
        command.Parameters.AddWithValue("@IsReleased", IsReleased);

        // إرجاع القيم الافتراضية إلى NULL قبل الكتابة
        if (ReleaseDate == DateTime.MaxValue)
            command.Parameters.AddWithValue("@ReleaseDate", DBNull.Value);
        else
            command.Parameters.AddWithValue("@ReleaseDate", ReleaseDate);

        if (ReleasedByUserID == -1)
            command.Parameters.AddWithValue("@ReleasedByUserID", DBNull.Value);
        else
            command.Parameters.AddWithValue("@ReleasedByUserID", ReleasedByUserID);

        if (ReleaseApplicationID == -1)
            command.Parameters.AddWithValue("@ReleaseApplicationID", DBNull.Value);
        else
            command.Parameters.AddWithValue("@ReleaseApplicationID", ReleaseApplicationID);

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

    // هل الرخصة محتجزة حاليًا (احتجاز غير مُفرج عنه)؟
    public static bool IsLicenseDetained(int LicenseID)
    {
        bool isDetained = false;

        SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

        string query = "SELECT Found=1 FROM DetainedLicenses WHERE LicenseID = @LicenseID AND IsReleased = 0";

        SqlCommand command = new SqlCommand(query, connection);

        command.Parameters.AddWithValue("@LicenseID", LicenseID);

        try
        {
            connection.Open();
            SqlDataReader reader = command.ExecuteReader();

            isDetained = reader.HasRows;

            reader.Close();
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
            isDetained = false;
        }
        finally
        {
            connection.Close();
        }

        return isDetained;
    }


    public static bool ReleaseDetainedLicense(int DetainID, int ReleasedByUserID, int ReleaseApplicationID)
    {
        int rowsAffected = 0;
        SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

        string query = @"Update DetainedLicenses
                     set IsReleased = 1,
                         ReleaseDate = @ReleaseDate,
                         ReleasedByUserID = @ReleasedByUserID,
                         ReleaseApplicationID = @ReleaseApplicationID
                     where DetainID = @DetainID";

        SqlCommand command = new SqlCommand(query, connection);

        command.Parameters.AddWithValue("@DetainID", DetainID);
        command.Parameters.AddWithValue("@ReleaseDate", DateTime.Now);
        command.Parameters.AddWithValue("@ReleasedByUserID", ReleasedByUserID);
        command.Parameters.AddWithValue("@ReleaseApplicationID", ReleaseApplicationID);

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