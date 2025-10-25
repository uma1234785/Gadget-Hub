using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace GadgetHubWebService.Models
{
    public class Order
    {
        public int OrderID { get; set; }
        public int CustomerID { get; set; }
        public string CustomerName { get; set; }
        public DateTime OrderDate { get; set; }
        public decimal TotalAmount { get; set; }
        public int ItemCount { get; set; }
        public string Status { get; set; }

        public string ShippingAddress { get; set; }
        public List<OrderItem> Items { get; set; } = new List<OrderItem>();
    }
}