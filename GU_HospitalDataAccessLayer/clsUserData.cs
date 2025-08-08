using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GU_HospitalDataAccessLayer
{
    public static class clsUserData
    {
        /// <summary>
        /// Get Users By UsersID with ref paramter
        /// </summary>
        /// <param name="UserID">Enter Person Uniqe Number</param>
        /// <returns>true if founeded</returns>
        public static bool GetUserInfoByUserID(int UserID, ref int PersonID, ref string UserName, ref string Password, ref bool IsActive)
        {
            bool isFound = false;
            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                string query = @"SELECT * FROM Users WHERE UserID = @UserID";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@UserID", UserID);
                    try
                    {
                        connection.Open();
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                PersonID = (int)reader["PersonID"];
                                UserName = (string)reader["UserName"];
                                Password = (string)reader["Password"];
                                IsActive = (bool)reader["IsActive"];
                                isFound = true;
                            }
                            reader.Close();
                        }
                    }
                    catch (Exception ex)
                    {
                        isFound = false;
                    }
                    finally
                    {
                        connection.Close();
                    }
                }
            }

            return isFound;
        }
        /// <summary>
        /// Get Users By PersonID with ref paramter
        /// </summary>
        /// <param name="PersonID">Enter PersonID Number</param>
        /// <returns>true if founeded</returns>
        public static bool GetUserInfoByPersonID(int PersonID,ref int UserID, ref string UserName, ref string Password, ref bool IsActive)
        {
            bool isFound = false;
            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                string query = @"SELECT * FROM Users WHERE PersonID = @PersonID";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@PersonID", PersonID);
                    try
                    {
                        connection.Open();
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                UserID = (int)reader["UserID"];
                                UserName = (string)reader["UserName"];
                                Password = (string)reader["Password"];
                                IsActive = (bool)reader["IsActive"];
                                isFound = true;
                            }
                            reader.Close();
                        }
                    }
                    catch (Exception ex)
                    {
                        isFound = false;
                    }
                    finally
                    {
                        connection.Close();
                    }
                }
            }

            return isFound;
        }
        /// <summary>
        /// Send Data in parmeter to add in Database
        /// </summary>
        /// <returns>return New UserID Or -1</returns>
        public static int AddNewPatient(int PersonID, string UserName, string Password, bool IsActive)
        {
            int UserID = -1;
            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                string query = @"INSERT INTO Users (PersonID ,UserName ,Password ,IsActive) 
VALUES (@PersonID, @UserName, @Password, @IsActive);
SELECT SCOPE_IDENTITY();";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@PersonID", PersonID);
                    command.Parameters.AddWithValue("@UserName", UserName);
                    command.Parameters.AddWithValue("@Password", Password);
                    command.Parameters.AddWithValue("@IsActive", IsActive);     
                    try
                    {
                        connection.Open();
                        object result = command.ExecuteScalar();
                        UserID = (result != null && int.TryParse(result.ToString(), out int InsertedID) ? InsertedID : -1);
                    }
                    catch (Exception ex)
                    {
                        UserID = -1;
                    }
                    finally
                    {
                        connection.Close();
                    }
                }
            }

            return UserID;
        }
        /// <summary>
        /// Send Data in parmeter to Update in Database
        /// </summary>
        /// <returns>return true that Users update</returns>
        public static bool UpdatePatient(int UserID, int PersonID, string UserName, string Password, bool IsActive)
        {
            int Affected = 0;
            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                string query = @"UPDATE Users SET PersonID = @PersonID , UserName = @UserName ,Password = @Password
,IsActive =@IsActive WHERE UserID = @UserID ";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@UserID", UserID);
                    command.Parameters.AddWithValue("@PersonID", PersonID);
                    command.Parameters.AddWithValue("@UserName", UserName);
                    command.Parameters.AddWithValue("@Password", Password);
                    command.Parameters.AddWithValue("@IsActive", IsActive);
                    try
                    {
                        connection.Open();
                        Affected = command.ExecuteNonQuery();
                    }
                    catch (Exception ex)
                    {
                        Affected = 0;
                    }
                    finally
                    {
                        connection.Close();
                    }
                }
            }
            return (Affected != 0);
        }
        public static DataTable GetAllUsers()
        {
            DataTable dt = new DataTable();
            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                string query = @"SELECT * FROM Users";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    try
                    {
                        connection.Open();
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            dt.Load(reader);
                            reader.Close();
                        }
                    }

                    catch (Exception ex)
                    {
                        dt = null;
                    }
                    finally
                    {
                        connection.Close();
                    }
                }
            }
            return dt;
        }
        /// <summary>
        /// Delete User By ID
        /// </summary>
        /// <returns>true if delete</returns>
        public static bool DeleteUserID(int UserID)
        {
            int rowsAffected = 0;
            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                string query = "Delete Users WHERE UserID = @UserID";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@UserID", UserID);
                    try
                    {
                        connection.Open();
                        rowsAffected = command.ExecuteNonQuery();
                    }
                    catch (Exception ex)
                    {
                        rowsAffected = 0;
                    }
                    finally { connection.Close(); }
                }
            }
            return (rowsAffected != 0);
        }

    }
}
