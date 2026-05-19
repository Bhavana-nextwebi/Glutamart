using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class email_verify : System.Web.UI.Page
{
    SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
    public string strStatus = "";
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {

            
            List<UserDetails> ud = UserDetails.GetLoggedUser(conGV, Request.QueryString["u"]);
            if (ud.Count > 0)
            {
                if (ud[0].Status == "Unverified")
                {
                    int exec = UserDetails.UpdateAsVerifed(conGV, Request.QueryString["u"]);
                    if (exec > 0)
                    {
                        Emails.SendRegistered(ud[0].FirstName, ud[0].EmailId);
                        strStatus = "<h3 class='main-heading text-success'>Ihre E-Mail wurde erfolgreich überprüft.<br />Bitte klicken Sie <a href='/login.aspx'>hier</a>, um sich anzumelden.</h3>";
                    }
                    else
                    {
                        strStatus = "<h3 class='main-heading text-danger'>Es gibt ein Problem. Bitte versuchen Sie es nach einiger Zeit.</h3>";
                    }
                }
                else
                {
                    strStatus = "<h3 class='main-heading text-danger'>Ungültiger Link. Bitte versuchen Sie es mit einem anderen Link</h3>";
                }
            }
            else
            {
                strStatus = "<h3 class='main-heading text-danger'>Ungültiger Link. Bitte versuchen Sie es mit einem anderen Link</h3>";
            }
        }
        catch (Exception ex)
        {
            strStatus = "<h3 class='main-heading text-danger'>Ungültiger Link. Bitte versuchen Sie es mit einem anderen Link</h3>";
        }
    }
}