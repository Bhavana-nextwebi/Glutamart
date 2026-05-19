using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_css_settings : System.Web.UI.Page
{
    SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
    public string strColors = "", strUKey = "";
    protected void Page_Load(object sender, EventArgs e)
    {
        btnSave.Attributes.Add("onclick", " this.disabled = 'true';this.value='Please Wait...'; " + ClientScript.GetPostBackEventReference(btnSave, null) + ";");

        if (!IsPostBack)
            GetAppSettings();

    }


    public void GetAppSettings()
    {
        try
        {
            AppSettings app = AppSettings.GetAppSettings(conGV);
            if (app.ShippingFee != null)
            {
                btnSave.Text = "Update";
                txtShippings.Text = app.ShippingFee;
                txtSameDay.Text = app.SameDayShippingFee;
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetAppSettings", ex.Message);
        }
    }

    protected void btnSave_Click(object sender, EventArgs e)
    {
        lblStatus.Visible = true;
        try
        {
            if (Page.IsValid)
            {
                AppSettings app = new AppSettings();
                if (btnSave.Text == "Update")
                {
                    app.SameDayShippingFee = txtSameDay.Text;
                    app.ShippingFee = txtShippings.Text;
                    app.AddedOn = TimeStamps.UTCTime(); 
                    int result = AppSettings.UpdateAppSettings(conGV, app);
                    if (result > 0)
                    {
                        GetAppSettings();
                        lblStatus.Text = "Settings updated successfully.";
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
                    app.SameDayShippingFee = txtSameDay.Text;
                    app.ShippingFee = txtShippings.Text;
                    app.AddedOn = TimeStamps.UTCTime();
                    int result = AppSettings.InsertAppSettings(conGV, app);
                    if (result > 0)
                    {
                        GetAppSettings(); 
                        lblStatus.Text = "Settings updated successfully.";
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
        catch (Exception ex)
        {
            lblStatus.Text = "There is some problem now. Please try after some time";
            lblStatus.Attributes.Add("class", "alert alert-danger");
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "btnSave_Click", ex.Message);
        }
    }
}