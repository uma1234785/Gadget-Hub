using GadgetHubWebService.DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using GadgetHubWebService.Models;

namespace GadgetHubWebService.AppLogic
{
    public class DistributorManager
    {
        public bool AddDistributor(string name, string email, string contact, int userId)
        {
            try
            {
                using (SqlConnection con = DataAccess.OpenConnection())
                {
                    string query = @"INSERT INTO Distributors 
                                   (Name, Email, Contact, UserID)
                                   VALUES (@Name, @Email, @Contact, @UserID)";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@Name", name);
                        cmd.Parameters.AddWithValue("@Email", email);
                        cmd.Parameters.AddWithValue("@Contact", contact);
                        cmd.Parameters.AddWithValue("@UserID", userId);

                        int rowsAffected = cmd.ExecuteNonQuery();
                        return rowsAffected > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"AddDistributor error: {ex.Message}");
                return false;
            }
        }

        public List <Distributor> GetAllDistributors()
        {
            List<Distributor> distributors = new List<Distributor>();

            try
            {
                using (SqlConnection con = DataAccess.OpenConnection())
                {
                    string query = "SELECT DistributorID, Name, Email, Contact FROM Distributors ORDER BY Name";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                distributors.Add(new Distributor
                                {
                                    DistributorID = Convert.ToInt32(reader["DistributorID"]),
                                    Name = reader["Name"].ToString(),
                                    Email = reader["Email"].ToString(),
                                    Contact = reader["Contact"].ToString()
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"GetAllDistributors error: {ex.Message}");
            }

            return distributors;
        }

        public bool UpdateDistributor(int distributorId, string name, string email, string contact)
        {
            try
            {
                using (SqlConnection con = DataAccess.OpenConnection())
                {
                    string query = @"UPDATE Distributors 
                                   SET Name = @Name, Email = @Email, Contact = @Contact
                                   WHERE DistributorID = @DistributorID";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@DistributorID", distributorId);
                        cmd.Parameters.AddWithValue("@Name", name);
                        cmd.Parameters.AddWithValue("@Email", email);
                        cmd.Parameters.AddWithValue("@Contact", contact);

                        int rowsAffected = cmd.ExecuteNonQuery();
                        return rowsAffected > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"UpdateDistributor error: {ex.Message}");
                return false;
            }
        }

        public bool DeleteDistributor(int distributorId)
        {
            try
            {
                using (SqlConnection con = DataAccess.OpenConnection())
                {
                    // First delete distributor products
                    string deleteProductsQuery = "DELETE FROM DistributorProducts WHERE DistributorID = @DistributorID";
                    using (SqlCommand cmd = new SqlCommand(deleteProductsQuery, con))
                    {
                        cmd.Parameters.AddWithValue("@DistributorID", distributorId);
                        cmd.ExecuteNonQuery();
                    }

                    // Then delete the distributor
                    string deleteDistributorQuery = "DELETE FROM Distributors WHERE DistributorID = @DistributorID";
                    using (SqlCommand cmd = new SqlCommand(deleteDistributorQuery, con))
                    {
                        cmd.Parameters.AddWithValue("@DistributorID", distributorId);
                        int rowsAffected = cmd.ExecuteNonQuery();
                        return rowsAffected > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"DeleteDistributor error: {ex.Message}");
                return false;
            }
        }

        public List<DistributorProduct> GetDistributorProducts(int distributorId)
        {
            List<DistributorProduct> products = new List<DistributorProduct>();

            try
            {
                using (SqlConnection con = DataAccess.OpenConnection())
                {
                    string query = @"SELECT dp.DistributorProductID, p.Name AS ProductName, dp.UnitPrice, dp.StockQuantity
                                   FROM DistributorProducts dp
                                   JOIN Products p ON dp.ProductID = p.ProductID
                                   WHERE dp.DistributorID = @DistributorID";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@DistributorID", distributorId);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                products.Add(new DistributorProduct
                                {
                                    DistributorProductID = Convert.ToInt32(reader["DistributorProductID"]),
                                    ProductName = reader["ProductName"].ToString(),
                                    UnitPrice = Convert.ToDecimal(reader["UnitPrice"]),
                                    StockQuantity = Convert.ToInt32(reader["StockQuantity"])
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"GetDistributorProducts error: {ex.Message}");
            }

            return products;
        }
    }
}
   