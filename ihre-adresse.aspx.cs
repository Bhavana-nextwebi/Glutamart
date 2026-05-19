using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class ihre_adresse : System.Web.UI.Page
{
    SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
    public string strProductName = "", strPrices = "";
    public string strCheckOut = "";
    protected void Page_Load(object sender, EventArgs e)
    {
        btnSubmit.Attributes.Add("onclick", " this.disabled = 'true';this.value='Please Wait...'; " + ClientScript.GetPostBackEventReference(btnSubmit, null) + ";");
        if (Request.Cookies["mp_i"] == null)
        {
            Response.Redirect("/login.aspx");
        }
        if(!IsPostBack)
        {
            GetUserAddress();
        }
    }

    public void GetUserAddress()
    {
        try
        {
            List<UserAddress> address = UserDetails.GetSelectedUserAddress(conGV, Request.QueryString["id"]);
            if (address.Count > 0)
            { 
                txtLandline.Text = address[0].Landline;
                txtALName.Text = address[0].LastName;
                txtMobile.Text = address[0].Mobile;
                txtShortName.Text = address[0].ShortName; 
                txtZip.Text = address[0].Zip; 
                txtAddlInfo.Text = address[0].AddlInfo;
                txtAddress1.Text = address[0].AddressLine1;
                txtAddress2.Text = address[0].AddressLine2;
                txtCity.Text = address[0].City;
                txtCompany.Text = address[0].Company;
                ddlCountry.SelectedIndex = address[0].Country == "" ? 0: ddlCountry.Items.IndexOf(ddlCountry.Items.FindByText(address[0].Country));
                txtAFName.Text = address[0].FirstName;
                btnSubmit.Text = "Update";
            }
        }
        catch (Exception ex)
        {
            lblStatus.Text = "Es gibt ein Problem. Bitte versuchen Sie es nach einiger Zeit.";
            lblStatus.Attributes.Add("class", "alert alert-danger");
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetUserAddress", ex.Message);
        }
    }

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        lblStatus.Visible = true;
        try
        {
            if (Page.IsValid)
            { 
                DateTime dts = TimeStamps.UTCTime();
                UserAddress ua = new UserAddress();
                ua.Landline = txtLandline.Text;
                ua.LastName = txtALName.Text;
                ua.Mobile = txtMobile.Text;
                ua.ShortName = txtShortName.Text;
                ua.Status = "Active";
                ua.UserGuid = Request.Cookies["mp_i"].Value;
                ua.Zip = txtZip.Text;
                ua.AddedDateTime = dts;
                ua.AddedIP = CommonModel.IPAddress();
                ua.AddlInfo = txtAddlInfo.Text;
                ua.AddressLine1 = txtAddress1.Text;
                ua.AddressLine2 = txtAddress2.Text;
                ua.City = txtCity.Text;
                ua.Company = txtCompany.Text;
                ua.Country = ddlCountry.SelectedItem.Value;
                ua.FirstName = txtAFName.Text;
                int exAD = UserDetails.UpdateUserAddress(conGV, ua);
                if (exAD > 0)
                {
                      lblStatus.Text = "Erfolgreich geupdated";
                    lblStatus.Attributes.Add("class", "alert alert-success");

                }
                else
                {
                    lblStatus.Text = "Es gibt ein Problem. Bitte versuchen Sie es nach einiger Zeit.";
                    lblStatus.Attributes.Add("class", "alert alert-danger");
                } 
            }

        }
        catch (Exception ex)
        {
            lblStatus.Text = "Es gibt ein Problem. Bitte versuchen Sie es nach einiger Zeit.";
            lblStatus.Attributes.Add("class", "alert alert-danger");
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "btnSubmit_Click", ex.Message);
        }
    }
}