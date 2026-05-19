using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class my_profile : System.Web.UI.Page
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
        if (!IsPostBack)
        {
            BindYears();
            GetUserDetails();
        }
    }

    public void GetUserDetails()
    {
        try
        {
            List<UserDetails> address = UserDetails.GetLoggedUser(conGV, Request.Cookies["mp_i"].Value);
            if (address.Count > 0)
            {

                rblTitle.SelectedIndex = address[0].Title == "Male" ? 0 : 1; 
                txtEmail.Text = address[0].EmailId;
                txtEmail.ReadOnly = true;
                txtFName.Text = address[0].FirstName;
                txtLName.Text = address[0].LastName;
                txtMobile.Text = address[0].ContactNo;
         
                if (address[0].DOB.Split('/').Length > 2)
                {
                    ddlDay.SelectedIndex = address[0].DOB.Split('/')[0] == "" ? 0 : ddlDay.Items.IndexOf(ddlDay.Items.FindByText(address[0].DOB.Split('/')[0]));
                    ddlMonth.SelectedIndex = address[0].DOB.Split('/')[1] == "" ? 0 : ddlMonth.Items.IndexOf(ddlMonth.Items.FindByValue(address[0].DOB.Split('/')[1]));
                    ddlYear.SelectedIndex = address[0].DOB.Split('/')[2] == "" ? 0 : ddlYear.Items.IndexOf(ddlYear.Items.FindByText(address[0].DOB.Split('/')[2]));
                }

                btnSubmit.Text = "Update";
            }
        }
        catch (Exception ex)
        {
            lblStatus.Text = "There is some problem now. Please try after some time.";
            lblStatus.Attributes.Add("class", "alert alert-danger");
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetUserDetails", ex.Message);
        }
    }

    public void BindYears()
    {
        try
        {
            ddlYear.Items.Clear();
            int year = TimeStamps.UTCTime().Year;
            for (int y = 0; y < 100; y++)
            {
                ddlYear.Items.Add(new ListItem((year - y).ToString(), (year - y).ToString()));
            }
            ddlYear.Items.Insert(0, new ListItem("Year", ""));
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "BindYears", ex.Message);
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

                UserDetails ud = new UserDetails();
                ud.UserGuid = Request.Cookies["mp_i"].Value;
                ud.Title = rblTitle.SelectedItem.Text;
                ud.FirstName = txtFName.Text;
                ud.ContactNo = txtMobile.Text;
                ud.LastName = txtLName.Text;
                ud.DOB = (ddlDay.SelectedIndex > 0 && ddlDay.SelectedIndex > 0 && ddlDay.SelectedIndex > 0) ? ddlDay.SelectedItem.Text + "/" + ddlMonth.SelectedItem.Value + "/" + ddlYear.SelectedItem.Text : "";
                ud.Subscribed = "Yes";
                ud.AddedIP = CommonModel.IPAddress();
                ud.AddedDateTime = dts;

                int exAD = UserDetails.UpdateUser(conGV, ud);
                if (exAD > 0)
                {
                    lblStatus.Text = "Profile Updated successfully";
                    lblStatus.Attributes.Add("class", "alert alert-success");

                }
                else
                {
                    lblStatus.Text = "There is some problem now. Please try after some time.";
                    lblStatus.Attributes.Add("class", "alert alert-danger");
                }
            }

        }
        catch (Exception ex)
        {
            lblStatus.Text = "There is some problem now. Please try after some time.";
            lblStatus.Attributes.Add("class", "alert alert-danger");
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "btnSubmit_Click", ex.Message);
        }
    }
}