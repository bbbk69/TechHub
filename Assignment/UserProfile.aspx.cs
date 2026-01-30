using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Salt_Password_Sample;

namespace Assignment
{
    public partial class UserProfile : BasePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                // Load user details when the page loads
                LoadUserDetails();

                LoadOrderHistory();
            }
        }

        private void LoadUserDetails()
        {
            // Fetch the current user's email from the session
            string email = Session["Email"].ToString(); // Ensure session is set during login

            string connectionString = ConfigurationManager.ConnectionStrings["TechhubDB"].ConnectionString;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT First_Name, Last_Name, Email, Contact FROM Registration WHERE Email = @Email";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Email", email);
                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.Read())
                    {
                        txtFirstName.Text = reader["First_Name"].ToString();
                        txtLastName.Text = reader["Last_Name"].ToString();
                        txtEmail.Text = reader["Email"].ToString();    
                        txtContact.Text = reader["Contact"].ToString();       
                    }
                    conn.Close();
                }
            }
        }
        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            string email = Session["Email"].ToString(); // Ensure session is set during login
            string firstname = txtFirstName.Text;
            string lastname = txtLastName.Text;
            string contact = txtContact.Text;
            string newEmail = txtEmail.Text;

            // Update the database
            string connectionString = ConfigurationManager.ConnectionStrings["TechhubDB"].ConnectionString;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "UPDATE Registration SET Email = @NewEmail, First_Name = @FirstName, Last_Name = @LastName, Contact=@Contact WHERE Email = @Email";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Email", email);
                    cmd.Parameters.AddWithValue("@FirstName", firstname);
                    cmd.Parameters.AddWithValue("@LastName", lastname);
                    cmd.Parameters.AddWithValue("@Contact", contact);
                    cmd.Parameters.AddWithValue("@NewEmail", newEmail); // New email entered in the form


                    conn.Open();
                    int rowsAffected = cmd.ExecuteNonQuery();
                    conn.Close();

                    if (rowsAffected > 0)
                    {
                        lblMessage.Text = "Profile updated successfully!";

                        // Update session value with the new email if it's changed
                        if (email != newEmail)
                        {
                            Session["Email"] = newEmail; // Update session with the new email
                        }

                        LoadUserDetails(); // Refresh the displayed data
                    }
                    else
                    {
                        lblMessage.Text = "Failed to update profile.";
                    }
                }
            }
        }

        protected void SwitchView(object sender, EventArgs e)
        {
            // Get the CommandArgument from the clicked button to determine which view to show
            int viewIndex = Convert.ToInt32(((Button)sender).CommandArgument);

            // Hide all the panels
            pnlProfile.CssClass = "view-container";
            pnlAddress.CssClass = "view-container";
            pnlOrders.CssClass = "view-container";
            pnlPassword.CssClass = "view-container";

            // Show the selected panel
            switch (viewIndex)
            {
                case 0:
                    pnlProfile.CssClass = "view-container active"; // Show Profile
                    break;
                case 1:
                    pnlAddress.CssClass = "view-container active"; // Show Address
                    break;
                case 2:
                    pnlOrders.CssClass = "view-container active"; // Show Orders
                    break;
                case 3:
                    pnlPassword.CssClass = "view-container active"; // Show Password
                    break;
            }

            // Update the active class for buttons
            btnProfile.CssClass = "sidebar-button " + (viewIndex == 0 ? "active" : "");
            btnAddress.CssClass = "sidebar-button " + (viewIndex == 1 ? "active" : "");
            btnOrders.CssClass = "sidebar-button " + (viewIndex == 2 ? "active" : "");
            btnPassword.CssClass = "sidebar-button " + (viewIndex == 3 ? "active" : "");
        }

        protected void btnChangePassword_Click(object sender, EventArgs e)
        {
            string email = Session["Email"].ToString(); // Ensure session is set during login
            string newPassword = txtNewPassword.Text;
            string confirmPassword = txtConfirmPassword.Text;

            // Check if new password and confirm password match
            if (newPassword != confirmPassword)
            {
                lblPasswordMessage.Text = "Passwords do not match!";
                lblPasswordMessage.CssClass = "text-danger";
                return;
            }

            // Hash the new password
            string hashedPassword = Hash.ComputeHash(newPassword, "SHA512", null);

            // Update password in the database
            string connectionString = ConfigurationManager.ConnectionStrings["TechhubDB"].ConnectionString;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "UPDATE Registration SET Password = @Password WHERE Email = @Email";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Email", email);
                    cmd.Parameters.AddWithValue("@Password", hashedPassword); // Storing the hashed password

                    conn.Open();
                    int rowsAffected = cmd.ExecuteNonQuery();
                    conn.Close();

                    if (rowsAffected > 0)
                    {
                        lblPasswordMessage.Text = "Password changed successfully!";
                        lblPasswordMessage.CssClass = "text-success";
                    }
                    else
                    {
                        lblPasswordMessage.Text = "Failed to change password. Please try again.";
                        lblPasswordMessage.CssClass = "text-danger";
                    }
                }
            } 
        }

        private void LoadOrderHistory()
        {
            string email = Session["Email"].ToString(); // Ensure session is set during login

            string connectionString = ConfigurationManager.ConnectionStrings["TechhubDB"].ConnectionString;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"
            SELECT o.OrderID, o.OrderDate, o.TotalAmount, 
                   oi.ProductName, oi.Quantity, oi.Price, oi.TotalPrice
            FROM Orders o
            INNER JOIN OrderItems oi ON o.OrderID = oi.OrderID
            WHERE o.UserID = @Email
            ORDER BY o.OrderDate DESC";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Email", email);
                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    // Data structure to hold orders and their items
                    List<OrderHistory> orderHistoryList = new List<OrderHistory>();

                    while (reader.Read())
                    {
                        int orderID = reader.GetInt32(reader.GetOrdinal("OrderID"));
                        var existingOrder = orderHistoryList.FirstOrDefault(o => o.OrderID == orderID);

                        if (existingOrder == null)
                        {
                            existingOrder = new OrderHistory
                            {
                                OrderID = orderID,
                                OrderDate = reader.GetDateTime(reader.GetOrdinal("OrderDate")),
                                TotalAmount = reader.GetDecimal(reader.GetOrdinal("TotalAmount")),
                                OrderItems = new List<OrderItem>()
                            };
                            orderHistoryList.Add(existingOrder);
                        }

                        // Add order items
                        existingOrder.OrderItems.Add(new OrderItem
                        {
                            ProductName = reader.GetString(reader.GetOrdinal("ProductName")),
                            Quantity = reader.GetInt32(reader.GetOrdinal("Quantity")),
                            Price = reader.GetDecimal(reader.GetOrdinal("Price")),
                            TotalPrice = reader.GetDecimal(reader.GetOrdinal("TotalPrice"))
                        });
                    }

                    // Bind data to Repeater
                    rptOrders.DataSource = orderHistoryList;
                    rptOrders.DataBind();
                    conn.Close();
                }
            }
        }

        public class OrderHistory
        {
            public int OrderID { get; set; }
            public DateTime OrderDate { get; set; }
            public decimal TotalAmount { get; set; }
            public List<OrderItem> OrderItems { get; set; }
        }

        public class OrderItem
        {
            public string ProductName { get; set; }
            public int Quantity { get; set; }
            public decimal Price { get; set; }
            public decimal TotalPrice { get; set; }
        }
    }
}
