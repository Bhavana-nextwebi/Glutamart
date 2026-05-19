using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_add_coupon : System.Web.UI.Page
{
    SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
    public string strColors = "", strUKey = "";
    protected void Page_Load(object sender, EventArgs e)
    {
        btnSave.Attributes.Add("onclick", " this.disabled = 'true';this.value='Please Wait...'; " + ClientScript.GetPostBackEventReference(btnSave, null) + ";");
        GetAllCoupon();
        if (!IsPostBack)
        {
            if (Request.QueryString["id"] != null)
            {
                GetCoupon();
            }
        }
    }

    public void GetAllCoupon()
    {
        try
        {
            strColors = "";
            List<CouponCode> couponCodes = CouponCode.GetAllCoupon(conGV);
            int i = 0;
            foreach (CouponCode coupon in couponCodes)
            {
                strColors += @"<tr>
                                                <td>" + (i + 1) + @"</td>
                                                <td>" + coupon.CType + @"</td><td>" + coupon.CValue + @"</td><td>" + coupon.CCode + @"</td><td>" + coupon.ExpiryDate.ToString("dd/MMM/yyyy") + @"</td>
                                                <td>" + coupon.AddedOn.ToString("dd/MMM/yyyy") + @"</td>
                                                <td class='text-center'> 
                                                    <a href='color-master.aspx?id=" + coupon.Id + @"' class='bs-tooltip' data-id='" + coupon.Id + @"' data-toggle='tooltip' data-placement='top' title='' data-original-title='Edit'>
                                                        <svg xmlns='http://www.w3.org/2000/svg' width='20' height='24' viewBox='0 0 24 24' fill='none' stroke='currentColor' stroke-width='2' stroke-linecap='round' stroke-linejoin='round' class='feather feather-edit'><path d='M11 4H4a2 2 0 0 0-2 2v14a2 2 0 0 0 2 2h14a2 2 0 0 0 2-2v-7'></path><path d='M18.5 2.5a2.121 2.121 0 0 1 3 3L12 15l-4 1 1-4 9.5-9.5z'></path></svg></a>
                                                    <a href='javascript:void(0);' class='bs-tooltip deleteItem warning confirm' data-id='" + coupon.Id + @"' data-toggle='tooltip' data-placement='top' title='' data-original-title='Delete'>
                                                        <svg xmlns='http://www.w3.org/2000/svg' width='20' height='24' viewBox='0 0 24 24' fill='none' stroke='currentColor' stroke-width='2' stroke-linecap='round' stroke-linejoin='round' class='feather feather-trash-2'><polyline points='3 6 5 6 21 6'></polyline><path d='M19 6v14a2 2 0 0 1-2 2H7a2 2 0 0 1-2-2V6m3 0V4a2 2 0 0 1 2-2h4a2 2 0 0 1 2 2v2'></path><line x1='10' y1='11' x2='10' y2='17'></line><line x1='14' y1='11' x2='14' y2='17'></line></svg></a>
                                                </td>

                                            </tr>";
                i++;
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetAllCoupon", ex.Message);
        }
    }

    public void GetCoupon()
    {
        try
        {
            CouponCode coupon = CouponCode.GetAllCoupon(conGV).Where(s => s.Id == Convert.ToInt32(Request.QueryString["id"])).FirstOrDefault();
            if (coupon != null)
            {
                btnSave.Text = "Update";
                txtCode.Text = coupon.CCode;
                txtDate.Text = coupon.ExpiryDate.ToString("dd/MMM/yyyy");
                txtValue.Text = coupon.CValue;
                ddlType.SelectedIndex = ddlType.Items.IndexOf(ddlType.Items.FindByText(coupon.CType));
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetCoupon", ex.Message);
        }
    }

    protected void btnSave_Click(object sender, EventArgs e)
    {
        lblStatus.Visible = true;
        try
        {
            if (Page.IsValid)
            {
                CouponCode coupon = new CouponCode();
                if (btnSave.Text == "Update")
                {
                    coupon.Id = Convert.ToInt32(Request.QueryString["id"]);
                    coupon.CType = ddlType.SelectedItem.Text;
                    coupon.CCode = txtCode.Text;
                    coupon.CValue = txtValue.Text;
                    coupon.ExpiryDate = txtDate.Text == "" ? TimeStamps.UTCTime() : Convert.ToDateTime(txtDate.Text);
                    coupon.AddedOn = TimeStamps.UTCTime();
                    coupon.Status = "Active";
                    int result = CouponCode.UpdateCouponCode(conGV, coupon);
                    if (result > 0)
                    {
                        GetAllCoupon();
                        lblStatus.Text = "Coupon Updated successfully.";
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
                    coupon.CType = ddlType.SelectedItem.Text;
                    coupon.CCode = txtCode.Text;
                    coupon.CValue = txtValue.Text;
                    coupon.ExpiryDate = txtDate.Text == "" ? TimeStamps.UTCTime() : Convert.ToDateTime(txtDate.Text);
                    coupon.AddedOn = TimeStamps.UTCTime();
                    coupon.Status = "Active";
                    int result = CouponCode.InsertCouponCode(conGV, coupon);
                    if (result > 0)
                    {
                        GetAllCoupon();
                        txtDate.Text = txtCode.Text = txtValue.Text = "";
                        lblStatus.Text = "Coupon added successfully.";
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
            CouponCode cat = new CouponCode();
            cat.Id = Convert.ToInt32(id);
            cat.AddedOn = TimeStamps.UTCTime();
            int exec = CouponCode.DeleteCouponCode(conGV, cat);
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
}