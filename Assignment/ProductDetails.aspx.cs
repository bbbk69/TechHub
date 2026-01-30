using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using Assignment.classes;


namespace Assignment
{
    public partial class ProductDetails : BasePage
    {
        //declare new product class
        Product prod = null;
        DataTable dt = new DataTable();

        //retrieve connection info from web.config
        string constr = ConfigurationManager.ConnectionStrings["TechhubDB"].ConnectionString;


        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Product aProd = new Product();

                // Retrieve the ProductID from the query string
                string ProductId = Request.QueryString["ProductID"];

                //request ProdID from QueryString (PostBackURL)
                string ProductID = Request.QueryString["ProductID"].ToString();
                prod = aProd.getProduct(ProductID);

                // Populate the UI elements with product details
                imgProduct.ImageUrl = prod.Images;
                lblprodName.Text = prod.Name;
                lblprodPrice.Text = $"${prod.Price:F2}";
                lblprodDescription.Text = prod.Description;

                DataTable dt = this.GetData("SELECT ISNULL(AVG(Rating), 0) AverageRating, COUNT(Rating) " +
               "RatingCount FROM [Ratings] WHERE Name = @name");

                //display rating
                Rating1.CurrentRating = Convert.ToInt32(dt.Rows[0]["AverageRating"]);
                lblresult.Text = string.Format("{0} Ratings ", dt.Rows[0]["RatingCount"]);
                lblavgrating.Text = string.Format("{1}", dt.Rows[0]["RatingCount"], dt.Rows[0]["AverageRating"]);
            }
        }

        protected void btnIncrease_Click(object sender, EventArgs e)
        {
            int quantity = int.Parse(txtQuantity.Text);
            quantity++;
            txtQuantity.Text = quantity.ToString();
        }

        protected void btnDecrease_Click(object sender, EventArgs e)
        {
            int quantity = int.Parse(txtQuantity.Text);
            if (quantity > 1)
            {
                quantity--;
                txtQuantity.Text = quantity.ToString();
            }
        }

        protected void btnAddToCart_Click(object sender, EventArgs e)
        {
            if (Request.QueryString["ProductID"] != null)
            {
                int productID = Convert.ToInt32(Request.QueryString["ProductID"]);
                int quantity = Convert.ToInt32(txtQuantity.Text);

                // Use email from session
                string userEmail = Session["Email"]?.ToString();

                if (string.IsNullOrEmpty(userEmail))
                {
                    // Redirect to login if email is not in session
                    Response.Redirect("index.aspx");
                    return;
                }

                AddToCart(userEmail, productID, quantity);
                Response.Redirect("Cart.aspx");
            }

            if (Request.QueryString["ProductID"] != null)
            {
                if (int.TryParse(txtQuantity.Text, out int quantity) && quantity > 0)
                {
                    int productID = Convert.ToInt32(Request.QueryString["ProductID"]);

                    if (Session["Email"] != null) // User is signed in
                    {
                        string userEmail = Session["Email"].ToString();
                        AddToCart(userEmail, productID, quantity); // Add to database
                    }
                    else // User is not signed in
                    {
                        AddToSessionCart(productID, quantity); // Add to session-based cart
                    }

                    Response.Redirect("Cart.aspx"); // Redirect to cart page
                }
               
            }
            else
            {
                Response.Redirect("Products.aspx"); // Redirect if ProductID is missing
            }
        }

        private void AddToCart(string userID, int productID, int quantity)
        {
            string connectionString = ConfigurationManager.ConnectionStrings["TechhubDB"].ConnectionString;
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"IF EXISTS(SELECT 1 FROM Cart WHERE UserID = @UserID AND ProductID = @ProductID)
                        UPDATE Cart SET Quantity = Quantity + @Quantity
                        WHERE UserID = @UserID AND ProductID = @ProductID
                        ELSE
                        INSERT INTO Cart (UserID, ProductID, Quantity) 
                        VALUES (@UserID, @ProductID, @Quantity)";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@UserID", userID); // Use email as UserID
                cmd.Parameters.AddWithValue("@ProductID", productID);
                cmd.Parameters.AddWithValue("@Quantity", quantity);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        private void AddToSessionCart(int productID, int quantity)
        {
            // Retrieve or create the session cart
            var sessionCart = Session["Cart"] as Dictionary<int, int> ?? new Dictionary<int, int>();

            // Add or update the product quantity in the session cart
            if (sessionCart.ContainsKey(productID))
            {
                sessionCart[productID] += quantity; // Increase quantity if product already exists
            }
            else
            {
                sessionCart[productID] = quantity; // Add new product to cart
            }

            // Save the updated cart back to the session
            Session["Cart"] = sessionCart;
        }

        private DataTable GetData(string query)
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand(query);
            cmd.Parameters.AddWithValue("@name", lblprodName.Text);
            SqlDataAdapter sda = new SqlDataAdapter();
            cmd.CommandType = CommandType.Text;
            cmd.Connection = con;
            sda.SelectCommand = cmd;
            sda.Fill(dt);
            return dt;
        }

        public void btnSubmit_Click(object sender, EventArgs e)
        {

            if (Session["Email"] == null) // User is not logged in
            {

                ScriptManager.RegisterStartupScript(this, this.GetType(), "ShowLoginModal", "document.getElementById('id01').style.display='block';", true);
            }
            else
            {
                SqlConnection con = new SqlConnection(constr);

                //insert rating into database
                SqlCommand cmd = new SqlCommand("INSERT INTO [Ratings] VALUES (@ratingvalue,@review,@name)");
                SqlDataAdapter sda = new SqlDataAdapter();
                cmd.CommandType = CommandType.Text;
                cmd.Parameters.AddWithValue("@ratingvalue", Rating1.CurrentRating.ToString());
                cmd.Parameters.AddWithValue("@review", txtreview.Text);
                cmd.Parameters.AddWithValue("@name", lblprodName.Text);
                cmd.Connection = con;
                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();
                Response.Redirect(Request.Url.AbsoluteUri);
            }
            
        }
    }
}
    
