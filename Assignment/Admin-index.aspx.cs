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
    public partial class Admin_index : System.Web.UI.Page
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
            // Fetch products for Laptops category
            string laptopQuery = "SELECT TOP 4 * FROM Products WHERE Category = 'Laptop'";
            rptLaptops.DataSource = GetProducts(laptopQuery);
            rptLaptops.DataBind();

            // Fetch products for Peripherals category
            string peripheralQuery = "SELECT TOP 4 * FROM Products WHERE Category = 'Peripheral'";
            rptPeripherals.DataSource = GetProducts(peripheralQuery);
            rptPeripherals.DataBind();

            // Fetch products for new release category
            string laptopQuery2 = "SELECT * FROM Products WHERE Category = 'Laptop' ORDER BY ProductID DESC OFFSET 0 ROWS FETCH NEXT 4 ROWS ONLY";
            rptLaptops2.DataSource = GetProducts(laptopQuery2);
            rptLaptops2.DataBind();

            // Fetch products for Peripherals category
            string peripheralQuery2 = "SELECT * FROM Products WHERE Category = 'Peripheral' ORDER BY ProductID DESC OFFSET 0 ROWS FETCH NEXT 4 ROWS ONLY";
            rptPeripherals2.DataSource = GetProducts(peripheralQuery2);
            rptPeripherals2.DataBind();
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