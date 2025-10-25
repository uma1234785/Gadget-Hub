using GadgetHubWebService.DataAccessLayer;
using GadgetHubWebService.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace GadgetHubWebService.AppLogic
{
    public class ResponseManager
    {
        public List<QuotationResponse> GetQuotationResponses()
        {
            List<QuotationResponse> responses = new List<QuotationResponse>();

            try
            {
                using (SqlConnection con = DataAccess.OpenConnection())
                {
                    string query = @"SELECT qr.ResponseID, qr.RequestID, qr.ProductID, 
                       p.Name AS ProductName, d.Name AS DistributorName,
                       qr.PricePerUnit, qr.AvailableQuantity, 
                       qr.EstimatedDeliveryDays, qr.ResponseDate, qr.Status
                       FROM QuotationResponses qr
                       JOIN Products p ON qr.ProductID = p.ProductID
                       JOIN QuotationRequests req ON qr.RequestID = req.RequestID
                       JOIN Distributors d ON req.DistributorID = d.DistributorID
                       ORDER BY qr.ResponseDate DESC";

                    System.Diagnostics.Debug.WriteLine($"Executing query: {query}");

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            int count = 0;
                            while (reader.Read())
                            {
                                count++;
                                responses.Add(new QuotationResponse
                                {
                                    ResponseID = Convert.ToInt32(reader["ResponseID"]),
                                    RequestID = Convert.ToInt32(reader["RequestID"]),
                                    ProductID = Convert.ToInt32(reader["ProductID"]),
                                    ProductName = reader["ProductName"].ToString(),
                                    DistributorName = reader["DistributorName"].ToString(),
                                    PricePerUnit = Convert.ToDecimal(reader["PricePerUnit"]),
                                    AvailableQuantity = Convert.ToInt32(reader["AvailableQuantity"]),
                                    EstimatedDeliveryDays = Convert.ToInt32(reader["EstimatedDeliveryDays"]),
                                    ResponseDate = Convert.ToDateTime(reader["ResponseDate"]),
                                    Status = reader["Status"].ToString()
                                });
                            }
                            System.Diagnostics.Debug.WriteLine($"Retrieved {count} quotation responses");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"GetQuotationResponses error: {ex.Message}");
            }

            return responses;
        }
        public bool AcceptQuotation(int responseId)
        {
            try
            {
                using (SqlConnection con = DataAccess.OpenConnection())
                using (SqlTransaction transaction = con.BeginTransaction())
                {
                    try
                    {
                        // 1. Get response details
                        string getResponseQuery = @"SELECT qr.RequestID, qr.ProductID, qr.PricePerUnit, 
                      req.Quantity, req.DistributorID
                      FROM QuotationResponses qr
                      JOIN QuotationRequests req ON qr.RequestID = req.RequestID
                      WHERE qr.ResponseID = @ResponseID";

                        int distributorId, productId, quantity;
                        decimal pricePerUnit;

                        using (SqlCommand cmd = new SqlCommand(getResponseQuery, con, transaction))
                        {
                            cmd.Parameters.AddWithValue("@ResponseID", responseId);
                            using (SqlDataReader reader = cmd.ExecuteReader())
                            {
                                if (!reader.Read())
                                {
                                    transaction.Rollback();
                                    return false;
                                }
                                distributorId = Convert.ToInt32(reader["DistributorID"]);
                                productId = Convert.ToInt32(reader["ProductID"]);
                                pricePerUnit = Convert.ToDecimal(reader["PricePerUnit"]);
                                quantity = Convert.ToInt32(reader["Quantity"]);
                            }
                        }

                        // 2. Create distributor order
                        string createOrderQuery = @"INSERT INTO DistributorOrders 
                      (DistributorID, ProductID, ResponseID, Quantity, FinalPrice, Status)
                      VALUES (@DistributorID, @ProductID, @ResponseID, @Quantity, @FinalPrice, 'Pending')";

                        using (SqlCommand cmd = new SqlCommand(createOrderQuery, con, transaction))
                        {
                            cmd.Parameters.AddWithValue("@DistributorID", distributorId);
                            cmd.Parameters.AddWithValue("@ProductID", productId);
                            cmd.Parameters.AddWithValue("@ResponseID", responseId);
                            cmd.Parameters.AddWithValue("@Quantity", quantity);
                            cmd.Parameters.AddWithValue("@FinalPrice", pricePerUnit * quantity);
                            cmd.ExecuteNonQuery();
                        }

                        // 3. Update response status
                        string updateResponseQuery = "UPDATE QuotationResponses SET Status = 'Accepted' WHERE ResponseID = @ResponseID";
                        using (SqlCommand cmd = new SqlCommand(updateResponseQuery, con, transaction))
                        {
                            cmd.Parameters.AddWithValue("@ResponseID", responseId);
                            cmd.ExecuteNonQuery();
                        }

                        transaction.Commit();
                        return true;
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        System.Diagnostics.Debug.WriteLine($"Transaction error: {ex}");
                        return false;
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"AcceptQuotation error: {ex}");
                return false;
            }
        }
        public bool RejectQuotation(int responseId)
        {
            try
            {
                using (SqlConnection con = DataAccess.OpenConnection())
                {
                    // Get request ID from response
                    string getRequestIdQuery = "SELECT RequestID FROM QuotationResponses WHERE ResponseID = @ResponseID";
                    int requestId;

                    using (SqlCommand cmd = new SqlCommand(getRequestIdQuery, con))
                    {
                        cmd.Parameters.AddWithValue("@ResponseID", responseId);
                        requestId = Convert.ToInt32(cmd.ExecuteScalar());
                    }

                    // Update response status to 'Rejected'
                    string updateResponseQuery = "UPDATE QuotationResponses SET Status = 'Rejected' WHERE ResponseID = @ResponseID";
                    using (SqlCommand cmd = new SqlCommand(updateResponseQuery, con))
                    {
                        cmd.Parameters.AddWithValue("@ResponseID", responseId);
                        cmd.ExecuteNonQuery();
                    }

                    // Update request status
                    string updateRequestQuery = "UPDATE QuotationRequests SET Status = 'Rejected' WHERE RequestID = @RequestID";
                    using (SqlCommand cmd = new SqlCommand(updateRequestQuery, con))
                    {
                        cmd.Parameters.AddWithValue("@RequestID", requestId);
                        int rowsAffected = cmd.ExecuteNonQuery();
                        return rowsAffected > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"RejectQuotation error: {ex.Message}");
                return false;
            }
        }
        public bool CreateQuotationResponse(int requestId, decimal pricePerUnit, int availableQuantity, int deliveryDays)
        {
            try
            {
                using (SqlConnection con = DataAccess.OpenConnection())
                {
                    // First get the ProductID from the request
                    string getProductQuery = "SELECT ProductID FROM QuotationRequests WHERE RequestID = @RequestID";
                    int productId;

                    using (SqlCommand cmd = new SqlCommand(getProductQuery, con))
                    {
                        cmd.Parameters.AddWithValue("@RequestID", requestId);
                        productId = Convert.ToInt32(cmd.ExecuteScalar());
                    }

                    string query = @"INSERT INTO QuotationResponses 
                           (RequestID, ProductID, PricePerUnit, AvailableQuantity, EstimatedDeliveryDays, Status)
                           VALUES (@RequestID, @ProductID, @PricePerUnit, @AvailableQuantity, @EstimatedDeliveryDays, 'Pending')";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@RequestID", requestId);
                        cmd.Parameters.AddWithValue("@ProductID", productId);
                        cmd.Parameters.AddWithValue("@PricePerUnit", pricePerUnit);
                        cmd.Parameters.AddWithValue("@AvailableQuantity", availableQuantity);
                        cmd.Parameters.AddWithValue("@EstimatedDeliveryDays", deliveryDays);

                        int rowsAffected = cmd.ExecuteNonQuery();
                        return rowsAffected > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"CreateQuotationResponse error: {ex.Message}");
                return false;
            }
        }

        public bool DeleteQuotationResponse(int responseId)
        {
            try
            {
                using (SqlConnection con = DataAccess.OpenConnection())
                {
                    string query = "DELETE FROM QuotationResponses WHERE ResponseID = @ResponseID";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@ResponseID", responseId);
                        int rowsAffected = cmd.ExecuteNonQuery();
                        return rowsAffected > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"DeleteQuotationResponse error: {ex.Message}");
                return false;
            }
        }

    }
}
       