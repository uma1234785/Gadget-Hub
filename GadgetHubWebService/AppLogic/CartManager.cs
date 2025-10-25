using GadgetHubWebService.DataAccessLayer;
using GadgetHubWebService.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace GadgetHubWebService.AppLogic
{
    public class CartManager
    {
        public bool AddToCart(int customerId, int productId, int quantity = 1)
        {
            try
            {
                using (SqlConnection con = DataAccess.OpenConnection())
                {
                    // Check if item already exists in cart
                    string checkQuery = @"SELECT 1 FROM Cart 
                                        WHERE CustomerID = @CustomerID 
                                        AND ProductID = @ProductID";

                    using (SqlCommand checkCmd = new SqlCommand(checkQuery, con))
                    {
                        checkCmd.Parameters.AddWithValue("@CustomerID", customerId);
                        checkCmd.Parameters.AddWithValue("@ProductID", productId);

                        bool itemExists = checkCmd.ExecuteScalar() != null;

                        string query;
                        if (itemExists)
                        {
                            // Update existing item
                            query = @"UPDATE Cart 
                                      SET Quantity = Quantity + @Quantity
                                      WHERE CustomerID = @CustomerID
                                      AND ProductID = @ProductID";
                        }
                        else
                        {
                            // Insert new item
                            query = @"INSERT INTO Cart (CustomerID, ProductID, Quantity)
                                      VALUES (@CustomerID, @ProductID, @Quantity)";
                        }

                        using (SqlCommand cmd = new SqlCommand(query, con))
                        {
                            cmd.Parameters.AddWithValue("@CustomerID", customerId);
                            cmd.Parameters.AddWithValue("@ProductID", productId);
                            cmd.Parameters.AddWithValue("@Quantity", quantity);

                            int rowsAffected = cmd.ExecuteNonQuery();
                            return rowsAffected > 0;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"AddToCart error: {ex.Message}");
                return false;
            }
        }

        public List<CartItem> GetCartItems(int customerId)
        {
            List<CartItem> cartItems = new List<CartItem>();

            try
            {
                using (SqlConnection con = DataAccess.OpenConnection())
                {
                    string query = @"SELECT c.CartID, c.ProductID, p.Name as ProductName, 
                            p.Price, c.Quantity, p.ImageURL
                            FROM Cart c
                            JOIN Products p ON c.ProductID = p.ProductID
                            WHERE c.CustomerID = @CustomerID
                            ORDER BY c.DateAdded DESC"; // Sort by newest first

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@CustomerID", customerId);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                cartItems.Add(new CartItem
                                {
                                    CartID = Convert.ToInt32(reader["CartID"]),
                                    ProductID = Convert.ToInt32(reader["ProductID"]),
                                    ProductName = reader["ProductName"].ToString(),
                                    UnitPrice = Convert.ToDecimal(reader["Price"]),
                                    Quantity = Convert.ToInt32(reader["Quantity"]),
                                    ImageURL = reader["ImageURL"].ToString()
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"GetCartItems error: {ex.Message}");
            }

            return cartItems;
        }

        public bool RemoveCartItem(int cartId)
        {
            try
            {
                using (SqlConnection con = DataAccess.OpenConnection())
                {
                    string query = "DELETE FROM Cart WHERE CartID = @CartID";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@CartID", cartId);
                        int rowsAffected = cmd.ExecuteNonQuery();
                        return rowsAffected > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"RemoveCartItem error: {ex.Message}");
                return false;
            }
        }

        public bool UpdateCartItemQuantity(int cartId, int quantityChange)
        {
            try
            {
                using (SqlConnection con = DataAccess.OpenConnection())
                {
                    string query = @"UPDATE Cart 
                                    SET Quantity = Quantity + @QuantityChange
                                    WHERE CartID = @CartID
                                    AND (Quantity + @QuantityChange) > 0";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@CartID", cartId);
                        cmd.Parameters.AddWithValue("@QuantityChange", quantityChange);

                        int rowsAffected = cmd.ExecuteNonQuery();
                        return rowsAffected > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"UpdateCartItemQuantity error: {ex.Message}");
                return false;
            }
        }

        public bool ClearCart(int customerId)
        {
            try
            {
                using (SqlConnection con = DataAccess.OpenConnection())
                {
                    string query = "DELETE FROM Cart WHERE CustomerID = @CustomerID";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@CustomerID", customerId);
                        int rowsAffected = cmd.ExecuteNonQuery();
                        return rowsAffected >= 0; // Returns true even if cart was empty
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"ClearCart error: {ex.Message}");
                return false;
            }
        }
    }
}
   