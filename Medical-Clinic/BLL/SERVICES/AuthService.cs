using System;
using System.Data.SqlClient;
using System.Configuration;
using Medical_Clinic.BLL.DTO;

namespace Medical_Clinic.BLL.SERVICES
{
    public class AuthService
    {
        private string connectionString;

        public AuthService()
        {
            try
            {
                // Check if connection string exists
                var connectionStringSettings = ConfigurationManager.ConnectionStrings["HealthCareClinicDB"];

                if (connectionStringSettings == null)
                {
                    // Fallback to hardcoded connection string for testing
                    connectionString = @"Data Source=.;Initial Catalog=HealthCareClinicDB_group3;Integrated Security=True;";
                    Console.WriteLine("⚠️ Using fallback connection string (app.config not found)");
                }
                else
                {
                    connectionString = connectionStringSettings.ConnectionString;
                    Console.WriteLine("✅ Connection string loaded from app.config");
                }
            }
            catch (Exception ex)
            {
                // Fallback if anything goes wrong
                connectionString = @"Data Source=.;Initial Catalog=HealthCareClinicDB_group3;Integrated Security=True;";
                Console.WriteLine($"⚠️ Error loading connection string: {ex.Message}");
                Console.WriteLine("⚠️ Using fallback connection string");
            }
        }

        public UserDTO Login(string username, string password)
        {
            try
            {
                Console.WriteLine($"Attempting login for: {username}");
                Console.WriteLine($"Connection string: {connectionString}");

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    Console.WriteLine("✅ Database connection opened");

                    string query = @"
                        SELECT UserId, FirstName, LastName, Role 
                        FROM Users 
                        WHERE Username = @Username 
                          AND [Password] = @Password 
                          AND IsActive = 1";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Username", username);
                        cmd.Parameters.AddWithValue("@Password", password);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                Console.WriteLine("✅ Login successful!");
                                return new UserDTO
                                {
                                    UserId = (int)reader["UserId"],
                                    FullName = reader["FirstName"].ToString() + " " + reader["LastName"].ToString(),
                                    Role = reader["Role"].ToString()
                                };
                            }
                            else
                            {
                                Console.WriteLine("❌ Login failed - user not found or invalid credentials");
                            }
                        }
                    }
                }
                return null;
            }
            catch (SqlException sqlEx)
            {
                Console.WriteLine($"❌ SQL Error: {sqlEx.Message}");
                if (sqlEx.Number == 4060) // Cannot open database
                {
                    Console.WriteLine("❌ Database 'HealthCareClinicDB_group3' does not exist on server '.'");
                    Console.WriteLine("❌ Run the SQL script to create the database first!");
                }
                return null;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Login Error: {ex.Message}");
                return null;
            }
        }
    }
}