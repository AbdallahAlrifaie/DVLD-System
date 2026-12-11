using ContactsDataAccessLayer;
using System;
using System.Data;
using System.Data.SqlClient;

public class clsTestsData
{
    public static DataTable GetAllTests()
    {

        DataTable dt = new DataTable();
        SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

        string query = @"SELECT TestID, TestAppointmentID, TestResult, Notes, CreatedByUserID
                         FROM Tests
                         ORDER BY TestID DESC";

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

    public static bool GetTestInfoByTestID(int TestID, ref int TestAppointmentID,
        ref bool TestResult, ref string Notes, ref int CreatedByUserID)
    {
        bool isFound = false;

        using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
        using (SqlCommand command = new SqlCommand("SELECT * FROM Tests WHERE TestID = @TestID", connection))
        {
            command.Parameters.AddWithValue("@TestID", TestID);

            try
            {
                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        isFound = true;

                        TestAppointmentID = (int)reader["TestAppointmentID"];
                        TestResult = (bool)reader["TestResult"];

                        // Notes يقبل NULL
                        if (reader["Notes"] != DBNull.Value)
                            Notes = (string)reader["Notes"];
                        else
                            Notes = "";

                        CreatedByUserID = (int)reader["CreatedByUserID"];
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

    public static bool GetTestInfoByAppointmentID(int TestAppointmentID, ref int TestID,
       ref bool TestResult, ref string Notes, ref int CreatedByUserID)
    {
        bool isFound = false;

        using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
        using (SqlCommand command = new SqlCommand("SELECT * FROM Tests WHERE TestAppointmentID = @TestAppointmentID", connection))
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

                        TestID = (int)reader["TestID"];
                        TestResult = (bool)reader["TestResult"];

                        // Notes يقبل NULL
                        if (reader["Notes"] != DBNull.Value)
                            Notes = (string)reader["Notes"];
                        else
                            Notes = "";

                        CreatedByUserID = (int)reader["CreatedByUserID"];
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

    public static int AddNewTest(int TestAppointmentID, bool TestResult,
        string Notes, int CreatedByUserID)
    {
        //this function will return the new TestID if succeeded and -1 if not.
        int TestID = -1;

        SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

        string query = @"INSERT INTO Tests (TestAppointmentID, TestResult, Notes, CreatedByUserID)
                         VALUES (@TestAppointmentID, @TestResult, @Notes, @CreatedByUserID);
                         SELECT SCOPE_IDENTITY();";

        SqlCommand command = new SqlCommand(query, connection);

        command.Parameters.AddWithValue("@TestAppointmentID", TestAppointmentID);
        command.Parameters.AddWithValue("@TestResult", TestResult);

        if (string.IsNullOrEmpty(Notes))
            command.Parameters.AddWithValue("@Notes", DBNull.Value);
        else
            command.Parameters.AddWithValue("@Notes", Notes);

        command.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);

        try
        {
            connection.Open();

            object result = command.ExecuteScalar();

            if (result != null && int.TryParse(result.ToString(), out int insertedID))
            {
                TestID = insertedID;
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

        return TestID;
    }

    public static bool UpdateTest(int TestID, int TestAppointmentID, bool TestResult,
        string Notes, int CreatedByUserID)
    {
        int rowsAffected = 0;
        SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

        string query = @"Update Tests
                         set TestAppointmentID = @TestAppointmentID,
                             TestResult = @TestResult,
                             Notes = @Notes,
                             CreatedByUserID = @CreatedByUserID
                         where TestID = @TestID";

        SqlCommand command = new SqlCommand(query, connection);

        command.Parameters.AddWithValue("@TestID", TestID);
        command.Parameters.AddWithValue("@TestAppointmentID", TestAppointmentID);
        command.Parameters.AddWithValue("@TestResult", TestResult);

        if (string.IsNullOrEmpty(Notes))
            command.Parameters.AddWithValue("@Notes", DBNull.Value);
        else
            command.Parameters.AddWithValue("@Notes", Notes);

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

    public static bool IsTestExistByTestAppointmentID(int TestAppointmentID)
    {
        bool isFound = false;

        SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

        string query = "SELECT   top 1 found=1    FROM            Tests            \r\nwhere Tests.TestAppointmentID=@TestAppointmentID";


        SqlCommand command = new SqlCommand(query, connection);

        command.Parameters.AddWithValue("@TestAppointmentID", TestAppointmentID);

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