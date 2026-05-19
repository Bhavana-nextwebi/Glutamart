using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class ihre_adresses : System.Web.UI.Page
{
    SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
    public string strAddress = "", strPrices = "";
    public string strCheckOut = "";
    protected void Page_Load(object sender, EventArgs e)
    {

        if (Request.Cookies["mp_i"] == null)
        {
            Response.Redirect("/login.aspx");
        }
        GetAllAddress();
    }


    public void GetAllAddress()
    {
        try
        {
            strAddress = "";
            List<UserAddress> address = UserDetails.GetLoggedUserAddress(conGV, Request.Cookies["mp_i"].Value);
            int i = 0;
            foreach (UserAddress ua in address)
            {
                strAddress += @"<tr><td>" + ua.ShortName + @"</td><td class='text-center'> 
                                                    <a href='your-address.aspx?id=" + ua.Id + @"' class='bs-tooltip' data-id='" + ua.Id + @"' data-toggle='tooltip' data-placement='top' title='' data-original-title='Edit'>
                                                        <svg xmlns='http://www.w3.org/2000/svg' width='20' height='24' viewBox='0 0 24 24' fill='none' stroke='currentColor' stroke-width='2' stroke-linecap='round' stroke-linejoin='round' class='feather feather-edit'><path d='M11 4H4a2 2 0 0 0-2 2v14a2 2 0 0 0 2 2h14a2 2 0 0 0 2-2v-7'></path><path d='M18.5 2.5a2.121 2.121 0 0 1 3 3L12 15l-4 1 1-4 9.5-9.5z'></path></svg></a>
                                                </td> </tr>";
                i++;
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetAllZipCode", ex.Message);
        }
    }


}