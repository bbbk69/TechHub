using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Assignment
{
    public partial class Admin_Chart : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                // Fetch sales data and bind it to the chart
                var salesData = GetSalesData();

                // Explicitly set the chart's X and Y values
                salesChart.Series[0].XValueMember = "ProductName";
                salesChart.Series[0].YValueMembers = "TotalSales";

                salesChart.DataSource = salesData;
                salesChart.DataBind();
            }
        }

        private List<SalesData> GetSalesData()
        {
            string connectionString = ConfigurationManager.ConnectionStrings["TechhubDB"].ConnectionString;
            string query = @"
                SELECT p.ProductID, SUM(s.TotalAmount) AS TotalSales
                FROM Sales s
                JOIN Products p ON s.ProductID = p.ProductID
                GROUP BY p.ProductID";

            List<SalesData> salesData = new List<SalesData>();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand(query, conn);
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    salesData.Add(new SalesData
                    {
                        ProductName = reader["ProductID"].ToString(),
                        TotalSales = Convert.ToDecimal(reader["TotalSales"])
                    });
                }
            }

            return salesData;
        }
        public class SalesData
        {
            public string ProductName{ get; set; }
            public decimal TotalSales { get; set; }
        }
    }
}