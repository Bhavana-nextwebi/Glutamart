using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class pay_success : System.Web.UI.Page
{
    public string strStatus = "";
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Request.QueryString["o"] != null)
        {
            strStatus = "<img style='height:100px;' src='img/pay-success.gif' /><h3 class='main-heading text-success'>Thank You !<br>Your order was successfully completed. <br>Your order number is - " + Request.QueryString["o"] + "</h3>";
        }
        else
        {
            Response.Redirect("/");
        }
    }
}