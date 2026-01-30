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
    public partial class AfterLogin : System.Web.UI.MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            lblAftLogin.Text = Session["Email"].ToString();
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            Session["Search"] = txtSearch.Text;
            Response.Redirect("Search.aspx");
        }

        protected void lnkSignOut_Click(object sender, EventArgs e)
        {
            Session["CHANGE_MASTERPAGE2"] = "~/MasterPage.Master";
            Session["CHANGE_MASTERPAGE"] = null;
            Session.Abandon();
            Response.Redirect("index.aspx");
        }

        protected void lnkViewProfile_Click(object sender, EventArgs e)
        {
            Response.Redirect("UserProfile.aspx");
        }

        protected void btnCart_Click(object sender, EventArgs e)
        {
            Response.Redirect("Cart.aspx");
        }
    }
    
}