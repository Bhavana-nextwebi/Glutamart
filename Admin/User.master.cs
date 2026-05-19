using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_User : System.Web.UI.MasterPage
{
    SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ToString());
    public string strUserName = "", strUserName2 = "";
    protected void Page_Load(object sender, EventArgs e)
    {
        CheckPassKeyChanged();
        //check if admin login is valid
        if (Request.Cookies["mp_aid"] == null)
        {
            //check if admin activated locking
            if (Request.Cookies["mp_lid"] != null)
            {
                Response.Redirect("lock-screen.aspx");
            }
            else
            {
                Response.Redirect("Default.aspx");
            }
        }
        else
        {
            strUserName = CommonModel.Decrypt(Request.Cookies["mp_aid"].Value).ToUpper();

        }
    }

    public void CheckPassKeyChanged()
    {
        try
        {
            if (Request.Cookies["pkv"] != null)
            {
                string stored_pass_key = Request.Cookies["pkv"].Value;
                string current_pass_key = AdminLogin.CheckPassKey(conGV, CommonModel.Decrypt(Request.Cookies["mp_aid"].Value));
                if (current_pass_key != stored_pass_key)
                {
                    Session.Abandon();
                    Session.Clear();
                    if (Request.Cookies["mp_aid"] != null)
                    {
                        Response.Cookies["mp_aid"].Expires = TimeStamps.UTCTime().AddDays(-10);
                    }
                    if (Request.Cookies["mp_lid"] != null)
                    {
                        Response.Cookies["mp_lid"].Expires = TimeStamps.UTCTime().AddDays(-10);
                    }
                    if (Request.Cookies["pkv"] != null)
                    {
                        Response.Cookies["pkv"].Expires = TimeStamps.UTCTime().AddDays(-10);
                    }
                    Response.Redirect("Default.aspx");
                }
            }
            else
            {
                Session.Abandon();
                Session.Clear();
                if (Request.Cookies["mp_aid"] != null)
                {
                    Response.Cookies["mp_aid"].Expires = TimeStamps.UTCTime().AddDays(-10);
                }
                if (Request.Cookies["mp_lid"] != null)
                {
                    Response.Cookies["mp_lid"].Expires = TimeStamps.UTCTime().AddDays(-10);
                }
                if (Request.Cookies["pkv"] != null)
                {
                    Response.Cookies["pkv"].Expires = TimeStamps.UTCTime().AddDays(-10);
                }
                Response.Redirect("Default.aspx"); 
            }
        }
        catch (Exception ex)
        {

        }
    }

    protected void btnLogout_Click(object sender, EventArgs e)
    {
        try
        {
            Session.Abandon();
            Session.Clear();
            if (Request.Cookies["mp_aid"] != null)
            {
                Response.Cookies["mp_aid"].Expires = TimeStamps.UTCTime().AddDays(-10);
            }
            if (Request.Cookies["mp_lid"] != null)
            {
                Response.Cookies["mp_lid"].Expires = TimeStamps.UTCTime().AddDays(-10);
            }
            if (Request.Cookies["pkv"] != null)
            {
                Response.Cookies["pkv"].Expires = TimeStamps.UTCTime().AddDays(-10);
            }
            Response.Redirect("Default.aspx");
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "btnLogin_Click", ex.Message);
        }
    }

    protected void btnLock_Click(object sender, EventArgs e)
    {
        try
        {
            if (Request.Cookies["mp_aid"] != null)
            {
                string uid = Request.Cookies["mp_aid"].Value;
                Response.Cookies["mp_aid"].Expires = TimeStamps.UTCTime().AddDays(-10);
                HttpCookie cookie = new HttpCookie("mp_lid");
                cookie.Value = uid;
                cookie.Expires = TimeStamps.UTCTime().AddDays(15);
                Response.Cookies.Add(cookie);
                Response.Redirect("lock-screen.aspx");
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "btnLogin_Click", ex.Message);
        }
    }
}
