using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace GadgetHubWebService.Models
{
    public class Distributor
    {
        public int  DistributorID { get; set; }

        public int UsertID { get; set; }
        public string Name { get; set; }
        public string Email{ get; set; }
        public string Contact { get; set; }

    }
}