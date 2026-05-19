using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class erstellen_sie_ein_konto : System.Web.UI.Page
{
    SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
    public string strProductName = "", strPrices = "";
    public string strCheckOut = "";
    protected void Page_Load(object sender, EventArgs e)
    {

        btnSubmit.Attributes.Add("onclick", " this.disabled = 'true';this.value='Please Wait...'; " + ClientScript.GetPostBackEventReference(btnSubmit, null) + ";");
        if (!IsPostBack)
        {
             
        }

    }


    //public void BindYears()
    //{
    //    try
    //    {
    //        ddlYear.Items.Clear();
    //        int year = TimeStamps.UTCTime().Year;
    //        for (int y = 0; y < 100; y++)
    //        {
    //            ddlYear.Items.Add(new ListItem((year - y).ToString(), (year - y).ToString()));
    //        }
    //        ddlYear.Items.Insert(0, new ListItem("Year", ""));
    //    }
    //    catch (Exception ex)
    //    {
    //        ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "BindYears", ex.Message);
    //    }
    //}

    public bool CheckEmail()
    {
        lblStatus.Visible = true;
        bool result = false;
        try
        {
            UserDetails ud = UserDetails.CheckUserByEmail(conGV, txtEmail.Text);
            if (ud.UserGuid != null)
            {
                if (ud.Status == "Unverified")
                {
                    lblStatus.Text = "Please confirm your email address to complete sign up process.";
                    lblStatus.Attributes.Add("class", "alert alert-danger");
                    Emails.SendEmailVerifyLink(txtEmail.Text, ud.FirstName, ConfigurationManager.AppSettings["domain"] + "/verify-email.aspx?u=" + ud.UserGuid);
                    result = true;
                }
                else
                {
                    lblStatus.Text = "Email Already registered. Try with a different email id";
                    lblStatus.Attributes.Add("class", "alert alert-danger");
                    result = true;
                }

            }

        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "BindYears", ex.Message);
        }
        return result;
    }

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        lblStatus.Visible = true;
        try
        {
            if (Page.IsValid)
            {
                if (CheckEmail() == false)
                {
                    string uGuid = Guid.NewGuid().ToString();

                    DateTime dts = TimeStamps.UTCTime();

                    UserDetails ud = new UserDetails();
                    ud.UserGuid = uGuid;
                    ud.Title = rblTitle.SelectedItem.Text;
                    ud.FirstName = txtFName.Text;
                    ud.LastName = txtLName.Text;
                    ud.ContactNo = txtMobile.Text;
                    ud.EmailId = txtEmail.Text;
                    ud.Password = CommonModel.Encrypt(txtPassword.Text);
                    ud.DOB = "";
                    ud.Subscribed = "Yes";
                    ud.AddedIP = CommonModel.IPAddress();
                    ud.AddedDateTime = dts;
                    ud.ForgotId = "";
                    ud.GoogleId = "";
                    ud.LastLoggedIn = dts;
                    ud.LastLoggedIp = CommonModel.IPAddress();
                    ud.Status = "Unverified";
                    ud.FbId = "";
                    int exUD = UserDetails.CreateUser(conGV, ud);
                    if (exUD > 0)
                    {
                        UserAddress ua = new UserAddress();
                        ua.Landline = "";
                        ua.LastName = txtLName.Text;
                        ua.Mobile = txtMobile.Text;
                        ua.ShortName = "My Address";
                        ua.Status = "Active";
                        ua.UserGuid = uGuid;
                        ua.Zip = "";
                        ua.AddedDateTime = dts;
                        ua.AddedIP = CommonModel.IPAddress();
                        ua.AddlInfo = "";
                        ua.AddressLine1 = "";
                        ua.AddressLine2 = "";
                        ua.City = txtCity.Text;
                        ua.Company = "";
                        ua.Country = "";
                        ua.FirstName = txtFName.Text;
                        int exAD = UserDetails.AddUserAddress(conGV, ua);
                        if (exAD > 0)
                        {
                            Emails.SendEmailVerifyLink(txtEmail.Text, txtFName.Text, ConfigurationManager.AppSettings["domain"] + "/verify-email.aspx?u=" + uGuid);
                            txtMobile.Text = txtCity.Text = txtEmail.Text = txtFName.Text = txtLName.Text = txtMobile.Text = "";
                             
                            lblStatus.Text = "Successfully registered. Please confirm your email address to complete sign up process.";
                            lblStatus.Attributes.Add("class", "alert alert-success");

                        }
                        else
                        {
                            lblStatus.Text = "There is some problem now. Please try after some time";
                            lblStatus.Attributes.Add("class", "alert alert-danger");
                        }
                    }
                }
            }

        }
        catch (Exception ex)
        {
            lblStatus.Text = "There is some problem now. Please try after some time";
            lblStatus.Attributes.Add("class", "alert alert-danger");
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "btnSubmit_Click", ex.Message);
        }
    }
}