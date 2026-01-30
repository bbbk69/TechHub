using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Stripe.Checkout;
using Stripe;

namespace Assignment
{
    public partial class Cart : BasePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                // Check if the checkout was successful
                if (Request.QueryString["checkout"] == "success")
                {
                    if (Session["Email"] != null)
                    {
                        string userEmail = Session["Email"].ToString();
                        ClearUserCart(userEmail); // Clear the user's cart
                        lblCartMessage.Text = "Thank you for your purchase! Your cart has been cleared.";
                        lblCartMessage.Visible = true;
                    }
                }

                BindCart();
            }
        }

        private void BindCart()
        {
            List<CartItem> cartItems;

            if (Session["Email"] != null) // User is signed in
            {
                string userEmail = Session["Email"].ToString();
                cartItems = GetCartFromDatabase(userEmail); // Retrieve cart from database
            }
            else // User is not signed in
            {
                cartItems = GetCartFromSession(); // Retrieve cart from session
            }

            if (cartItems != null && cartItems.Count > 0)
            {
                rptCart.DataSource = cartItems;
                rptCart.DataBind();
            }
            else
            {
                lblCartMessage.Visible = true;
                rptCart.Visible = false;
                btnCheckout.Visible = false;
            }
        }

        private List<CartItem> GetCartFromDatabase(string userEmail)
        {
            List<CartItem> cartItems = new List<CartItem>();

            string connectionString = ConfigurationManager.ConnectionStrings["TechhubDB"].ConnectionString;
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"
                    SELECT p.ProductID, p.Name AS ProductName, p.Price, p.images, c.Quantity
                    FROM Cart c
                    INNER JOIN Products p ON c.ProductID = p.ProductID
                    WHERE c.UserID = @UserID";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@UserID", userEmail);

                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    cartItems.Add(new CartItem
                    {
                        ProductID = Convert.ToInt32(reader["ProductID"]),
                        ProductName = reader["ProductName"].ToString(),
                        Price = Convert.ToDecimal(reader["Price"]),
                        Quantity = Convert.ToInt32(reader["Quantity"]),
                        ImageUrl = reader["images"].ToString()
                    });
                }
            }

            return cartItems;
        }

        private List<CartItem> GetCartFromSession()
        {
            var sessionCart = Session["Cart"] as Dictionary<int, int>;

            if (sessionCart == null || sessionCart.Count == 0)
                return null;

            List<CartItem> cartItems = new List<CartItem>();

            string connectionString = ConfigurationManager.ConnectionStrings["TechhubDB"].ConnectionString;
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT ProductID, Name, Price, images FROM Products WHERE ProductID IN (" + string.Join(",", sessionCart.Keys) + ")";
                SqlCommand cmd = new SqlCommand(query, conn);

                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    int productID = Convert.ToInt32(reader["ProductID"]);
                    cartItems.Add(new CartItem
                    {
                        ProductID = productID,
                        ProductName = reader["Name"].ToString(),
                        Price = Convert.ToDecimal(reader["Price"]),
                        Quantity = sessionCart[productID],
                        ImageUrl = reader["ImageUrl"].ToString()
                    });
                }
            }

            return cartItems;
        }

        protected void rptCart_ItemCommand(object source, System.Web.UI.WebControls.RepeaterCommandEventArgs e)
        {
            int productID = Convert.ToInt32(e.CommandArgument);

            if (e.CommandName == "Remove")
            {
                RemoveFromCart(productID);
            }
            else if (e.CommandName == "Update")
            {
                TextBox txtQuantity = (TextBox)e.Item.FindControl("txtQuantity");
                if (int.TryParse(txtQuantity.Text, out int quantity) && quantity > 0)
                {
                    UpdateCart(productID, quantity);
                }
            }

            BindCart(); // Refresh the cart
        }

        protected void rptCart_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            // Check if the current item is the footer
            if (e.Item.ItemType == ListItemType.Footer)
            {
                // Find the Literal control in the footer
                Literal litGrandTotal = (Literal)e.Item.FindControl("litGrandTotal");

                if (litGrandTotal != null)
                {
                    // Calculate the grand total
                    decimal grandTotal = 0;
                    foreach (RepeaterItem item in rptCart.Items)
                    {
                        if (item.ItemType == ListItemType.Item || item.ItemType == ListItemType.AlternatingItem)
                        {
                            // Find the TotalPrice for each item (assuming it's stored in a hidden field or calculated)
                            HiddenField hfTotalPrice = (HiddenField)item.FindControl("hfTotalPrice");
                            if (hfTotalPrice != null && decimal.TryParse(hfTotalPrice.Value, out decimal itemTotal))
                            {
                                grandTotal += itemTotal;
                            }
                        }
                    }

                    // Update the Literal control with the grand total
                    litGrandTotal.Text = grandTotal.ToString("F2");
                }
            }
        }

        private void RemoveFromCart(int productID)
        {
            if (Session["Email"] != null) // User is signed in
            {
                string userEmail = Session["Email"].ToString();
                RemoveFromDatabaseCart(userEmail, productID);
            }
            else // User is not signed in
            {
                RemoveFromSessionCart(productID);
            }
        }

        private void RemoveFromDatabaseCart(string userEmail, int productID)
        {
            string connectionString = ConfigurationManager.ConnectionStrings["TechhubDB"].ConnectionString;
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "DELETE FROM Cart WHERE UserID = @UserID AND ProductID = @ProductID";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@UserID", userEmail);
                cmd.Parameters.AddWithValue("@ProductID", productID);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        private void RemoveFromSessionCart(int productID)
        {
            var sessionCart = Session["Cart"] as Dictionary<int, int>;
            if (sessionCart != null && sessionCart.ContainsKey(productID))
            {
                sessionCart.Remove(productID);
                Session["Cart"] = sessionCart;
            }
        }

        private void UpdateCart(int productID, int quantity)
        {
            if (Session["Email"] != null) // User is signed in
            {
                string userEmail = Session["Email"].ToString();
                UpdateDatabaseCart(userEmail, productID, quantity);
            }
            else // User is not signed in
            {
                UpdateSessionCart(productID, quantity);
            }
        }

        private void UpdateDatabaseCart(string userEmail, int productID, int quantity)
        {
            string connectionString = ConfigurationManager.ConnectionStrings["TechhubDB"].ConnectionString;
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "UPDATE Cart SET Quantity = @Quantity WHERE UserID = @UserID AND ProductID = @ProductID";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@UserID", userEmail);
                cmd.Parameters.AddWithValue("@ProductID", productID);
                cmd.Parameters.AddWithValue("@Quantity", quantity);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        private void UpdateSessionCart(int productID, int quantity)
        {
            var sessionCart = Session["Cart"] as Dictionary<int, int>;
            if (sessionCart != null && sessionCart.ContainsKey(productID))
            {
                sessionCart[productID] = quantity;
                Session["Cart"] = sessionCart;
            }
        }

        protected void btnCheckout_Click(object sender, EventArgs e)
        {
            if (Session["Email"] == null)
            {
                Response.Redirect("index.aspx"); // Redirect to login page
            }
            else
            {
                // Get cart items and calculate the total amount
                List<CartItem> cartItems = GetCartFromDatabase(Session["Email"].ToString());
                decimal totalAmount = cartItems.Sum(item => item.TotalPrice);

                // Save cart data to Session for the receipt
                Session["ReceiptItems"] = cartItems;
                Session["TotalAmount"] = totalAmount;

                // Log the sale for each item in the cart
                foreach (var item in cartItems)
                {
                    LogSale(item.ProductID, Session["Email"].ToString(), item.Quantity, item.TotalPrice);
                }

                // Create Stripe session
                StripeConfiguration.ApiKey = "sk_test_51QnF2FGDqvpiYChVYCQxB2eZCs1xvIapoXZiwFCuN1BKqCqnJOHZKeNocNCc7157a7D2WubFVm8P4uo8Qw8S01JJ00wAWs1TVA"; // Replace with your Stripe Secret Key

                var options = new SessionCreateOptions
                {
                    PaymentMethodTypes = new List<string> { "card" },
                    LineItems = cartItems.Select(item => new SessionLineItemOptions
                    {
                        PriceData = new SessionLineItemPriceDataOptions
                        {
                            Currency = "sgd", // Currency code
                            ProductData = new SessionLineItemPriceDataProductDataOptions
                            {
                                Name = item.ProductName,
                            },
                            UnitAmount = (long)(item.Price * 100), // Amount in cents
                        },
                        Quantity = item.Quantity,
                    }).ToList(),
                    Mode = "payment", // Payment mode
                    SuccessUrl = "http://localhost:8976/Checkout.aspx", // Redirect URL after successful payment
                    CancelUrl = "http://your-site.com/cancel", // Redirect URL if payment is canceled
                };

                var service = new SessionService();
                Session session = service.Create(options);

                // Redirect to Stripe Checkout
                Response.Redirect(session.Url);


            }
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

        private void LogSale(int productID, string userEmail, int quantity, decimal totalAmount)
        {
            string connectionString = ConfigurationManager.ConnectionStrings["TechhubDB"].ConnectionString;
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"
            INSERT INTO Sales (ProductID, UserEmail, Quantity, TotalAmount)
            VALUES (@ProductID, @UserEmail, @Quantity, @TotalAmount)";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@ProductID", productID);
                cmd.Parameters.AddWithValue("@UserEmail", userEmail);
                cmd.Parameters.AddWithValue("@Quantity", quantity);
                cmd.Parameters.AddWithValue("@TotalAmount", totalAmount);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public class CartItem
        {
            public int ProductID { get; set; }
            public string ProductName { get; set; }
            public decimal Price { get; set; }
            public int Quantity { get; set; }
            public string ImageUrl { get; set; }
            public decimal TotalPrice => Price * Quantity;
        }
    }

}
