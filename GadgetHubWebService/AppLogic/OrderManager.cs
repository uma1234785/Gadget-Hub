using GadgetHubWebService.DataAccessLayer;
using GadgetHubWebService.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Data.SqlTypes;
using System.Linq;

namespace GadgetHubWebService.AppLogic
{
    public class OrderManager
    {
        public OrderResult CreateOrder(int customerId, CartItem[] cartItems, string shippingAddress)
        {
            var result = new OrderResult { Success = false };

            if (cartItems == null || cartItems.Length == 0)
            {
                result.Message = "Cart is empty";
                return result;
            }

            using (SqlConnection con = DataAccess.OpenConnection())
            using (SqlTransaction transaction = con.BeginTransaction())
            {
                try
                {
                    // Calculate total amount
                    decimal totalAmount = cartItems.Sum(item => item.UnitPrice * item.Quantity);

                    // Create order header
                    string orderQuery = @"INSERT INTO Orders (CustomerID, TotalAmount, Status, ShippingAddress)
                                      OUTPUT INSERTED.OrderID
                                      VALUES (@CustomerID, @TotalAmount, 'Pending', @ShippingAddress)";

                    int orderId;
                    using (SqlCommand cmd = new SqlCommand(orderQuery, con, transaction))
                    {
                        cmd.Parameters.AddWithValue("@CustomerID", customerId);
                        cmd.Parameters.AddWithValue("@TotalAmount", totalAmount);
                        cmd.Parameters.AddWithValue("@ShippingAddress", shippingAddress);
                        orderId = (int)cmd.ExecuteScalar();
                        result.OrderID = orderId;
                    }

                    // Add order items
                    foreach (var item in cartItems)
                    {
                        string itemQuery = @"INSERT INTO OrderItems (OrderID, ProductID, Quantity, UnitPrice)
                                         VALUES (@OrderID, @ProductID, @Quantity, @UnitPrice)";
                        using (SqlCommand cmd = new SqlCommand(itemQuery, con, transaction))
                        {
                            cmd.Parameters.AddWithValue("@OrderID", orderId);
                            cmd.Parameters.AddWithValue("@ProductID", item.ProductID);
                            cmd.Parameters.AddWithValue("@Quantity", item.Quantity);
                            cmd.Parameters.AddWithValue("@UnitPrice", item.UnitPrice);
                            cmd.ExecuteNonQuery();
                        }
                    }

                    // Clear cart
                    string clearCartQuery = "DELETE FROM Cart WHERE CustomerID = @CustomerID";
                    using (SqlCommand cmd = new SqlCommand(clearCartQuery, con, transaction))
                    {
                        cmd.Parameters.AddWithValue("@CustomerID", customerId);
                        cmd.ExecuteNonQuery();
                    }

                    transaction.Commit();
                    result.Success = true;
                    result.Message = "Order created successfully";
                    result.OrderTotal = totalAmount;
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    System.Diagnostics.Debug.WriteLine($"Order creation error: {ex}");
                    result.Message = "Error creating order. Please try again.";
                }
            }

            return result;
        }

