using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace GadgetHubWebService.Models
{
    public class QuotationResponse
    {
        public int ResponseID { get; set; }
        public int RequestID { get; set; }
        public int ProductID { get; set; }
        public string ProductName { get; set; }
        public string DistributorName { get; set; }
        public decimal PricePerUnit { get; set; }
        public int AvailableQuantity { get; set; }
        public int EstimatedDeliveryDays { get; set; }
        public DateTime ResponseDate { get; set; }
        public string Status { get; set; }
    }
}