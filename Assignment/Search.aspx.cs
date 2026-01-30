using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Assignment
{
    public partial class Search : BasePage
    {


        protected void Page_Load(object sender, EventArgs e)
        {
            txtSearch.Text = Session["Search"].ToString();

            if (!IsPostBack)
            {
                //retrieve connection info from web.config
                string strConnectionString = ConfigurationManager.ConnectionStrings["TechhubDB"].ConnectionString;
                SqlConnection myConnect = new SqlConnection(strConnectionString);

                //open the connection
                myConnect.Open();

                //create search command to retrieve data from table
                string checksearch = "SELECT COUNT(*) FROM [Products] WHERE Name LIKE @search";
                SqlCommand com = new SqlCommand(checksearch, myConnect);

                //declare @search
                com.Parameters.AddWithValue("@search", txtSearch.Text);
                com.Parameters["@search"].Value = "%" + txtSearch.Text + "%";

                //use temp to create a fucntion
                int temp = Convert.ToInt32(com.ExecuteScalar().ToString());

                //close the connection
                myConnect.Close();

                if (temp > 0)
                {
                    string strCommandText = "SELECT *";
                    strCommandText += " FROM Products WHERE Name LIKE @name";
                    SqlCommand cmd = new SqlCommand(strCommandText, myConnect);

                    // Declare cmd parameter for Name
                    cmd.Parameters.Add("@name", SqlDbType.NVarChar, 50);
                    cmd.Parameters["@name"].Value = "%" + txtSearch.Text + "%";

                    //open the connection
                    myConnect.Open();

                    cmd.ExecuteNonQuery();
                    SqlDataAdapter da = new SqlDataAdapter();
                    da.SelectCommand = cmd;
                    DataSet ds = new DataSet();
                    da.Fill(ds, "Name");
                    rptSearch.DataSource = ds;
                    rptSearch.DataBind();

                    //close the connection
                    myConnect.Close();


                }
            }
        }
    }
}