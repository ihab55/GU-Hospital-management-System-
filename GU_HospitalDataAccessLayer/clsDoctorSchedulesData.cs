using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GU_HospitalDataAccessLayer
{
    public static class clsDoctorSchedulesData
    {
        public static bool GetDoctorScheduleInfoByPatientID(int ScheduleID, ref int DoctorID, ref byte DayOfWeek
            , ref TimeSpan StartTime, ref TimeSpan EndTime, ref int SlotDurationMin, ref bool IsActive)
        {
            bool isFound = false;
            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                string query = @"SELECT ,DoctorID ,DayOfWeek ,StartTime ,EndTime ,SlotDurationMin ,IsActive 
FROM DoctorSchedules WHERE ScheduleID = @ScheduleID";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@ScheduleID", ScheduleID);
                    try
                    {
                        connection.Open();
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                DoctorID = (int)reader["DoctorID"];
                                DayOfWeek = (byte)reader["BloodType"];
                                StartTime =  (TimeSpan)reader["StartTime"];
                                EndTime = (TimeSpan)reader["EndTime"];
                                SlotDurationMin = (int)reader["SlotDurationMin"];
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
        /// <returns>return New DoctorScheduleID Or -1</returns>
        public static int AddNewDoctorSchedule(int DoctorID, byte DayOfWeek
            ,TimeSpan StartTime, TimeSpan EndTime, int SlotDurationMin, bool IsActive)
        {
            int ScheduleID = -1;
            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                string query = @"INSERT INTO DoctorSchedules (DoctorID ,DayOfWeek ,StartTime ,EndTime ,SlotDurationMin ,IsActive)
     VALUES (@DoctorID, @DayOfWeek, @StartTime, @EndTime, @SlotDurationMin, @IsActive);
SELECT SCOPE_IDENTITY();";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@DoctorID", DoctorID);
                    command.Parameters.AddWithValue("@DayOfWeek", DayOfWeek);
                    command.Parameters.AddWithValue("@StartTime", StartTime);
                    command.Parameters.AddWithValue("@EndTime", EndTime);
                    command.Parameters.AddWithValue("@SlotDurationMin", SlotDurationMin);
                    command.Parameters.AddWithValue("@IsActive", IsActive);
                    try
                    {
                        connection.Open();
                        object result = command.ExecuteScalar();
                        ScheduleID = (result != null && int.TryParse(result.ToString(), out int InsertedID) ? InsertedID : -1);
                    }
                    catch (Exception ex)
                    {
                        ScheduleID = -1;
                    }
                    finally
                    {
                        connection.Close();
                    }
                }
            }

            return ScheduleID;
        }
        /// <summary>
        /// Send Data in parmeter to Update in Database
        /// </summary>
        /// <returns>return true that ScheduleID update</returns>
        public static bool UpdateDoctorSchedule(int ScheduleID, int DoctorID, byte DayOfWeek
            , TimeSpan StartTime, TimeSpan EndTime, int SlotDurationMin, bool IsActive)
        {
            int Affected = 0;
            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                string query = @"UPDATE DoctorSchedules SET DoctorID = @DoctorID , DayOfWeek = @DayOfWeek ,
StartTime = @StartTime, EndTime = @EndTime , SlotDurationMin =@SlotDurationMin , IsActive = @IsActive WHERE ScheduleID = @ScheduleID ";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@ScheduleID", ScheduleID);
                    command.Parameters.AddWithValue("@DoctorID", DoctorID);
                    command.Parameters.AddWithValue("@DayOfWeek", DayOfWeek);
                    command.Parameters.AddWithValue("@StartTime", StartTime);
                    command.Parameters.AddWithValue("@EndTime", EndTime);
                    command.Parameters.AddWithValue("@SlotDurationMin", SlotDurationMin);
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
        public static DataTable GetAllDoctorSchedules()
        {
            DataTable dt = new DataTable();
            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                string query = @"SELECT * FROM DoctorSchedules";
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
        /// Delete DoctorSchedule By ID
        /// </summary>
        /// <returns>true if delete</returns>
        public static bool DeleteDoctorScheduleID(int ScheduleID)
        {
            int rowsAffected = 0;
            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                string query = "Delete DoctorSchedules WHERE ScheduleID = @ScheduleID";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@ScheduleID", ScheduleID);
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
