using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GU_HospitalDataAccessLayer
{
    public static class clsDoctorsData
    {
        /// <summary>
        /// Get Doctor By ID with ref paramter
        /// </summary>
        /// <param name="DoctorID">Enter Doctor Uniqe Number</param>
        /// <returns>true if founeded</returns>
        public static bool GetDoctorInfoByDoctorID(int DoctorID, ref int PersonID, ref string LicenseNumber, 
            ref int SpecializationID, ref float ConsultationFee, ref bool IsAvailable)
        {
            bool isFound = false;
            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                string query = @"SELECT * FROM Doctors WHERE DoctorID = @DoctorID";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@DoctorID", DoctorID);
                    try
                    {
                        connection.Open();
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                PersonID = (int)reader["PersonID"];
                                LicenseNumber = (string)reader["LicenseNumber"];
                                SpecializationID = (reader["Notes"] != DBNull.Value) ? (string)reader["Notes"] : null;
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
        /// Get Person By National ID with ref paramter
        /// </summary>
        /// <param name="PersonID">Enter PersonID Number</param>
        /// <returns>true if founeded</returns>
        public static bool GetDoctorInfoByPersonID(int PersonID, ref int DoctorID, ref string BloodType, ref string Notes)
        {
            bool isFound = false;
            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                string query = @"SELECT * FROM Doctors WHERE PersonID = @PersonID";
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
                                DoctorID = (int)reader["DoctorID"];
                                BloodType = (string)reader["BloodType"];
                                //Notes Allow null
                                Notes = (reader["Notes"] != DBNull.Value) ? (string)reader["Notes"] : null;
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
        /// <returns>return New DoctorID Or -1</returns>
        public static int AddNewDoctor(int PersonID, string BloodType, string Notes)
        {
            int DoctorID = -1;
            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                string query = @"INSERT INTO Doctors (PersonID, BloodType, Notes) 
VALUES (@PersonID, @BloodType);
SELECT SCOPE_IDENTITY();";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@PersonID", PersonID);
                    command.Parameters.AddWithValue("@BloodType", BloodType);
                    if (Notes == null)
                    {
                        command.Parameters.AddWithValue("@Notes", DBNull.Value);
                    }
                    else
                    {
                        command.Parameters.AddWithValue("@Notes", Notes);
                    }

                    try
                    {
                        connection.Open();
                        object result = command.ExecuteScalar();
                        DoctorID = (result != null && int.TryParse(result.ToString(), out int InsertedID) ? InsertedID : -1);
                    }
                    catch (Exception ex)
                    {
                        DoctorID = -1;
                    }
                    finally
                    {
                        connection.Close();
                    }
                }
            }

            return DoctorID;
        }
        /// <summary>
        /// Send Data in parmeter to Update in Database
        /// </summary>
        /// <returns>return true that Doctor update</returns>
        public static bool UpdateDoctor(int DoctorID, int PersonID, string BloodType, string Notes)
        {
            int Affected = 0;
            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                string query = @"UPDATE Doctors SET PersonID = @PersonID , BloodType = @BloodType ,Notes = @Notes WHERE DoctorID = @DoctorID ";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@PersonID", PersonID);
                    command.Parameters.AddWithValue("@BloodType", BloodType);
                    command.Parameters.AddWithValue("@DoctorID", DoctorID);
                    if (Notes == null)
                    {
                        command.Parameters.AddWithValue("@Notes", DBNull.Value);
                    }
                    else
                    {
                        command.Parameters.AddWithValue("@Notes", Notes);
                    }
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
        public static DataTable GetAllDoctors()
        {
            DataTable dt = new DataTable();
            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                string query = @"SELECT * FROM Doctors";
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
        /// Delete Doctor By ID
        /// </summary>
        /// <returns>true if delete</returns>
        public static bool DeleteDoctorID(int DoctorID)
        {
            int rowsAffected = 0;
            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                string query = "Delete Doctors WHERE DoctorID = @DoctorID";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@PersonID", DoctorID);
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
        /// <summary>
        /// Exist Doctor By PersonID
        /// </summary>
        /// <returns>true if Exist</returns>
        public static bool IsDoctorExistByPersonID(int PersonID)
        {
            bool isFound = false;
            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                string query = "SELECT Found=1 FROM Doctors WHERE PersonID = @PersonID";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@PersonID", PersonID);
                    try
                    {
                        connection.Open();
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            isFound = reader.HasRows;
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
        /// Exist Doctor By ID
        /// </summary>
        /// <returns>true if Exist</returns>
        public static bool IsDoctorExist(int DoctorID)
        {
            bool isFound = false;
            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                string query = "SELECT Found=1 FROM Doctors WHERE DoctorID = @DoctorID";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@DoctorID", DoctorID);
                    try
                    {
                        connection.Open();
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            isFound = reader.HasRows;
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
    }
}
