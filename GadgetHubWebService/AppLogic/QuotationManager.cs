using GadgetHubWebService.DataAccessLayer;
using GadgetHubWebService.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace GadgetHubWebService.AppLogic
{
    public class QuotationManager
    {

        public bool CreateQuotationRequest(int distributorId, int productId, int quantity)
        {
            try
            {
                using (SqlConnection con = DataAccess.OpenConnection())
                {
                    string query = @"INSERT INTO QuotationRequests 
                           (DistributorID, ProductID, Quantity)
                           VALUES (@DistributorID, @ProductID, @Quantity)";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@DistributorID", distributorId);
                        cmd.Parameters.AddWithValue("@ProductID", productId);
                        cmd.Parameters.AddWithValue("@Quantity", quantity);

                        int rowsAffected = cmd.ExecuteNonQuery();
                        return rowsAffected > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"CreateQuotationRequest error: {ex.Message}");
                return false;
            }
        }
        public List<QuotationRequest> GetAllQuotationRequests()
        {
            List<QuotationRequest> requests = new List<QuotationRequest>();

            try
            {
                using (SqlConnection con = DataAccess.OpenConnection())
                {
                    string query = @"SELECT qr.RequestID, d.Name AS DistributorName, 
                           p.Name AS ProductName, qr.Quantity, qr.RequestDate, qr.Status
                           FROM QuotationRequests qr
                           JOIN Distributors d ON qr.DistributorID = d.DistributorID
                           JOIN Products p ON qr.ProductID = p.ProductID
                           ORDER BY qr.RequestDate DESC";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                requests.Add(new QuotationRequest
                                {
                                    RequestID = Convert.ToInt32(reader["RequestID"]),
                                    DistributorName = reader["DistributorName"].ToString(),
                                    ProductName = reader["ProductName"].ToString(),
                                    Quantity = Convert.ToInt32(reader["Quantity"]),
                                    RequestDate = Convert.ToDateTime(reader["RequestDate"]),
                                    Status = reader["Status"].ToString()
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"GetAllQuotationRequests error: {ex.Message}");
            }

            return requests;
        }

        public List<Distributor> GetDistributors()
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
                System.Diagnostics.Debug.WriteLine($"GetDistributors error: {ex.Message}");
            }

            return distributors;
        }

        public List<DistributorProduct> GetProductsByDistributor(int distributorId)
        {
            List<DistributorProduct> products = new List<DistributorProduct>();

            try
            {
                using (SqlConnection con = DataAccess.OpenConnection())
                {
                    string query = @"SELECT dp.DistributorProductID, dp.DistributorID, dp.ProductID, 
                                   p.Name AS ProductName, dp.UnitPrice, dp.StockQuantity
                                   FROM DistributorProducts dp
                                   JOIN Products p ON dp.ProductID = p.ProductID
                                   WHERE dp.DistributorID = @DistributorID
                                   ORDER BY p.Name";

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
                                    DistributorID = Convert.ToInt32(reader["DistributorID"]),
                                    ProductID = Convert.ToInt32(reader["ProductID"]),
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
                System.Diagnostics.Debug.WriteLine($"GetProductsByDistributor error: {ex.Message}");
            }

            return products;
        }

        public List<Product> GetProducts()
        {
            List<Product> products = new List<Product>();

            try
            {
                using (SqlConnection con = DataAccess.OpenConnection())
                {
                    string query = "SELECT ProductID, Name FROM Products ORDER BY Name";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                products.Add(new Product
                                {
                                    ProductID = Convert.ToInt32(reader["ProductID"]),
                                    Name = reader["Name"].ToString()
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"GetProducts error: {ex.Message}");
            }

            return products;
        }
        public bool DeleteQuotationRequest(int requestId)
        {
            try
            {
                using (SqlConnection con = DataAccess.OpenConnection())
                {
                    string query = "DELETE FROM QuotationRequests WHERE RequestID = @RequestID";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@RequestID", requestId);
                        int rowsAffected = cmd.ExecuteNonQuery();
                        return rowsAffected > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"DeleteQuotationRequest error: {ex.Message}");
                return false;
            }
        }
        public bool UpdateQuotationRequestStatus(int requestId, string status)
        {
            try
            {
                using (SqlConnection con = DataAccess.OpenConnection())
                {
                    string query = "UPDATE QuotationRequests SET Status = @Status WHERE RequestID = @RequestID";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@Status", status);
                        cmd.Parameters.AddWithValue("@RequestID", requestId);
                        int rowsAffected = cmd.ExecuteNonQuery();
                        return rowsAffected > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"UpdateQuotationRequestStatus error: {ex.Message}");
                return false;
            }
        }
        public List<QuotationRequest> GetPendingQuotationRequests()
        {
            List<QuotationRequest> requests = new List<QuotationRequest>();

            try
            {
                using (SqlConnection con = DataAccess.OpenConnection())
                {
                    string query = @"SELECT qr.RequestID, d.Name AS DistributorName, 
                   p.Name AS ProductName, qr.Quantity, qr.RequestDate, qr.Status
                   FROM QuotationRequests qr
                   JOIN Distributors d ON qr.DistributorID = d.DistributorID
                   JOIN Products p ON qr.ProductID = p.ProductID
                   WHERE qr.Status = 'Pending'
                   ORDER BY qr.RequestDate DESC";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                requests.Add(new QuotationRequest
                                {
                                    RequestID = Convert.ToInt32(reader["RequestID"]),
                                    DistributorName = reader["DistributorName"].ToString(),
                                    ProductName = reader["ProductName"].ToString(),
                                    Quantity = Convert.ToInt32(reader["Quantity"]),
                                    RequestDate = Convert.ToDateTime(reader["RequestDate"]),
                                    Status = reader["Status"].ToString()
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"GetPendingQuotationRequests error: {ex.Message}");
            }

            return requests;
        }

        public QuotationRequest GetQuotationRequestDetails(int requestId)
        {
            try
            {
                using (SqlConnection con = DataAccess.OpenConnection())
                {
                    string query = @"SELECT qr.RequestID, p.Name AS ProductName
                   FROM QuotationRequests qr
                   JOIN Products p ON qr.ProductID = p.ProductID
                   WHERE qr.RequestID = @RequestID";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@RequestID", requestId);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                return new QuotationRequest
                                {
                                    RequestID = Convert.ToInt32(reader["RequestID"]),
                                    ProductName = reader["ProductName"].ToString()
                                };
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"GetQuotationRequestDetails error: {ex.Message}");
            }

            return null;
        }
    }
}