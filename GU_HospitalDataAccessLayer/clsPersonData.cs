using System;
using System.Data;
using System.Data.SqlClient;

namespace GU_HospitalDataAccessLayer
{
    /// <summary>
    /// Access To Database PersonTable
    /// </summary>
    public static class clsPersonData
    {
        /// <summary>
        /// Get Person By ID with ref paramter
        /// </summary>
        /// <param name="PersonID">Enter Person Uniqe Number</param>
        /// <returns>true if founeded</returns>
        public static bool GetPersonInfoByID(int PersonID, ref string NationalID, ref int CountryID,
            ref string FirstName, ref string SecondName, ref string ThirdName, ref string LastName, ref DateTime BirthDate,
          ref bool Gender, ref string Email, ref string Address, ref string Phone, ref string ImagePath)
        {
            bool isFound = false;
            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                string query = "SELECT * FROM Persons WHERE PersonID = @PersonID";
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
                                NationalID = (string)reader["NationalID"];
                                CountryID = (int)reader["CountryID"];
                                FirstName = (string)reader["FirstName"];
                                SecondName = (string)reader["SecondName"];
                                //nullable for ThirdName
                                ThirdName = (reader["ThirdName"] != DBNull.Value) ? (string)reader["ThirdName"] : null;
                                LastName = (string)reader["LastName"];
                                BirthDate = (DateTime)reader["BirthDate"];
                                //true Male otherwise female
                                Gender = (bool)reader["Gender"];
                                //Email allow null
                                Email = (string)reader["Email"];
                                Address = (string)reader["Address"];
                                //Phone Allow null
                                Phone = (reader["Phone"] != DBNull.Value) ? (string)reader["Phone"] : null;
                                ImagePath = (reader["ImagePath"] != DBNull.Value) ? (string)reader["ImagePath"] : null;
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
        /// <param name="NationalID">Enter Person National Number</param>
        /// <returns>true if founeded</returns>
        public static bool GetPersonInfoByNationalNo(string NationalID, ref int PersonID, ref int CountryID,
            ref string FirstName, ref string SecondName, ref string ThirdName, ref string LastName, ref DateTime BirthDate,
          ref bool Gender, ref string Email, ref string Address, ref string Phone, ref string ImagePath)
        {
            bool isFound = false;
            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                string query = "SELECT * FROM Persons WHERE NationalID = @NationalID";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@NationalID", NationalID);
                    try
                    {
                        connection.Open();
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                PersonID = (int)reader["PersonID"];
                                CountryID = (int)reader["CountryID"];
                                FirstName = (string)reader["FirstName"];
                                SecondName = (string)reader["SecondName"];
                                //nullable for ThirdName
                                ThirdName = (reader["ThirdName"] != DBNull.Value) ? (string)reader["ThirdName"] : null;
                                LastName = (string)reader["LastName"];
                                BirthDate = (DateTime)reader["BirthDate"];
                                //true Male otherwise female
                                Gender = (bool)reader["Gender"];
                                //Email allow null
                                Email = (string)reader["Email"];
                                Address = (string)reader["Address"];
                                //Phone Allow null
                                Phone = (reader["Phone"] != DBNull.Value) ? (string)reader["Phone"] : null;
                                ImagePath = (reader["ImagePath"] != DBNull.Value) ? (string)reader["ImagePath"] : null;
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
        /// <returns>return New Person ID Or Null</returns>
        public static int AddNewPerson(string NationalID, int CountryID,
            string FirstName, string SecondName, string ThirdName, string LastName, DateTime BirthDate,
          bool Gender, string Email, string Address, string Phone, string ImagePath)
        {
            int PersonID = -1;
            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                string query = @"INSERT INTO Persons
       (NationalID , CountryID , FirstName , SecondName , ThirdName , LastName , BirthDate , Gender , Email , Address , Phone , ImagePath )
VALUES (@NationalID ,@CountryID, @FirstName, @SecondName, @ThirdName, @LastName, @BirthDate, @Gender, @Email, @Address, @Phone, @ImagePath);
SELECT SCOPE_IDENTITY();";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@NationalID", NationalID);
                    command.Parameters.AddWithValue("@CountryID", CountryID);
                    command.Parameters.AddWithValue("@FirstName", FirstName);
                    command.Parameters.AddWithValue("@SecondName", SecondName);
                    if (ThirdName == null)
                    {
                        command.Parameters.AddWithValue("@ThirdName", DBNull.Value);
                    }
                    else
                    {
                        command.Parameters.AddWithValue("@ThirdName", ThirdName);
                    }
                    command.Parameters.AddWithValue("@LastName", LastName);
                    command.Parameters.AddWithValue("@BirthDate", BirthDate);
                    command.Parameters.AddWithValue("@Gender", Gender);
                    command.Parameters.AddWithValue("@Email", Email);
                    command.Parameters.AddWithValue("@Address", Address);
                    if (Phone == null)
                    {
                        command.Parameters.AddWithValue("@Phone", DBNull.Value);
                    }
                    else
                    {
                        command.Parameters.AddWithValue("@Phone", Phone);
                    }
                    if (ImagePath == null)
                    {
                        command.Parameters.AddWithValue("@ImagePath", DBNull.Value);
                    }
                    else
                    {
                        command.Parameters.AddWithValue("@ImagePath", ImagePath);
                    }

                    try
                    {
                        connection.Open();
                        object result = command.ExecuteScalar();
                        PersonID = (result != null && int.TryParse(result.ToString(), out int InsertedID) ? InsertedID : -1);
                    }
                    catch (Exception ex)
                    {
                        PersonID = -1;
                    }
                    finally
                    {
                        connection.Close();
                    }
                }
            }

            return PersonID;
        }
        /// <summary>
        /// Send Data in parmeter to Update in Database
        /// </summary>
        /// <returns>return New Person No Or Null</returns>
        public static bool UpdatePerson(int PersonID, string NationalID, int CountryID,
            string FirstName, string SecondName, string ThirdName, string LastName, DateTime BirthDate,
          bool Gender, string Email, string Address, string Phone, string ImagePath)
        {
            int Affected = 0;
            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                string query = @"UPDATE Persons
   SET NationalID = @NationalID ,CountryID = @CountryID ,FirstName = @FirstName ,SecondName = @SecondName ,ThirdName = @ThirdName
 ,LastName = @LastName ,BirthDate = @BirthDate ,Gender = @Gender ,Email = @Email ,Address = @Address ,Phone = @Phone
      ,ImagePath = @ImagePath WHERE PersonID = @PersonID";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@PersonID", PersonID);
                    command.Parameters.AddWithValue("@NationalID", NationalID);
                    command.Parameters.AddWithValue("@CountryID", CountryID);
                    command.Parameters.AddWithValue("@FirstName", FirstName);
                    command.Parameters.AddWithValue("@SecondName", SecondName);
                    if (ThirdName == null)
                    {
                        command.Parameters.AddWithValue("@ThirdName", DBNull.Value);
                    }
                    else
                    {
                        command.Parameters.AddWithValue("@ThirdName", ThirdName);
                    }
                    command.Parameters.AddWithValue("@LastName", LastName);
                    command.Parameters.AddWithValue("@BirthDate", BirthDate);
                    command.Parameters.AddWithValue("@Gender", Gender);
                    command.Parameters.AddWithValue("@Email", Email);
                    command.Parameters.AddWithValue("@Address", Address);
                    if (Phone == null)
                    {
                        command.Parameters.AddWithValue("@Phone", DBNull.Value);
                    }
                    else
                    {
                        command.Parameters.AddWithValue("@Phone", Phone);
                    }
                    if (ImagePath == null)
                    {
                        command.Parameters.AddWithValue("@ImagePath", DBNull.Value);
                    }
                    else
                    {
                        command.Parameters.AddWithValue("@ImagePath", ImagePath);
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
        public static DataTable GetAllPeople()
        {

            DataTable dt = new DataTable();
            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                string query = @"SELECT * FROM Persons";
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
        /// Delete Person By ID
        /// </summary>
        /// <returns>true if delete</returns>
        public static bool DeletePerson(int PersonID)
        {
            int rowsAffected = 0;
            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                string query = "Delete Persons WHERE PersonID = @PersonID";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@PersonID", PersonID);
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
        /// Exist Person By ID
        /// </summary>
        /// <returns>true if Exist</returns>
        public static bool IsPersonExist(int PersonID)
        {
            bool isFound = false;
            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                string query = "SELECT Found=1 FROM Persons WHERE PersonID = @PersonID";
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
        /// Exist Person By NationalID
        /// </summary>
        /// <returns>true if Exist</returns>
        public static bool IsPersonExist(string NationalID)
        {
            bool isFound = false;
            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                string query = "SELECT Found=1 FROM Persons WHERE NationalID = @NationalID";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@NationalID", NationalID);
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
