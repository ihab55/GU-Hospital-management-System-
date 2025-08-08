using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GU_HospitalDataAccessLayer
{
    public static class clsSpecializationsData
    {
        public static bool GetSpecializationInfoByID(int SpecializationID, ref string Title, ref string Description)
        {
            bool isFound = false;
            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                string query = "SELECT Title ,Description  FROM Specializations WHERE SpecializationID = @SpecializationID";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@SpecializationID", SpecializationID);
                    try
                    {
                        connection.Open();
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                Title = (string)reader["Title"];
                                Description = (reader["Description"]==DBNull.Value?null: (string)reader["Description"]);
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
        /// <returns>return New SpecializationID Or -1</returns>
        public static int AddNewSpecialization( string Title, string Description)
        {
            int SpecializationID = -1;
            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                string query = @"INSERT INTO Specializations (Title ,Description) VALUES (@Title , @Description);
SELECT SCOPE_IDENTITY();";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Title", Title);
                    if (Description==null)
                    {
                        command.Parameters.AddWithValue("@Description", DBNull.Value);
                    }
                    else
                    {
                        command.Parameters.AddWithValue("@Description", Description);
                    }
                    try
                    {
                        connection.Open();
                        object result = command.ExecuteScalar();
                        SpecializationID = (result != null && int.TryParse(result.ToString(), out int InsertedID) ? InsertedID : -1);
                    }
                    catch (Exception ex)
                    {
                        SpecializationID = -1;
                    }
                    finally
                    {
                        connection.Close();
                    }
                }
            }

            return SpecializationID;
        }
        /// <summary>
        /// Send Data in parmeter to Update in Database
        /// </summary>
        /// <returns>return true that SpecializationID update</returns>
        public static bool UpdateSpecialization(int SpecializationID, string Title, string Description)
        {
            int Affected = 0;
            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                string query = @"UPDATE Specializations
   SET Title = @Title ,Description = @Description WHERE SpecializationID = @SpecializationID";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Title", Title); 
                    if (Description == null)
                    {
                        command.Parameters.AddWithValue("@Description", DBNull.Value);
                    }
                    else
                    {
                        command.Parameters.AddWithValue("@Description", Description);
                    }
                    command.Parameters.AddWithValue("@SpecializationID", SpecializationID);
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
        public static DataTable GetAllSpecialization()
        {
            DataTable dt = new DataTable();
            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                string query = @"SELECT * FROM Specializations";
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
    }
}
