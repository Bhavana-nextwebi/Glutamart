using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_add_product_faqs : System.Web.UI.Page
{
    SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
    public string strProductName = "", strPrices = "",strId="";
    protected void Page_Load(object sender, EventArgs e)
    {
        hdnPid.Value = Request.QueryString["pid"];
        strId = hdnPid.Value;
        btnSave.Attributes.Add("onclick", " this.disabled = 'true';this.value='Please Wait...'; " + ClientScript.GetPostBackEventReference(btnSave, null) + ";");
        
        if (!IsPostBack)
        {
            if (Request.QueryString["pid"] != null)
            {
                GetProductName();
                GetAllFaqs();
            }
            if (Request.QueryString["id"] != null)
            {
                GetFaqDetails();
                GetAllFaqsId();
            }
            if(Request.QueryString["prodId"] != null)
            {
                GetProductNames();
            }
        }
    }
    public void GetFaqDetails()
    {
        try
        {
            List<FAQ> pro = FAQ.EditFaqs(conGV,Request.QueryString["id"]);
            if (pro.Count > 0)
            {
                btnSave.Text = "Update";
                txtQuestion.Text = pro[0].Question;
                txtAnswer.Text = pro[0].Answer;
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetColorMaster", ex.Message);
        }
    }
    public void GetProductName()
    {
        try
        {
            List<ProductDetails> categories = ProductDetails.GetProduct(conGV, Request.QueryString["pid"]);
            if (categories.Count > 0)
            {
                strProductName = categories[0].ProductName;
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetProductName", ex.Message);
        }
    }
    public void GetProductNames()
    {
        try
        {
            List<ProductDetails> categories = ProductDetails.GetProduct(conGV, Request.QueryString["prodId"]);
            if (categories.Count > 0)
            {
                strProductName = categories[0].ProductName;
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetProductName", ex.Message);
        }
    }
    public void GetAllFaqs()
    {
        try
        {
            strPrices = "";
            List<FAQ> fAQs = FAQ.BindAllFaqs(conGV, Request.QueryString["pid"]);
            int i = 0;
            foreach (FAQ price in fAQs)
            {
                strPrices += @"<tr>
                                                <td>" + (i + 1) + @"</td>
                                                <td>" + price.Question + @"</td>
<td>" + price.Answer + @"</td>
                                                <td>" + price.AddedOn.ToString("dd/MMM/yyyy") + @"</td>
                                                <td class='text-center'> 
                                                    <a href='add-product-faqs.aspx?id=" + price.Id + "&prodId=" + price.Pid + "' class='bs-tooltip' data-id='" + price.Id + @"' data-toggle='tooltip' data-placement='top' title='' data-original-title='Edit'>
                                                        <svg xmlns='http://www.w3.org/2000/svg' width='20' height='24' viewBox='0 0 24 24' fill='none' stroke='currentColor' stroke-width='2' stroke-linecap='round' stroke-linejoin='round' class='feather feather-edit'><path d='M11 4H4a2 2 0 0 0-2 2v14a2 2 0 0 0 2 2h14a2 2 0 0 0 2-2v-7'></path><path d='M18.5 2.5a2.121 2.121 0 0 1 3 3L12 15l-4 1 1-4 9.5-9.5z'></path></svg></a>
                                                    <a href='javascript:void(0);' class='bs-tooltip deleteItem ' data-id='" + price.Id + @"' data-toggle='tooltip' data-placement='top' title='' data-original-title='Delete'>
                                                        <svg xmlns='http://www.w3.org/2000/svg' width='20' height='24' viewBox='0 0 24 24' fill='none' stroke='currentColor' stroke-width='2' stroke-linecap='round' stroke-linejoin='round' class='feather feather-trash-2'><polyline points='3 6 5 6 21 6'></polyline><path d='M19 6v14a2 2 0 0 1-2 2H7a2 2 0 0 1-2-2V6m3 0V4a2 2 0 0 1 2-2h4a2 2 0 0 1 2 2v2'></path><line x1='10' y1='11' x2='10' y2='17'></line><line x1='14' y1='11' x2='14' y2='17'></line></svg></a>
                                                </td>

                                            </tr>";
                i++;
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetAllPrices", ex.Message);
        }
    }

    public void GetAllFaqsId()
    {
        try
        {
            strPrices = "";
            List<FAQ> fAQs = FAQ.EditFaqs(conGV, Request.QueryString["id"]);
            int i = 0;
            foreach (FAQ price in fAQs)
            {
                strPrices += @"<tr>
                                                <td>" + (i + 1) + @"</td>
                                                <td>" + price.Question + @"</td>
<td>" + price.Answer + @"</td>
                                                <td>" + price.AddedOn.ToString("dd/MMM/yyyy") + @"</td>
                                                <td class='text-center'> 
                                                    <a href='add-product-faqs.aspx?id=" + price.Id + "&prodId=" + price.Pid + "' class='bs-tooltip' data-id='" + price.Id + @"' data-toggle='tooltip' data-placement='top' title='' data-original-title='Edit'>
                                                        <svg xmlns='http://www.w3.org/2000/svg' width='20' height='24' viewBox='0 0 24 24' fill='none' stroke='currentColor' stroke-width='2' stroke-linecap='round' stroke-linejoin='round' class='feather feather-edit'><path d='M11 4H4a2 2 0 0 0-2 2v14a2 2 0 0 0 2 2h14a2 2 0 0 0 2-2v-7'></path><path d='M18.5 2.5a2.121 2.121 0 0 1 3 3L12 15l-4 1 1-4 9.5-9.5z'></path></svg></a>
                                                    <a href='javascript:void(0);' class='bs-tooltip deleteItem ' data-id='" + price.Id + @"' data-toggle='tooltip' data-placement='top' title='' data-original-title='Delete'>
                                                        <svg xmlns='http://www.w3.org/2000/svg' width='20' height='24' viewBox='0 0 24 24' fill='none' stroke='currentColor' stroke-width='2' stroke-linecap='round' stroke-linejoin='round' class='feather feather-trash-2'><polyline points='3 6 5 6 21 6'></polyline><path d='M19 6v14a2 2 0 0 1-2 2H7a2 2 0 0 1-2-2V6m3 0V4a2 2 0 0 1 2-2h4a2 2 0 0 1 2 2v2'></path><line x1='10' y1='11' x2='10' y2='17'></line><line x1='14' y1='11' x2='14' y2='17'></line></svg></a>
                                                </td>

                                            </tr>";
                i++;
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetAllPrices", ex.Message);
        }
    }

    protected void btnSave_Click(object sender, EventArgs e)
    {
        lblStatus.Visible = true;
        try
        {
            if (Page.IsValid)
            {
                FAQ price = new FAQ();
                if (btnSave.Text == "Update")
                {
                    price.Id = Convert.ToInt32(Request.QueryString["id"]);
                    price.Question = txtQuestion.Text;
                    price.Answer = txtAnswer.Text;
                    price.AddedOn = TimeStamps.UTCTime();
                    price.Status = "Active";
                    int result = FAQ.UpdateFaq(conGV, price);
                    if (result > 0)
                    {
                        GetFaqDetails();
                        GetAllFaqsId();
                        GetProductNames();
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "Message", "alert('Faq Details Updated successfully.');window.location='" + Request.RawUrl + "';", true);

                        //lblStatus.Text = "Faq Details Updated successfully.";
                        //lblStatus.Attributes.Add("class", "alert alert-success");
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "Message", "alert('There is some problem now. Please try after some time');window.location='" + Request.RawUrl + "';", true);

                    }
                }
                else
                {
                    price.Pid = Convert.ToString(Request.QueryString["pid"]);
                    price.Question = txtQuestion.Text;
                    price.Answer = txtAnswer.Text;
                    price.Status = "";
                    price.AddedOn = TimeStamps.UTCTime();
                    price.Status = "Active";
                    int result = FAQ.WriteFaq(conGV, price);
                    if (result > 0)
                    {
                        GetAllFaqs();
                        txtAnswer.Text = txtQuestion.Text = "";
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "Message", "alert('Faq Details added successfully.');window.location='" + Request.RawUrl + "';", true);

                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "Message", "alert('There is some problem now. Please try after some time');window.location='" + Request.RawUrl + "';", true);

                        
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
            FAQ prices = new FAQ();
            prices.Id = Convert.ToInt32(id);
            prices.AddedOn = TimeStamps.UTCTime();
            int exec = FAQ.DeleteFaq(conGV, prices);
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
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "DeleteFaq", ex.Message);
        }
        return x;
    }
}