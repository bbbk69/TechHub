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
    public partial class VerifyEmail2 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            string token = Request.QueryString["token"];
            if (!string.IsNullOrEmpty(token))
            {
                using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["TechhubDB"].ConnectionString))
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("SELECT Email, ExpiryDate FROM EmailVerification WHERE VerificationToken = @Token", conn);
                    cmd.Parameters.AddWithValue("@Token", token);
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.Read())
                    {
                        string email = reader["Email"].ToString();
                        DateTime expiryDate = Convert.ToDateTime(reader["ExpiryDate"]);
                        reader.Close();

                        if (expiryDate < DateTime.UtcNow)
                        {
                            ShowError("Verification link has expired.");
                            return;
                        }

                        // Mark email as verified in Registration table
                        SqlCommand updateCmd = new SqlCommand("UPDATE Registration SET EmailVerified = 1 WHERE Email = @Email", conn);
                        updateCmd.Parameters.AddWithValue("@Email", email);
                        updateCmd.ExecuteNonQuery();

                        // Remove the token after verification
                        SqlCommand deleteCmd = new SqlCommand("DELETE FROM EmailVerification WHERE Email = @Email", conn);
                        deleteCmd.Parameters.AddWithValue("@Email", email);
                        deleteCmd.ExecuteNonQuery();

                        ShowSuccess("Your email was verified. You can continue using the application.");
                    }
                    else
                    {
                        ShowError("Invalid or expired verification link.");
                    }
                }
            }
            else
            {
                ShowError("Invalid request.");
            }
        }

        private void ShowError(string message)
        {
            StatusIcon.Controls.Clear();
            StatusIcon.Controls.Add(new LiteralControl(@"<div class='circle error-circle'> <span class='icon'>✕</span></div>"));
            lblMessage.Text = message;
            lblMessage.CssClass = "message error";
        }

        private void ShowSuccess(string message)
        {
            StatusIcon.Controls.Clear();
            StatusIcon.Controls.Add(new LiteralControl(@"<div class='circle success-circle'><span class='icon'>✓</span></div>"));
            lblMessage.Text = message;
            lblMessage.CssClass = "message success";
        }
   
    }
}