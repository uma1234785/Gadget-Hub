using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace GadgetHubWebService.Models
{
   
       
        
        public class DistributorOrder
        {
            public int DistributorOrderID { get; set; }
            public string DistributorName { get; set; }
            public string ProductName { get; set; }
            public int Quantity { get; set; }
            public decimal FinalPrice { get; set; }
            public string Status { get; set; }
           
        }
    }


    
