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
    public partial class Admin_Insert : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnInsertItems_Click(object sender, EventArgs e)
        {
            string connectionString = ConfigurationManager.ConnectionStrings["TechhubDB"].ConnectionString;

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("ManageProducts", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@Operation", "INSERT");

                        // Add parameters with validation
                        cmd.Parameters.AddWithValue("@ProductID", ProductID.Text.Trim());
                        cmd.Parameters.AddWithValue("@ProductName", txtProdName.Text.Trim());
                        cmd.Parameters.AddWithValue("@Category", txtProdCategory.Text.Trim());
                        cmd.Parameters.AddWithValue("@UnitPrice", decimal.Parse(txtProdPrice.Text));
                        cmd.Parameters.AddWithValue("@Quantity", int.Parse(txtProdQuantity.Text));

                        // Handle file upload
                        string imagePath = null;
                        if (FileUpload1.HasFile)
                        {
                            string fileName = System.IO.Path.GetFileName(FileUpload1.FileName);
                            string filePath = Server.MapPath("~/images/") + fileName;
                            FileUpload1.SaveAs(filePath);
                            imagePath = "~/images/" + fileName;
                        }
                        cmd.Parameters.AddWithValue("@ImagePath", imagePath ?? (object)DBNull.Value);

                        cmd.Parameters.AddWithValue("@Description", txtProdDesc.Text.Trim());

                        conn.Open();
                        int rowsAffected = cmd.ExecuteNonQuery();

                        // Check if insertion succeeded
                        if (rowsAffected > 0)
                        {
                            ShowAlert("Product inserted successfully!");
                            ClearForm();
                        }
                        else
                        {
                            ShowAlert("Error Inserting Product!");
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                // Handle duplicate ProductID error (SQL Server error 2627)
                if (ex.Number == 2627)
                {
                    ShowAlert("Error: Product ID already exists. Use a unique ID.");
                }
                else
                {
                    ShowAlert($"Database error: {ex.Message}");
                }
            }
            catch (Exception ex)
            {
                ShowAlert($"Error: {ex.Message}");
            }
            
        }

        // Helper method to display alerts
        private void ShowAlert(string message)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "showalert", $"alert('{message}');", true);
        }

        private void ClearForm()
        {
            ProductID.Text = "";
            txtProdName.Text = "";
            txtProdCategory.Text = "";
            txtProdPrice.Text = "";
            txtProdQuantity.Text = "";
            txtProdDesc.Text = "";
        }



    }
}