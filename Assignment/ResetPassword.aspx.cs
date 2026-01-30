using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Salt_Password_Sample;

namespace Assignment
{
    public partial class ResetPassword : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            string token = Request.QueryString["token"];

            if (string.IsNullOrEmpty(token) || !IsValidToken(token))
            {
                ShowMessage("Invalid or expired reset link", true);
                btnReset.Visible = false;
            }
        }

        private bool IsValidToken(string token)
        {
            using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["TechHubDB"].ConnectionString))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand(
                    "SELECT Email FROM PasswordResetTokens WHERE Token = @Token AND ExpiryDate > GETDATE()", conn);
                cmd.Parameters.AddWithValue("@Token", token);

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        ViewState["Email"] = reader["Email"].ToString();
                        ViewState["Token"] = token;
                        return true;
                    }
                }
            }
            return false;
        }
        protected void btnReset_Click(object sender, EventArgs e)
        {
            // Get the email from the ViewState (assuming the email was stored when the reset process was initiated)
            string email = ViewState["Email"]?.ToString();

            if (string.IsNullOrEmpty(email))
            {
                ShowMessage("Invalid reset request", true);
                return;
            }

            // Compute the hash of the new password (you can use your preferred hashing method)
            string hashedPassword = Hash.ComputeHash(txtNewPassword.Text, "SHA512", null);

            // Open a connection to the database
            using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["TechhubDB"].ConnectionString))
            {
                conn.Open();

                // Check if the user exists with the provided email
                bool exists = false;
                using (SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM [Registration] WHERE Email = @Email", conn))
                {
                    cmd.Parameters.AddWithValue("@Email", email);
                    exists = (int)cmd.ExecuteScalar() > 0;
                }

                // If the email doesn't exist, show an alert
                if (!exists)
                {
                    ShowMessage("Email not found!", true);
                }
                else
                {
                    // Update the user's password in the database with the hashed password
                    string updateQuery = "UPDATE Registration SET Password = @Password WHERE Email = @Email";
                    SqlCommand updateCmd = new SqlCommand(updateQuery, conn);
                    updateCmd.Parameters.AddWithValue("@Password", hashedPassword);
                    updateCmd.Parameters.AddWithValue("@Email", email);
                    updateCmd.ExecuteNonQuery();

                    // Show success message
                    ShowMessage("Password updated successfully. You can now login with your new password.");
                }
            }

            // Redirect to the login page after a short delay
            Response.AddHeader("REFRESH", "5;URL=index.aspx");
        }

        private void ShowMessage(string message, bool isError = false)
        {
            lblMessage.Text = message;
            lblMessage.CssClass = isError ? "alert alert-danger" : "alert alert-success";
            lblMessage.Visible = true;
        }
    }

}