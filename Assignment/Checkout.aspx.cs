using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using static Assignment.Cart;

namespace Assignment
{
    public partial class Checkout : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                // Check if receipt data exists
                if (Session["ReceiptItems"] != null && Session["TotalAmount"] != null)
                {
                    List<CartItem> cartItems = (List<CartItem>)Session["ReceiptItems"];
                    decimal totalAmount = (decimal)Session["TotalAmount"];
                    string userEmail = Session["Email"].ToString();

                    // Store order in the database
                    int orderId = SaveOrderToDatabase(userEmail, totalAmount, cartItems);

                    // Display receipt
                    rptReceipt.DataSource = cartItems;
                    rptReceipt.DataBind();
                    litGrandTotal.Text = totalAmount.ToString("C");
                    pnlReceipt.Visible = true;

                    // Clear the cart and session data
                    ClearUserCart(userEmail);
                    Session.Remove("ReceiptItems");
                    Session.Remove("TotalAmount");
                }
                else
                {
                    lblMessage.Text = "No receipt data found. Your order may have already been processed.";
                    lblMessage.Visible = true;
                }

            }
        }

        private int SaveOrderToDatabase(string userEmail, decimal totalAmount, List<CartItem> cartItems)
        {
            string connectionString = ConfigurationManager.ConnectionStrings["TechhubDB"].ConnectionString;
            int orderId = 0;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                // Insert into Orders table
                string orderQuery = "INSERT INTO Orders (UserID, OrderDate, TotalAmount) OUTPUT INSERTED.OrderID VALUES (@UserID, @OrderDate, @TotalAmount)";
                using (SqlCommand cmd = new SqlCommand(orderQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@UserID", userEmail);
                    cmd.Parameters.AddWithValue("@OrderDate", DateTime.Now);
                    cmd.Parameters.AddWithValue("@TotalAmount", totalAmount);

                    orderId = (int)cmd.ExecuteScalar(); // Get the OrderID of the newly inserted order
                }

                // Insert items into OrderItems table
                foreach (var item in cartItems)
                {
                    string itemQuery = "INSERT INTO OrderItems (OrderID, ProductName, Quantity, Price, TotalPrice) VALUES (@OrderID, @ProductName, @Quantity, @Price, @TotalPrice)";
                    using (SqlCommand cmd = new SqlCommand(itemQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@OrderID", orderId);
                        cmd.Parameters.AddWithValue("@ProductName", item.ProductName);
                        cmd.Parameters.AddWithValue("@Quantity", item.Quantity);
                        cmd.Parameters.AddWithValue("@Price", item.Price);
                        cmd.Parameters.AddWithValue("@TotalPrice", item.TotalPrice);

                        cmd.ExecuteNonQuery();
                    }
                }
            }

            return orderId;
        }
        private void ClearUserCart(string userEmail)
        {
            string connectionString = ConfigurationManager.ConnectionStrings["TechhubDB"].ConnectionString;
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "DELETE FROM Cart WHERE UserID = @UserID";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@UserID", userEmail);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

    }
}