using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using GadgetHubWebService.DataAccessLayer;
using GadgetHubWebService.Models;
using System.Data.SqlClient;

namespace GadgetHubWebService.AppLogic
{
    public class DistributorOrderManager
    {
        public DistributorOrder[] GetDistributorOrders()
        {
            try
            {
                using (SqlConnection con = DataAccess.OpenConnection())
                {
                    string query = @"SELECT 
                        do.DistributorOrderID, 
                        d.Name AS DistributorName,
                        p.Name AS ProductName,
                        do.Quantity, 
                        do.FinalPrice, 
                        do.Status
                    FROM DistributorOrders do
                    JOIN Distributors d ON do.DistributorID = d.DistributorID
                    JOIN Products p ON do.ProductID = p.ProductID
                    JOIN QuotationResponses qr ON do.ResponseID = qr.ResponseID
                    ORDER BY do.DistributorOrderID DESC";

                    List<DistributorOrder> orders = new List<DistributorOrder>();

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                orders.Add(new DistributorOrder
                                {
                                    DistributorOrderID = reader.GetInt32(0),
                                    DistributorName = reader.GetString(1),
                                    ProductName = reader.GetString(2),
                                    Quantity = reader.GetInt32(3),
                                    FinalPrice = reader.GetDecimal(4),
                                    Status = reader.GetString(5),
                                   
                                    
                                });
                            }
                        }
                    }
                    return orders.ToArray();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"GetDistributorOrders error: {ex}");
                return Array.Empty<DistributorOrder>();
            }
        }
        public bool UpdateDistributorOrderStatus(int distributorOrderId, string status)
        {
            try
            {
                using (SqlConnection con = DataAccess.OpenConnection())
                {
                    string query = "UPDATE DistributorOrders SET Status = @Status WHERE DistributorOrderID = @DistributorOrderID";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@Status", status);
                        cmd.Parameters.AddWithValue("@DistributorOrderID", distributorOrderId);
                        int rowsAffected = cmd.ExecuteNonQuery();
                        return rowsAffected > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"UpdateDistributorOrderStatus error: {ex.Message}");
                return false;
            }
        }

        public bool AcceptDistributorOrder(int distributorOrderId)
        {
            try
            {
                using (SqlConnection con = DataAccess.OpenConnection())
                {
                    // Simply update the distributor order status
                    string updateOrderQuery = @"UPDATE DistributorOrders 
                                     SET Status = 'Accepted' 
                                     WHERE DistributorOrderID = @DistributorOrderID";

                    using (SqlCommand cmd = new SqlCommand(updateOrderQuery, con))
                    {
                        cmd.Parameters.AddWithValue("@DistributorOrderID", distributorOrderId);
                        int rowsAffected = cmd.ExecuteNonQuery();
                        return rowsAffected > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"AcceptDistributorOrder error: {ex}");
                return false;
            }
        }

        public bool RejectDistributorOrder(int distributorOrderId)
        {
            try
            {
                using (SqlConnection con = DataAccess.OpenConnection())
                {
                    // Simply update the status to Rejected
                    string updateOrderQuery = @"UPDATE DistributorOrders 
                                     SET Status = 'Rejected' 
                                     WHERE DistributorOrderID = @DistributorOrderID";

                    using (SqlCommand cmd = new SqlCommand(updateOrderQuery, con))
                    {
                        cmd.Parameters.AddWithValue("@DistributorOrderID", distributorOrderId);
                        int rowsAffected = cmd.ExecuteNonQuery();
                        return rowsAffected > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"RejectDistributorOrder error: {ex.Message}");
                return false;
            }
        }
    }
}
   