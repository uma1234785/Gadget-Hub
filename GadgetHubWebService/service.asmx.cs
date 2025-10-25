using GadgetHubWebService.AppLogic;
using GadgetHubWebService.DataAccessLayer;
using GadgetHubWebService.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Services;

namespace GadgetHubWebService
{
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]
    public class service : System.Web.Services.WebService
    {
        [WebMethod]
        public string RegisterUser(string username, string password, string email, string role)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(username) || username.Length < 4)
                    return "Username must be at least 4 characters";

                if (string.IsNullOrWhiteSpace(password) || password.Length < 6)
                    return "Password must be at least 6 characters";

                if (string.IsNullOrWhiteSpace(email) || !IsValidEmail(email))
                    return "Please enter a valid email address";

                if (string.IsNullOrWhiteSpace(role) || role == "Select")
                    return "Please select a valid role";

                if (UserManagement.CheckUsernameExists(username))
                    return "Username already exists";

                if (UserManagement.CheckEmailExists(email))
                    return "Email already registered";

                string hashedPassword = HashPassword(password);
                bool success = UserManagement.Register(username, hashedPassword, email, role);
                return success ? "success" : "Registration failed. Please try again.";
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Registration error: {ex}");
                return "Registration failed. Please try again.";
            }
        }

        [WebMethod]
        public User LoginUser(string username, string password)
        {
            try
            {
                string hashedPassword = HashPassword(password);
                var user = UserManagement.Login(username, hashedPassword);
                return user;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Login error: {ex}");
                return null;
            }
        }



        private string HashPassword(string password)
        {
            using (var sha256 = System.Security.Cryptography.SHA256.Create())
            {
                byte[] hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                StringBuilder sb = new StringBuilder();
                foreach (byte b in hashedBytes)
                {
                    sb.Append(b.ToString("x2"));
                }
                return sb.ToString();
            }
        }

        private bool IsValidEmail(string email)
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
        [WebMethod]
        public bool CheckUsernameExists(string username)
        {
            try
            {
                return UserManagement.CheckUsernameExists(username);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"CheckUsernameExists error: {ex}");
                return false;
            }
        }

        [WebMethod]
        public bool CheckEmailExists(string email)
        {
            try
            {
                return UserManagement.CheckEmailExists(email);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"CheckEmailExists error: {ex}");
                return false;
            }
        }
        [WebMethod]
        public Order[] GetCustomerOrders(int customerID)
        {
            try
            {
                var orderManager = new OrderManager();
                return orderManager.GetCustomerOrders(customerID).ToArray();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"GetCustomerOrders error: {ex.Message}");
                return Array.Empty<Order>();
            }
        }
        [WebMethod]
        public Product[] GetAllProducts()
        {
            try
            {
                var productManager = new ProductManager();
                return productManager.GetAllProducts().ToArray();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"GetAllProducts error: {ex.Message}");
                return Array.Empty<Product>();
            }
        }

        [WebMethod]
        public bool AddToCart(int customerID, int productID, int quantity = 1)
        {
            try
            {
                var cartManager = new CartManager();
                return cartManager.AddToCart(customerID, productID, quantity);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"AddToCart error: {ex.Message}");
                return false;
            }
        }
        [WebMethod]
        public CartItem[] GetCartItems(int customerID)
        {
            try
            {
                var cartManager = new CartManager();
                return cartManager.GetCartItems(customerID).ToArray();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"GetCartItems error: {ex.Message}");
                return Array.Empty<CartItem>();
            }
        }
        [WebMethod]
        public bool RemoveCartItem(int cartId)
        {
            try
            {
                var cartManager = new CartManager();
                return cartManager.RemoveCartItem(cartId);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"RemoveCartItem error: {ex.Message}");
                return false;
            }
        }
        [WebMethod]
        public OrderResult CreateOrder(int customerId, CartItem[] cartItems, string shippingAddress)
        {
            var result = new OrderResult { Success = false };

            try
            {
                var orderManager = new OrderManager();
                return orderManager.CreateOrder(customerId, cartItems, shippingAddress);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"CreateOrder error: {ex.Message}");
                result.Message = "Error creating order. Please try again.";
                return result;
            }
        }



        [WebMethod]
        public List<Order> GetAllOrdersWithItems()
        {
            try
            {
                return new OrderManager().GetAllOrdersWithItems();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Service Error: {ex}");
                return new List<Order>();
            }
        }

        [WebMethod]
        public bool UpdateOrderStatus(int orderId, string newStatus)
        {
            try
            {
                // Validate status input
                var validStatuses = new List<string> { "Pending", "Processing", "Shipped", "Delivered", "Cancelled", "Confirmed" };
                if (!validStatuses.Contains(newStatus))
                {
                    System.Diagnostics.Debug.WriteLine($"Invalid status: {newStatus}");
                    return false;
                }

                var orderManager = new OrderManager();
                bool success = orderManager.UpdateOrderStatus(orderId, newStatus);

                System.Diagnostics.Debug.WriteLine($"Update result for order {orderId}: {success}");
                return success;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"UpdateOrderStatus error: {ex.Message}");
                return false;
            }
        }
        [WebMethod]
        public string TestOrderData()
        {
            try
            {
                using (SqlConnection con = DataAccess.OpenConnection())
                {
                    string query = @"SELECT 
                            COUNT(o.OrderID) AS OrderCount,
                            MAX(o.OrderID) AS LastOrderID,
                            MAX(u.Username) AS SampleCustomer
                        FROM Orders o
                        JOIN Users u ON o.CustomerID = u.UserID";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                return $"Orders: {reader["OrderCount"]}, " +
                                       $"Last ID: {reader["LastOrderID"]}, " +
                                       $"Customer: {reader["SampleCustomer"]}";
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                return $"ERROR: {ex.Message}";
            }
            return "No data found";
        }
        [WebMethod]
        public bool CreateQuotationRequest(int distributorId, int productId, int quantity)
        {
            try
            {
                var manager = new QuotationManager();
                return manager.CreateQuotationRequest(distributorId, productId, quantity);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"CreateQuotationRequest error: {ex.Message}");
                return false;
            }
        }

        [WebMethod]
        public List<QuotationRequest> GetAllQuotationRequests()
        {
            try
            {
                var manager = new QuotationManager();
                return manager.GetAllQuotationRequests();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"GetAllQuotationRequests error: {ex.Message}");
                return new List<QuotationRequest>();
            }
        }

        [WebMethod]
        public List<Distributor> GetDistributors()
        {
            try
            {
                var manager = new QuotationManager();
                return manager.GetDistributors();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"GetDistributors error: {ex.Message}");
                return new List<Distributor>();
            }
        }

        [WebMethod]
        public List<DistributorProduct> GetProductsByDistributor(int distributorId)
        {
            try
            {
                var manager = new QuotationManager();
                return manager.GetProductsByDistributor(distributorId);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"GetProductsByDistributor error: {ex.Message}");
                return new List<DistributorProduct>();
            }
        }

        [WebMethod]
        public List<Product> GetProducts()
        {
            try
            {
                var manager = new QuotationManager();
                return manager.GetProducts();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"GetProducts error: {ex.Message}");
                return new List<Product>();
            }
        }
        [WebMethod]
        public bool DeleteQuotationRequest(int requestId)
        {
            try
            {
                var manager = new QuotationManager();
                return manager.DeleteQuotationRequest(requestId);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"DeleteQuotationRequest error: {ex.Message}");
                return false;
            }
        }
        [WebMethod]
        public bool AddDistributor(string name, string email, string contact, int userId)
        {
            try
            {
                var manager = new DistributorManager();
                return manager.AddDistributor(name, email, contact, userId);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"AddDistributor error: {ex.Message}");
                return false;
            }
        }

        [WebMethod]
        public List<Distributor> GetAllDistributors()
        {
            try
            {
                var manager = new DistributorManager();
                return manager.GetAllDistributors();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"GetAllDistributors error: {ex.Message}");
                return new List<Distributor>();
            }
        }

        [WebMethod]
        public bool UpdateDistributor(int distributorId, string name, string email, string contact)
        {
            try
            {
                var manager = new DistributorManager();
                return manager.UpdateDistributor(distributorId, name, email, contact);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"UpdateDistributor error: {ex.Message}");
                return false;
            }
        }

        [WebMethod]
        public bool DeleteDistributor(int distributorId)
        {
            try
            {
                var manager = new DistributorManager();
                return manager.DeleteDistributor(distributorId);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"DeleteDistributor error: {ex.Message}");
                return false;
            }
        }

        [WebMethod]
        public List<DistributorProduct> GetDistributorProducts(int distributorId)
        {
            try
            {
                var manager = new DistributorManager();
                return manager.GetDistributorProducts(distributorId);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"GetDistributorProducts error: {ex.Message}");
                return new List<DistributorProduct>();
            }
        }
        [WebMethod]
        public List<QuotationResponse> GetQuotationResponses()
        {
            try
            {
                var manager = new ResponseManager();
                return manager.GetQuotationResponses();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"GetQuotationResponses error: {ex.Message}");
                return new List<QuotationResponse>();
            }
        }

        [WebMethod]
        public bool AcceptQuotation(int responseId)
        {
            try
            {
                var manager = new ResponseManager();
                return manager.AcceptQuotation(responseId);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"AcceptQuotation error: {ex.Message}");
                return false;
            }
        }

        [WebMethod]
        public bool RejectQuotation(int responseId)
        {
            try
            {
                var manager = new ResponseManager();
                return manager.RejectQuotation(responseId);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"RejectQuotation error: {ex.Message}");
                return false;
            }
        }

        [WebMethod]
        public DistributorOrder[] GetDistributorOrders()
        {
            try
            {
                var manager = new DistributorOrderManager();
                var orders = manager.GetDistributorOrders();
                System.Diagnostics.Debug.WriteLine($"DEBUG: Service returning {orders.Length} orders");
                return orders;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"ERROR in GetAllDistributorOrders: {ex}");
                return Array.Empty<DistributorOrder>();
            }
        }
        [WebMethod]
        public bool AcceptQuotationRequest(int requestId)
        {
            try
            {
                var manager = new QuotationManager();
                return manager.UpdateQuotationRequestStatus(requestId, "Accepted");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"AcceptQuotationRequest error: {ex}");
                return false;
            }
        }

        [WebMethod]
        public bool RejectQuotationRequest(int requestId)
        {
            try
            {
                var manager = new QuotationManager();
                return manager.UpdateQuotationRequestStatus(requestId, "Rejected");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"RejectQuotationRequest error: {ex}");
                return false;
            }
        }
        [WebMethod]
        public QuotationRequest[] GetPendingQuotationRequests()
        {
            try
            {
                var manager = new QuotationManager();
                return manager.GetPendingQuotationRequests().ToArray();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"GetPendingQuotationRequests error: {ex}");
                return new QuotationRequest[0];
            }
        }

        [WebMethod]
        public QuotationRequest GetQuotationRequestDetails(int requestId)
        {
            try
            {
                var manager = new QuotationManager();
                return manager.GetQuotationRequestDetails(requestId);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"GetQuotationRequestDetails error: {ex}");
                return null;
            }
        }

        [WebMethod]
        public bool CreateQuotationResponse(int requestId, decimal pricePerUnit, int availableQuantity, int deliveryDays)
        {
            try
            {
                var manager = new ResponseManager();
                return manager.CreateQuotationResponse(requestId, pricePerUnit, availableQuantity, deliveryDays);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"CreateQuotationResponse error: {ex}");
                return false;
            }
        }

        [WebMethod]
        public bool DeleteQuotationResponse(int responseId)
        {
            try
            {
                var manager = new ResponseManager();
                return manager.DeleteQuotationResponse(responseId);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"DeleteQuotationResponse error: {ex}");
                return false;
            }
        }
       
        [WebMethod]
        public bool AcceptDistributorOrder(int distributorOrderId)
        {
            try
            {
                var manager = new DistributorOrderManager();
                return manager.AcceptDistributorOrder(distributorOrderId);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"AcceptDistributorOrder error: {ex}");
                return false;
            }
        }


        [WebMethod]
        public bool RejectDistributorOrder(int distributorOrderId)
        {
            try
            {
                var manager = new DistributorOrderManager();
                return manager.RejectDistributorOrder(distributorOrderId);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"RejectDistributorOrder error: {ex}");
                return false;
            }
        }
        

       

    }
}
        