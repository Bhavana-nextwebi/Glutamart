using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_change_password : System.Web.UI.Page
{
    SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
    protected void Page_Load(object sender, EventArgs e)
    {
        btnSave.Attributes.Add("onclick", " this.disabled = 'true';this.value='Please wait..'; " + ClientScript.GetPostBackEventReference(btnSave, null) + ";");
    }

    protected void btnSave_Click(object sender, EventArgs e)
    {
        lblStatus.Visible = true;
        try
        {
            if (Page.IsValid)
            {
                AdminLoginInputs inputs = new AdminLoginInputs();
                inputs.UserId = CommonModel.Decrypt(Request.Cookies["mp_aid"].Value);
                inputs.Password = txtCurrent.Text.Trim();
                AdminLogin logins = AdminLogin.Login(conGV, inputs);
                if (logins.UserId != null)
                {
                    string status = AdminLogin.ChangePassword(conGV, logins.UserId, txtNew.Text.Trim());
                    if (status == "Success")
                    {
                        ClearAllUserSession();
                        lblStatus.Text = "Password changed successfully.";
                        lblStatus.Attributes.Add("class", "alert alert-success");
                    }
                    else
                    {
                        lblStatus.Text = "There is some problem now. Please try after some time";
                        lblStatus.Attributes.Add("class", "alert alert-danger");
                    }
                }
                else
                {
                    lblStatus.Text = "Current Password incorrect";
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

    public void ClearAllUserSession()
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
        }
        catch (Exception ex)
        {

        }
    }

}