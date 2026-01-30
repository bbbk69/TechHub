using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;

namespace Assignment
{
    public partial class Laptops : BasePage
    {
        string connectionString = ConfigurationManager.ConnectionStrings["TechhubDB"].ConnectionString;
        protected void Page_Load(object sender, EventArgs e)
        {
            string connectionString = ConfigurationManager.ConnectionStrings["TechhubDB"].ConnectionString;

            if (!IsPostBack)
            {
                LoadProducts();
            }
        }

        private void LoadProducts()
        {
            // Fetch products for Laptops category
            string laptopQuery = "SELECT * FROM Products WHERE Category = 'Laptop'";
            rptLaptops.DataSource = GetProducts(laptopQuery);
            rptLaptops.DataBind();

        
        }

        private DataTable GetProducts(string query)
        {
            // Connect to the database and fetch products
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                DataTable productTable = new DataTable();
                adapter.Fill(productTable);
                return productTable;
            }
        }
    }
}