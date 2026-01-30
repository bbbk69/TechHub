using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;

namespace Assignment.classes
{
    public class Product
    {
        string _connStr = ConfigurationManager.ConnectionStrings["TechhubDB"].ConnectionString;
        private string productID;
        private string name;
        private decimal price;
        private string description;
        private string images;
        private int quantity;

        // Properties
        public string ProductID
        {
            get { return productID; }
            set { productID = value; }

        }

        public string Name
        {
            get { return name; }
            set { name = value; }
        }

        public decimal Price
        {
            get { return price; }
            set { price = value; }
        }

        public string Description
        {
            get { return description; }
            set { description = value; }
        }

        public string Images
        {
            get { return images; }
            set { images = value; }
        }

        public int Quantity
        {
            get { return quantity; }
            set { quantity = value; }
        }

        // Constructor
        public Product(string productID, string name, decimal price, string description, string images, int quantity)
        {
            this.productID = productID;
            this.name = name;
            this.price = price;
            this.description = description;
            this.images = images;
            this.quantity = quantity;
        }

        // Empty Constructor
        public Product() { }

        // Method to get product by ID
        public Product getProduct(string ProductID)
        {
            Product prodDetail = null;

            string Name, Description, Images;
            decimal Price;
            int Quantity;

            string queryStr = "SELECT * FROM Products WHERE ProductID = @ProductID";

            SqlConnection conn = new SqlConnection(_connStr);
            SqlCommand cmd = new SqlCommand(queryStr, conn);
            cmd.Parameters.AddWithValue("@ProductID", ProductID);

            conn.Open();
            SqlDataReader dr = cmd.ExecuteReader();

            if (dr.Read())
            {
                Name = dr["Name"].ToString();
                Description = dr["Description"].ToString();
                Images= dr["Images"].ToString();
                Price = decimal.Parse(dr["Price"].ToString());
                Quantity = int.Parse(dr["Quantity"].ToString());


                prodDetail = new Product(ProductID, Name, Price, Description, Images, Quantity);
            }
            else
            {
                prodDetail = null;
            }

            conn.Close();
            dr.Close();
            dr.Dispose();

            return prodDetail;
        }
        public int UserDelete(string ID)
        {
            string queryStr = "DELETE FROM Registration WHERE ID=@ID";
            SqlConnection conn = new SqlConnection(_connStr);
            SqlCommand cmd = new SqlCommand(queryStr, conn);
            cmd.Parameters.AddWithValue("@ID", ID);
            conn.Open();
            int nofRow = 0;
            nofRow = cmd.ExecuteNonQuery();
            conn.Close();
            return nofRow;
        }
    }
}
