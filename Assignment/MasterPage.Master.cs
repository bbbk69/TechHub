using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

using System.Data.SqlClient;
using System.Configuration;
using Salt_Password_Sample;
using System.Net.Mail;
using System.Net;



namespace Assignment
{
    public partial class Site1 : System.Web.UI.MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            Session["Search"] = txtSearch.Text;
            Response.Redirect("Search.aspx");
        }

        protected void btnRegister_Click(object sender, EventArgs e)
        {
            Guid newGUID = Guid.NewGuid();
            // Generate a new verification token
            string verificationToken = Guid.NewGuid().ToString();

            // Set the expiry time (e.g., 1 hour from now)
            DateTime expiryTime = DateTime.Now.AddHours(1);

            SqlConnection conn = new
            SqlConnection(ConfigurationManager.ConnectionStrings["TechhubDB"].ConnectionString);
            conn.Open();
            bool exists = false;
            using (SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM [Registration] WHERE Email = @email", conn))
            {
                cmd.Parameters.AddWithValue("Email", txt_RegEmail.Text);
                exists = (int)cmd.ExecuteScalar() > 0;
            }
            //if the email exists, send an alert
            if (exists)
            {
                lblRegisterError.Text = "Email is Taken!";
                lblRegisterError.CssClass = "alert alert-danger"; // Red alert for error
                lblRegisterError.Visible = true;
                ScriptManager.RegisterStartupScript(this, this.GetType(), "ShowLoginModal", "document.getElementById('id02').style.display='block';", true);


            }
            //else, insert
            else
            {
                string insertQuery = "INSERT INTO Registration (Id, First_Name, Last_Name, Email, Password) " + "values (@id, @first, @last, @email, @password)";
                SqlCommand com = new SqlCommand(insertQuery, conn);
                string ePass = Hash.ComputeHash(txt_RegPassword.Text, "SHA512", null);
                com.Parameters.AddWithValue("@password", ePass);
                com.Parameters.AddWithValue("@id", newGUID.ToString());
                com.Parameters.AddWithValue("@email", txt_RegEmail.Text);
                com.Parameters.AddWithValue("@first", txt_FirstName.Text);
                com.Parameters.AddWithValue("@last", txt_LastName.Text);
                com.ExecuteNonQuery();

                // Insert verification token into EmailVerification table
                string insertTokenQuery = "INSERT INTO EmailVerification (Email, VerificationToken, ExpiryDate) VALUES (@Email, @Token, @Expiry)";
                SqlCommand tokenCmd = new SqlCommand(insertTokenQuery, conn);
                tokenCmd.Parameters.AddWithValue("@Email", txt_RegEmail.Text);
                tokenCmd.Parameters.AddWithValue("@Token", verificationToken);
                tokenCmd.Parameters.AddWithValue("@Expiry", expiryTime);
                tokenCmd.ExecuteNonQuery();

                // Send verification email
                string verificationLink = $"{Request.Url.GetLeftPart(UriPartial.Authority)}/VerifyEmail2.aspx?token={verificationToken}";
                SendVerificationEmail(txt_RegEmail.Text, verificationLink);

                lblRegisterError.Text = "Registration successful! Please check your inbox to verify your Email.";
                lblRegisterError.CssClass = "alert alert-success";
                lblRegisterError.Visible = true;
                ScriptManager.RegisterStartupScript(this, this.GetType(), "ShowLoginModal", "document.getElementById('id02').style.display='block';", true);
            }
            conn.Close();
            txt_FirstName.Text = "";
            txt_LastName.Text = "";
            txt_RegEmail.Text = "";


        }

        protected void btnSignIn_Click(object sender, EventArgs e)
        {
            Session["Email"] = txt_Email.Text;

            using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["TechhubDB"].ConnectionString))
            {
                conn.Open();
                string checkUserQuery = "SELECT EmailVerified, Password FROM Registration WHERE Email = @Email";
                SqlCommand cmd = new SqlCommand(checkUserQuery, conn);
                cmd.Parameters.AddWithValue("@Email", txt_Email.Text);
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    bool isVerified = Convert.ToBoolean(reader["EmailVerified"]);
                    string storedPassword = reader["Password"].ToString();
                    reader.Close();

                    if (!isVerified)
                    {
                        lblErrorMsg.Text = "Please verify your email before logging in.";
                        lblErrorMsg.CssClass = "alert alert-warning";
                        lblErrorMsg.Visible = true;
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "ShowLoginModal", "document.getElementById('id01').style.display='block';", true);
                        return;
                        
                    }

                    bool isValidPassword = Hash.VerifyHash(txt_Password.Text, "SHA512", storedPassword);
                    if (isValidPassword)
                    {
                        Session["CHANGE_MASTERPAGE"] = "~/AfterLogin.Master";
                        Response.Redirect(Request.Url.AbsoluteUri);
                    }
                    else
                    {
                        lblErrorMsg.Text = "Invalid email or password. Please try again.";
                        lblErrorMsg.CssClass = "alert alert-danger";
                        lblErrorMsg.Visible = true;
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "ShowLoginModal", "document.getElementById('id01').style.display='block';", true);
                    }
                }
                else
                {
                    lblErrorMsg.Text = "Invalid email or password. Please try again.";
                    lblErrorMsg.CssClass = "alert alert-danger";
                    lblErrorMsg.Visible = true;
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "ShowLoginModal", "document.getElementById('id02').style.display='block';", true);
                }
            }

            txt_Email.Text = "";
        }

        protected void btnAdminSignIn_Click(object sender, EventArgs e)
        {
            SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["TechhubDB"].ConnectionString);
            string email = txt_AdminEmail.Text;
            conn.Open();

            string checkuser = "SELECT COUNT(*) FROM [ADMIN] WHERE Email = @email";
            SqlCommand comm = new SqlCommand(checkuser, conn);
            comm.Parameters.AddWithValue("@email", txt_AdminEmail.Text);

            int temp = Convert.ToInt32(comm.ExecuteScalar().ToString());

            conn.Close();

            if (temp == 1)
            {
                conn.Open();

                string checkPasswordQuery = "SELECT AdminID, Password FROM [Admin] WHERE Email = @email2";
                SqlCommand pwcomm = new SqlCommand(checkPasswordQuery, conn);
                pwcomm.Parameters.AddWithValue("@email2", txt_AdminEmail.Text);

                SqlDataReader reader = pwcomm.ExecuteReader();
                reader.Read();
                string password = reader["Password"].ToString();
                string UserId = reader["AdminID"].ToString();
                reader.Close();

                if (password == txt_AdminPassword.Text)
                {
                    Session["AdminEmail"] = email;
                    Response.Redirect("Admin-index.aspx");
                }
                else
                {
                    reader.Close();
                    Response.Write("<script language=javascript>alert('Password or UserName is not correct')</script>");
                }
            }
            else
            {
                Response.Write("<script language=javascript>alert('Password or UserName is not correct')</script>");
            }

            txt_AdminEmail.Text = "";
        }

        protected void btnCart_Click(object sender, EventArgs e)
        {
            if (Session["Email"] == null) // User is not logged in
            {

                ScriptManager.RegisterStartupScript(this, this.GetType(), "ShowLoginModal", "document.getElementById('id01').style.display='block';", true);
            }
            else
            {
                Response.Redirect("Cart.aspx");
            }
        }

      

        protected void btnSubmitEmail_Click(object sender, EventArgs e)
        {
            string email = txt_ResetEmail.Text.Trim();

            using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["TechhubDB"].ConnectionString))
            {
                conn.Open();

                // Verify email exists
                SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM Registration WHERE Email = @Email", conn);
                cmd.Parameters.AddWithValue("@Email", email);
                int exists = (int)cmd.ExecuteScalar();

                if (exists > 0)
                {
                    // Generate token and expiry
                    string token = Guid.NewGuid().ToString();
                    DateTime expiry = DateTime.Now.AddHours(1);

                    // Delete any existing tokens for this email
                    SqlCommand deleteCmd = new SqlCommand("DELETE FROM PasswordResetTokens WHERE Email = @Email", conn);
                    deleteCmd.Parameters.AddWithValue("@Email", email);
                    deleteCmd.ExecuteNonQuery();

                    // Insert new token
                    SqlCommand insertCmd = new SqlCommand(
                        "INSERT INTO PasswordResetTokens (Email, Token, ExpiryDate) VALUES (@Email, @Token, @ExpiryDate)", conn);
                    insertCmd.Parameters.AddWithValue("@Email", email);
                    insertCmd.Parameters.AddWithValue("@Token", token);
                    insertCmd.Parameters.AddWithValue("@ExpiryDate", expiry);
                    insertCmd.ExecuteNonQuery();

                    // Send email with reset link
                    string resetLink = $"{Request.Url.GetLeftPart(UriPartial.Authority)}/ResetPassword.aspx?token={token}";
                    SendPasswordResetEmail(email, resetLink);

                    lblEmailError.Text = "Password Reset Email is sent Successfully!";
                    lblEmailError.CssClass = "alert alert-success"; // Green for success
                    lblEmailError.Visible = true;
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "ShowLoginModal", "document.getElementById('id04').style.display='block';", true);

                }
                else
                {
                    lblEmailError.Text = "Invalid email. Email is not found!";
                    lblEmailError.CssClass = "alert alert-danger"; // Red alert for error
                    lblEmailError.Visible = true;
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "ShowLoginModal", "document.getElementById('id04').style.display='block';", true);
                }
                txt_ResetEmail.Text = ""; //clears textbox after login

            }
        }
        private void SendPasswordResetEmail(string toEmail, string resetLink)
        {
            MailMessage msg = new MailMessage();
            msg.From = new MailAddress("dababy888888@gmail.com");
            msg.To.Add(toEmail);
            msg.Subject = "Password Reset Request";
            msg.Body = $"Click <a href='{resetLink}'>here</a> to reset your password.";
            msg.IsBodyHtml = true;

            // SMTP Client setup
            SmtpClient smtp = new SmtpClient("smtp.gmail.com", 587);
            smtp.EnableSsl = true;  // Enable SSL for Gmail
            smtp.Credentials = new NetworkCredential("dababy888888@gmail.com", "jpjs kiiz ygnv klwr"); // Replace with your credentials (use App Password if 2FA enabled)
            smtp.Send(msg);
        }

        private void SendVerificationEmail(string toEmail, string verificationLink)
        {
            MailMessage msg = new MailMessage();
            msg.From = new MailAddress("dababy888888@gmail.com");
            msg.To.Add(toEmail);
            msg.Subject = "Verify Your Email";
            msg.Body = $"Click <a href='{verificationLink}'>here</a> to verify your email.";
            msg.IsBodyHtml = true;

            SmtpClient smtp = new SmtpClient("smtp.gmail.com", 587);
            smtp.EnableSsl = true;
            smtp.Credentials = new NetworkCredential("dababy888888@gmail.com", "jpjs kiiz ygnv klwr");
            smtp.Send(msg);
        }

    }
    
}