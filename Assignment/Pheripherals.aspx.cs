using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Assignment
{
    public partial class Pheripherals : BasePage
    {
        string connectionString = ConfigurationManager.ConnectionStrings["TechhubDB"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadProducts();
            }
        }

        private void LoadProducts()
        {
          
            // Fetch products for Peripherals category
            string peripheralQuery = "SELECT * FROM Products WHERE Category = 'Peripheral'";
            rptPeripherals.DataSource = GetProducts(peripheralQuery);
            rptPeripherals.DataBind();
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