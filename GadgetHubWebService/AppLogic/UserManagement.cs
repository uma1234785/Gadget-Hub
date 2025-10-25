using GadgetHubWebService.DataAccessLayer;
using GadgetHubWebService.Models;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Security.Cryptography;
using System.Text;

namespace GadgetHubWebService.AppLogic
{
    public class UserManagement
    {
        public static bool Register(string username, string password, string email, string role)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password) ||
                string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(role))
                return false;

            try
            {
                using (SqlConnection con = DataAccess.OpenConnection())
                {
                    // Match EXACT column names from your database
                    string insertQuery = @"INSERT INTO Users 
                                (Username, Password, Email, Role, DateCreated)
                                VALUES 
                                (@Username, @Password, @Email, @Role, @DateCreated)";

                    using (SqlCommand cmd = new SqlCommand(insertQuery, con))
                    {
                        // Add parameters with proper types
                        cmd.Parameters.Add("@Username", SqlDbType.NVarChar, 50).Value = username;
                        cmd.Parameters.Add("@Password", SqlDbType.NVarChar, 100).Value = password;
                        cmd.Parameters.Add("@Email", SqlDbType.NVarChar, 100).Value = email;
                        cmd.Parameters.Add("@Role", SqlDbType.NVarChar, 20).Value = role;
                        cmd.Parameters.Add("@DateCreated", SqlDbType.DateTime).Value = DateTime.Now;

                        int rowsAffected = cmd.ExecuteNonQuery();
                        return rowsAffected == 1; // Should affect exactly 1 row
                    }
                }
            }
            catch (SqlException sqlEx)
            {
                // Log specific SQL errors for debugging
                System.Diagnostics.Debug.WriteLine($"SQL Error during registration:");
                System.Diagnostics.Debug.WriteLine($"- Error Number: {sqlEx.Number}");
                System.Diagnostics.Debug.WriteLine($"- Error Message: {sqlEx.Message}");

                // Return more specific error messages
                if (sqlEx.Number == 2627) // Unique constraint violation
                {
                    if (sqlEx.Message.Contains("Username"))
                        throw new ApplicationException("Username already exists");
                    else if (sqlEx.Message.Contains("Email"))
                        throw new ApplicationException("Email already registered");
                }

                return false;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Register Error: {ex.Message}");
                return false;
            }
        }

        public static bool CheckUsernameExists(string username)
        {
            if (string.IsNullOrWhiteSpace(username))
                return false; // Changed from true to false - empty username shouldn't count as existing

            try
            {
                using (SqlConnection con = DataAccess.OpenConnection())
                {
                    // More precise query that checks only active users if you have that column
                    string query = "SELECT 1 FROM Users WHERE LOWER(UserName) = LOWER(@Username)";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@Username", username.Trim());

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            return reader.HasRows; // Returns true if any rows exist
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"CheckUsernameExists Error: {ex.Message}");
                // In production, consider logging the full error
                return false; // Changed from true to false - fail safe
            }
        }
        public static bool CheckEmailExists(string email)
        {
            if (string.IsNullOrWhiteSpace(email) || !IsValidEmail(email))
                return false; // Invalid email shouldn't count as existing

            try
            {
                using (SqlConnection con = DataAccess.OpenConnection())
                {
                    // Case-insensitive email check
                    string query = "SELECT 1 FROM Users WHERE Email = LOWER(@Email)";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@Email", email.Trim().ToLower());
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            return reader.HasRows; // More efficient than COUNT(*)
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"CheckEmailExists Error: {ex.Message}");
                // Log full error in production
                return false; // Fail safe - don't block registration on error
            }
        }

        private static bool IsValidEmail(string email)
        {
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }

        
        public static User Login(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
                return null;

            try
            {
                using (SqlConnection con = DataAccess.OpenConnection())
                {
                    string query = @"SELECT UserID, Username, Email, Password, Role, DateCreated 
                   FROM Users 
                   WHERE Username = @Username 
                   AND Password = @Password";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@Username", username.Trim());
                        cmd.Parameters.AddWithValue("@Password", password); // Already hashed by service

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                return new User
                                {
                                    UserID = Convert.ToInt32(reader["UserID"]),
                                    Username = reader["Username"].ToString(),
                                    Email = reader["Email"].ToString(),
                                    Password = reader["Password"].ToString(),
                                    Role = reader["Role"].ToString(),
                                    DateCreated = reader["DateCreated"] != DBNull.Value ?
                                                 Convert.ToDateTime(reader["DateCreated"]) :
                                                 DateTime.MinValue
                                };
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Login Error: {ex.Message}");
            }
            return null;
        }
    }
}
       