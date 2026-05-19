using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_lock_screen : System.Web.UI.Page
{
    SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
    public string strUserName = "";
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Request.Cookies["mp_lid"] == null)
        {
            Response.Redirect("Default.aspx");
        }
        else
        {
            strUserName = CommonModel.Decrypt(Request.Cookies["mp_lid"].Value);
        }
    }

    public void LockId()
    {
        if (Request.Cookies["mp_lid"] != null)
        {
            Response.Cookies["mp_lid"].Expires = TimeStamps.UTCTime().AddDays(-5);
        }
    }

    protected void btnUnlock_Click(object sender, EventArgs e)
    {
        lblStatus.Visible = true;
        try
        {
            if (Page.IsValid)
            {
                string uid = CommonModel.Decrypt(Request.Cookies["mp_lid"].Value);
                AdminLoginInputs inputs = new AdminLoginInputs();
                inputs.UserId = uid;
                inputs.Password = txtPassword.Text.Trim();
                AdminLogin logins = AdminLogin.Login(conGV, inputs);
                if (logins.UserId != null)
                {
                    LockId();
                    HttpCookie cookie = new HttpCookie("mp_aid");
                    cookie.Value = CommonModel.Encrypt(logins.UserId);
                    cookie.Expires = TimeStamps.UTCTime().AddDays(15);
                    AdminLogin.UpdateLastLoginTime(conGV, uid);
                    Response.Cookies.Add(cookie);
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