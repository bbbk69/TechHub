using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

using System.Data.SqlClient;
using System.Configuration;
using Salt_Password_Sample;



namespace Assignment
{
    public partial class AdminMaster : System.Web.UI.MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            
        }

       

        protected void lnkSignOut_Click(object sender, EventArgs e)
        {
            // Clear all session data
            Session.Clear();

            // End the session
            Session.Abandon();

            // Disable caching
            Response.Cache.SetCacheability(HttpCacheability.NoCache);
            Response.Cache.SetExpires(DateTime.UtcNow.AddMinutes(-1));
            Response.Cache.SetNoStore();


            // Redirect to the login page
            Response.Redirect("index.aspx");
        }

    }
    
}