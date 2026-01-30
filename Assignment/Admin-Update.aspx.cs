using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Assignment.classes;
using System.Diagnostics;
using System.IO;

namespace Assignment
{
    public partial class Admin_Update : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindGrid();
            }
        }

        private void BindGrid()
        {
            string connectionString = ConfigurationManager.ConnectionStrings["TechhubDB"].ConnectionString;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand("ManageProducts", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Operation", "SELECT");

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    gvProducts.DataSource = dt;
                    gvProducts.DataBind();
                }
            }
        }

        

        
        protected void gvProducts_RowEditing(object sender, GridViewEditEventArgs e)
        {
            gvProducts.EditIndex = e.NewEditIndex;
            BindGrid();
        }

        protected void gvProducts_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            string connectionString = ConfigurationManager.ConnectionStrings["TechhubDB"].ConnectionString;

            try
            {
                // Get the product ID
                string productID = gvProducts.DataKeys[e.RowIndex].Value.ToString();

                // Get updated values
                string productName = ((TextBox)gvProducts.Rows[e.RowIndex].FindControl("txtProductName")).Text;
                string category = ((TextBox)gvProducts.Rows[e.RowIndex].FindControl("txtCategory")).Text;
                decimal price = decimal.Parse(((TextBox)gvProducts.Rows[e.RowIndex].FindControl("txtPrice")).Text);
                int quantity = int.Parse(((TextBox)gvProducts.Rows[e.RowIndex].FindControl("txtQuantity")).Text);
                string description = ((TextBox)gvProducts.Rows[e.RowIndex].FindControl("txtDescription")).Text;

                // Handle image upload
                FileUpload fileUpload = (FileUpload)gvProducts.Rows[e.RowIndex].FindControl("FileUploadEdit");
                string imagePath = "";

                if (fileUpload.HasFile)
                {
                    string fileName = Path.GetFileName(fileUpload.PostedFile.FileName);
                    imagePath = "~/images/" + fileName;
                    string serverPath = Server.MapPath(imagePath);

                    // Ensure directory exists and save the file
                    Directory.CreateDirectory(Path.GetDirectoryName(serverPath));
                    fileUpload.SaveAs(serverPath);
                }
                else
                {
                    // Use existing image path
                    Label lblCurrentImage = (Label)gvProducts.Rows[e.RowIndex].FindControl("lblCurrentImage");
                    imagePath = lblCurrentImage.Text;
                }

                // Update the database
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("ManageProducts", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@Operation", "UPDATE");
                        cmd.Parameters.AddWithValue("@ProductID", productID);
                        cmd.Parameters.AddWithValue("@ProductName", productName);
                        cmd.Parameters.AddWithValue("@Category", category);
                        cmd.Parameters.AddWithValue("@UnitPrice", price);
                        cmd.Parameters.AddWithValue("@Quantity", quantity);
                        cmd.Parameters.AddWithValue("@ImagePath", imagePath);
                        cmd.Parameters.AddWithValue("@Description", description);

                        conn.Open();
                        int rowsAffected = cmd.ExecuteNonQuery();
                        conn.Close();

                        if (rowsAffected > 0)
                        {
                            ShowAlert("Product updated successfully!");
                        }
                        else
                        {
                            ShowAlert("No rows affected.");
                        }
                    }
                }

                // Refresh the GridView
                gvProducts.EditIndex = -1;
                BindGrid();
            }
            catch (SqlException ex)
            {
                ShowAlert($"Database error: {ex.Message}");
            }
            catch (Exception ex)
            {
                ShowAlert($"Error: {ex.Message}");
            }
        }
    

        protected void gvProducts_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            gvProducts.EditIndex = -1;
            BindGrid();
        }

        protected void gvProducts_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            string productID = gvProducts.DataKeys[e.RowIndex].Value.ToString();

            string connectionString = ConfigurationManager.ConnectionStrings["TechhubDB"].ConnectionString;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand("ManageProducts", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Operation", "DELETE");
                    cmd.Parameters.AddWithValue("@ProductID", productID);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                    conn.Close();
                }
            }

            BindGrid();
        }

        protected void gvProducts_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void ShowAlert(string message)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "showalert", $"alert('{message}');", true);
        }

       

    }


}