using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_zipcode : System.Web.UI.Page
{
    SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
    public string strZipcodes = "", strUKey = "";
    protected void Page_Load(object sender, EventArgs e)
    {
        btnSave.Attributes.Add("onclick", " this.disabled = 'true';this.value='Please Wait...'; " + ClientScript.GetPostBackEventReference(btnSave, null) + ";");
        GetAllZipCode("");
        if (!IsPostBack)
        {
            if (Request.QueryString["id"] != null)
            {
                GetZipCode();
            }
        }
    }

    public void GetAllZipCode(string zipCode)
    {
        try
        {
            strZipcodes = "";
            List<ZipCode> zips = ZipCode.GetAllZipCode(conGV, zipCode).Take(100).ToList();
            int i = 0;
            foreach (ZipCode zip in zips)
            {
                strZipcodes += @"<tr>
                                                <td>" + (i + 1) + @"</td>
                                                <td>" + zip.ZCode + @"</td> 
                                                <td>" + zip.AddedOn.ToString("dd/MMM/yyyy") + @"</td>
                                                <td class='text-center'> 
                                                    <a href='zipcode.aspx?id=" + zip.Id + @"' class='bs-tooltip' data-id='" + zip.Id + @"' data-toggle='tooltip' data-placement='top' title='' data-original-title='Edit'>
                                                        <svg xmlns='http://www.w3.org/2000/svg' width='20' height='24' viewBox='0 0 24 24' fill='none' stroke='currentColor' stroke-width='2' stroke-linecap='round' stroke-linejoin='round' class='feather feather-edit'><path d='M11 4H4a2 2 0 0 0-2 2v14a2 2 0 0 0 2 2h14a2 2 0 0 0 2-2v-7'></path><path d='M18.5 2.5a2.121 2.121 0 0 1 3 3L12 15l-4 1 1-4 9.5-9.5z'></path></svg></a>
                                                    <a href='javascript:void(0);' class='bs-tooltip deleteItem warning confirm' data-id='" + zip.Id + @"' data-toggle='tooltip' data-placement='top' title='' data-original-title='Delete'>
                                                        <svg xmlns='http://www.w3.org/2000/svg' width='20' height='24' viewBox='0 0 24 24' fill='none' stroke='currentColor' stroke-width='2' stroke-linecap='round' stroke-linejoin='round' class='feather feather-trash-2'><polyline points='3 6 5 6 21 6'></polyline><path d='M19 6v14a2 2 0 0 1-2 2H7a2 2 0 0 1-2-2V6m3 0V4a2 2 0 0 1 2-2h4a2 2 0 0 1 2 2v2'></path><line x1='10' y1='11' x2='10' y2='17'></line><line x1='14' y1='11' x2='14' y2='17'></line></svg></a>
                                                </td>

                                            </tr>";
                i++;
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetAllZipCode", ex.Message);
        }
    }

    public void GetZipCode()
    {
        try
        {
            List<ZipCode> colors = ZipCode.GetZipCode(conGV, Request.QueryString["id"]);
            if (colors.Count > 0)
            {
                btnSave.Text = "Update";
                txtZip.Text = colors[0].ZCode;
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetZipCode", ex.Message);
        }
    }

    protected void btnSave_Click(object sender, EventArgs e)
    {
        lblStatus.Visible = true;
        try
        {
            if (Page.IsValid)
            {
                ZipCode zip = new ZipCode();
                if (btnSave.Text == "Update")
                {
                    zip.Id = Convert.ToInt32(Request.QueryString["id"]);
                    zip.ZCode = txtZip.Text;
                    zip.ShippingCharge = txtPrice.Text;
                    zip.AddedIP = CommonModel.IPAddress();
                    zip.AddedOn = TimeStamps.UTCTime();
                    zip.Status = "Active";
                    int result = ZipCode.UpdateZipCode(conGV, zip);
                    if (result > 0)
                    {
                        GetAllZipCode("");
                        lblStatus.Text = "Zip Updated successfully.";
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
                    zip.ZCode = txtZip.Text;
                    zip.ShippingCharge = txtPrice.Text;
                    zip.AddedIP = CommonModel.IPAddress();
                    zip.AddedOn = TimeStamps.UTCTime();
                    zip.Status = "Active";
                    int result = ZipCode.InsertZipCode(conGV, zip);
                    if (result > 0)
                    {
                        GetAllZipCode("");
                        txtZip.Text = "";
                        lblStatus.Text = "Zip added successfully.";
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

    [WebMethod(EnableSession = true)]
    public static string Delete(string id)
    {
        string x = "";
        try
        {
            SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
            ZipCode zip = new ZipCode();
            zip.Id = Convert.ToInt32(id);
            zip.AddedOn = TimeStamps.UTCTime();
            zip.AddedIP = CommonModel.IPAddress();
            int exec = ZipCode.DeleteZipCode(conGV, zip);
            if (exec > 0)
            {
                x = "Success";
            }
            else
            {
                x = "W";
            }

        }
        catch (Exception ex)
        {
            x = "W";
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "Delete", ex.Message);
        }
        return x;
    }

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        GetAllZipCode(txtSearch.Text);
    }
}