using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace GadgetHubWebService.Models
{
   
    
        public class DistributorProduct
        {
            public int DistributorProductID { get; set; }
            public int DistributorID { get; set; }
            public int ProductID { get; set; }
            public string ProductName { get; set; }
            public decimal UnitPrice { get; set; }
            public int StockQuantity { get; set; }
        }
    }