        public List<Order> GetCustomerOrders(int customerID)
        {
            List<Order> orders = new List<Order>();

            try
            {
                using (SqlConnection con = DataAccess.OpenConnection())
                {
                    string query = @"SELECT o.OrderID, o.OrderDate, o.TotalAmount, o.Status, 
                                   COUNT(oi.OrderItemID) AS ItemCount
                                   FROM Orders o
                                   LEFT JOIN OrderItems oi ON o.OrderID = oi.OrderID
                                   WHERE o.CustomerID = @CustomerID
                                   GROUP BY o.OrderID, o.OrderDate, o.TotalAmount, o.Status
                                   ORDER BY o.OrderDate DESC";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@CustomerID", customerID);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                orders.Add(new Order
                                {
                                    OrderID = Convert.ToInt32(reader["OrderID"]),
                                    OrderDate = Convert.ToDateTime(reader["OrderDate"]),
                                    TotalAmount = Convert.ToDecimal(reader["TotalAmount"]),
                                    Status = reader["Status"].ToString(),
                                    ItemCount = Convert.ToInt32(reader["ItemCount"]) // Add this line


                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"GetCustomerOrders error: {ex.Message}");
            }

            return orders;
        }
        public List<Order> GetAllOrdersWithItems()
        {
            var orders = new List<Order>();
            try
            {
                using (SqlConnection con = DataAccess.OpenConnection())
                {
                    string orderQuery = @"SELECT o.*, u.Username AS CustomerName 
                               FROM Orders o
                               JOIN Users u ON o.CustomerID = u.UserID
                               ORDER BY o.OrderDate DESC";

                    using (var cmd = new SqlCommand(orderQuery, con))
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var order = new Order
                            {
                                OrderID = Convert.ToInt32(reader["OrderID"]),
                                CustomerID = Convert.ToInt32(reader["CustomerID"]),
                                CustomerName = reader["CustomerName"].ToString(),
                                OrderDate = Convert.ToDateTime(reader["OrderDate"]),
                                TotalAmount = Convert.ToDecimal(reader["TotalAmount"]),
                                Status = reader["Status"].ToString(),
                                ShippingAddress = reader["ShippingAddress"].ToString(),
                                Items = GetOrderItems(Convert.ToInt32(reader["OrderID"]), con)
                            };

                            // Ensure Items is never null
                            if (order.Items == null)
                            {
                                order.Items = new List<OrderItem>();
                            }

                            // Set ItemCount based on actual items
                            order.ItemCount = order.Items.Count;

                            orders.Add(order);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"GetAllOrdersWithItems error: {ex}");
                throw;
            }

            return orders;
        }
        private List<OrderItem> GetOrderItems(int orderId, SqlConnection con)
        {
            var items = new List<OrderItem>(); // Always initialized

            try
            {
                string itemQuery = @"SELECT oi.*, p.Name AS ProductName, p.ImageURL 
                          FROM OrderItems oi 
                          JOIN Products p ON oi.ProductID = p.ProductID 
                          WHERE oi.OrderID = @OrderID";

                using (SqlCommand cmd = new SqlCommand(itemQuery, con))
                {
                    cmd.Parameters.AddWithValue("@OrderID", orderId);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            items.Add(new OrderItem
                            {
                                OrderItemID = reader.GetInt32(0),
                                ProductID = reader.GetInt32(1),
                                ProductName = reader.GetString(4),
                                Quantity = reader.GetInt32(2),
                                UnitPrice = reader.GetDecimal(3),
                                ImageUrl = reader.IsDBNull(5) ? string.Empty : reader.GetString(5)
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error getting items for order {orderId}: {ex.Message}");
                // Return the empty list we initialized at the start
            }

            return items;
        }
        public bool UpdateOrderStatus(int orderId, string newStatus)
        {
            try
            {
                using (SqlConnection con = DataAccess.OpenConnection())
                {
                    // First verify the order exists
                    string checkQuery = "SELECT COUNT(*) FROM Orders WHERE OrderID = @OrderID";
                    using (SqlCommand checkCmd = new SqlCommand(checkQuery, con))
                    {
                        checkCmd.Parameters.AddWithValue("@OrderID", orderId);
                        int orderExists = (int)checkCmd.ExecuteScalar();

                        if (orderExists == 0)
                        {
                            System.Diagnostics.Debug.WriteLine($"Order {orderId} not found");
                            return false;
                        }
                    }

                    // Update the status
                    string updateQuery = @"UPDATE Orders 
                                 SET Status = @Status 
                                 WHERE OrderID = @OrderID";

                    using (SqlCommand cmd = new SqlCommand(updateQuery, con))
                    {
                        cmd.Parameters.AddWithValue("@OrderID", orderId);
                        cmd.Parameters.AddWithValue("@Status", newStatus);

                        int rowsAffected = cmd.ExecuteNonQuery();
                        System.Diagnostics.Debug.WriteLine($"Rows affected: {rowsAffected}");

                        return rowsAffected > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"UpdateOrderStatus error: {ex.Message}");
                return false;
            }
        }
      
    }
}