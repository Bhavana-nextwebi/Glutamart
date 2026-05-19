using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_Default : System.Web.UI.Page
{
    SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Request.Cookies["mp_aid"] != null)
        {
            Response.Redirect("dashboard.aspx");
        }
        else
        {
            if (Request.Cookies["mp_lid"] != null)
            {
                Response.Redirect("lock-screen.aspx");
            }
        }
    }

    public void LockId()
    {
        if (Request.Cookies["mp_lid"] != null)
        {
            Response.Cookies["mp_lid"].Expires = TimeStamps.UTCTime().AddDays(-5);
        }
    }

    protected void btnLogin_Click(object sender, EventArgs e)
    {
        lblStatus.Visible = true;
        try
        {
            if (Page.IsValid)
            {
                AdminLoginInputs inputs = new AdminLoginInputs();
                inputs.UserId = txtUserName.Text.Trim();
                inputs.Password = txtPassword.Text.Trim();
                AdminLogin logins = AdminLogin.Login(conGV, inputs);
                if (logins.UserId != null)
                {
                    LockId();
                    HttpCookie cookie = new HttpCookie("mp_aid");
                    cookie.Value = CommonModel.Encrypt(logins.UserId);

                    //this cookie is to validate password key
                    HttpCookie cookie_pass_key = new HttpCookie("pkv");
                    cookie_pass_key.Value = logins.PassKey;
                    if (chkLogKeep.Checked == true)
                    {
                        cookie.Expires = TimeStamps.UTCTime().AddDays(15);
                        cookie_pass_key.Expires = TimeStamps.UTCTime().AddDays(15);
                    }
                    else
                    {
                        cookie.Expires = TimeStamps.UTCTime().AddDays(1);
                        cookie_pass_key.Expires = TimeStamps.UTCTime().AddDays(1);
                    }
                    AdminLogin.UpdateLastLoginTime(conGV, txtUserName.Text.Trim());
                    Response.Cookies.Add(cookie);
                    Response.Cookies.Add(cookie_pass_key);

                    lblStatus.Text = "Login success";
                    lblStatus.Attributes.Add("class", "alert alert-success");
                    Response.Redirect("dashboard.aspx");
                }
                else
                {
                    lblStatus.Text = "User-Id or Password incorrect";
                    lblStatus.Attributes.Add("class", "alert alert-danger");
                }
            }
        }
        catch (Exception ex)
        {
            lblStatus.Text = "There is some problem now. Please try after some time";
            lblStatus.Attributes.Add("class", "alert alert-danger");
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "btnLogin_Click", ex.Message);
        }
    }
}