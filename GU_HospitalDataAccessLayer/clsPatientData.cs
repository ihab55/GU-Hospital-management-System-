using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GU_HospitalDataAccessLayer
{
    public static class clsPatientData
    {
        /// <summary>
        /// Get Patient By ID with ref paramter
        /// </summary>
        /// <param name="PatientID">Enter Person Uniqe Number</param>
        /// <returns>true if founeded</returns>
        public static bool GetPatientInfoByPatientID(int PatientID, ref int PersonID, ref string BloodType, ref string Notes)
        {
            bool isFound = false;
            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                string query = @"SELECT * FROM Patients WHERE PatientID = @PatientID";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@PatientID", PatientID);
                    try
                    {
                        connection.Open();
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                PersonID = (int)reader["PersonID"];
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
        /// Get Person By National ID with ref paramter
        /// </summary>
        /// <param name="PersonID">Enter PersonID Number</param>
        /// <returns>true if founeded</returns>
        public static bool GetPatientInfoByPersonID(int PersonID, ref int PatientID,  ref string BloodType, ref string Notes)
        {
            bool isFound = false;
            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                string query = @"SELECT * FROM Patients WHERE PersonID = @PersonID";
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
                                PatientID = (int)reader["PatientID"];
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
        /// <returns>return New PatientID Or -1</returns>
        public static int AddNewPatient(int PersonID, string BloodType, string Notes)
        {
            int PatientID = -1;
            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                string query = @"INSERT INTO Patients (PersonID, BloodType, Notes) 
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
                        PatientID = (result != null && int.TryParse(result.ToString(), out int InsertedID) ? InsertedID : -1);
                    }
                    catch (Exception ex)
                    {
                        PatientID = -1;
                    }
                    finally
                    {
                        connection.Close();
                    }
                }
            }

            return PatientID;
        }
        /// <summary>
        /// Send Data in parmeter to Update in Database
        /// </summary>
        /// <returns>return true that Patient update</returns>
        public static bool UpdatePatient(int PatientID, int PersonID, string BloodType, string Notes)
        {
            int Affected = 0;
            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                string query = @"UPDATE Patients SET PersonID = @PersonID , BloodType = @BloodType ,Notes = @Notes WHERE PatientID = @PatientID ";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@PersonID", PersonID);
                    command.Parameters.AddWithValue("@BloodType", BloodType);
                    command.Parameters.AddWithValue("@PatientID", PatientID);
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
        public static DataTable GetAllPatients()
        {
            DataTable dt = new DataTable();
            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                string query = @"SELECT * FROM Patients";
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
        /// Delete Patient By ID
        /// </summary>
        /// <returns>true if delete</returns>
        public static bool DeletePatientID(int PatientID)
        {
            int rowsAffected = 0;
            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                string query = "Delete Patients WHERE PatientID = @PatientID";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@PersonID", PatientID);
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
        /// Exist Patient By PersonID
        /// </summary>
        /// <returns>true if Exist</returns>
        public static bool IsPatientExistByPersonID(int PersonID)
        {
            bool isFound = false;
            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                string query = "SELECT Found=1 FROM Patients WHERE PersonID = @PersonID";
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
        /// Exist Patient By ID
        /// </summary>
        /// <returns>true if Exist</returns>
        public static bool IsPatientExist(int PatientID)
        {
            bool isFound = false;
            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                string query = "SELECT Found=1 FROM Patients WHERE PatientID = @PatientID";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@PatientID", PatientID);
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
