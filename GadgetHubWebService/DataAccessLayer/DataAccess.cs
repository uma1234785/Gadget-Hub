using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace GadgetHubWebService.DataAccessLayer
{
    public class DataAccess
    {

        public static SqlConnection OpenConnection()
        {
            string sqlConnectionString = @"Server=DESKTOP-B27TF2I\SQLEXPRESS;Database=GadgetHubDB3;Trusted_Connection=True;";
            SqlConnection con = new SqlConnection(sqlConnectionString);
            con.Open(); 
            return con;
        }
    }
}