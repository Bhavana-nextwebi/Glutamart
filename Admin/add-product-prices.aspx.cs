using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_add_product_prices : System.Web.UI.Page
{

    SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
    public string strProductName = "", strPrices = "";
    protected void Page_Load(object sender, EventArgs e)
    {
        btnSave.Attributes.Add("onclick", " this.disabled = 'true';this.value='Please Wait...'; " + ClientScript.GetPostBackEventReference(btnSave, null) + ";");
        GetAllPrices();
        GetProductName();
        if (!IsPostBack)
        {
            if (Request.QueryString["p_id"] != null)
            {
                GetPrice();
            }
        }
    }

    public void GetProductName()
    {
        try
        {
            List<ProductDetails> categories = ProductDetails.GetProduct(conGV, Request.QueryString["id"]);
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

    public void GetAllPrices()
    {
        try
        {
            strPrices = "";
            List<ProductPrices> prices = ProductDetails.GetAllProductPrices(conGV, Request.QueryString["id"]);
            int i = 0;
            foreach (ProductPrices price in prices)
            {
                strPrices += @"<tr>
                                                <td>" + (i + 1) + @"</td>
                                                <td>" + price.ProductSize + @"</td>
<td>" + price.SizeDesc + @"</td>
<td>" + price.ActualPrice + @"</td>
<td>" + price.DiscountPrice + @"</td>
                                                <td>" + price.AddedOn.ToString("dd/MMM/yyyy") + @"</td>
                                                <td class='text-center'> 
                                                    <a href='add-product-prices.aspx?p_id=" + price.Id + "&id=" + price.ProductId + @"' class='bs-tooltip' data-id='" + price.Id + @"' data-toggle='tooltip' data-placement='top' title='' data-original-title='Edit'>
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

    public void GetPrice()
    {
        try
        {
            List<ProductPrices> colors = ProductDetails.GetProductPrice(conGV, Request.QueryString["p_id"]);
            if (colors.Count > 0)
            {
                btnSave.Text = "Update";
                txtActual.Text = colors[0].ActualPrice;
                txtDesc.Text = colors[0].SizeDesc;
                txtDiscount.Text = colors[0].DiscountPrice;
                txtSize.Text = colors[0].ProductSize;
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetPrice", ex.Message);
        }
    }

    protected void btnSave_Click(object sender, EventArgs e)
    {
        lblStatus.Visible = true;
        try
        {
            if (Page.IsValid)
            {
                ProductPrices price = new ProductPrices();
                if (btnSave.Text == "Update")
                {
                    price.Id = Convert.ToInt32(Request.QueryString["p_id"]);
                    price.ProductId = Convert.ToInt32(Request.QueryString["id"]);
                    price.ActualPrice = txtActual.Text;
                    price.DiscountPrice = txtDiscount.Text;
                    price.ProductSize = txtSize.Text;
                    price.SizeDesc = txtDesc.Text;
                    price.AddedOn = TimeStamps.UTCTime();
                    price.Status = "Active";
                    int result = ProductDetails.UpdateProductPrices(conGV, price);
                    if (result > 0)
                    {
                        GetAllPrices();
                        lblStatus.Text = "Price Details Updated successfully.";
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
                    price.ProductId = Convert.ToInt32(Request.QueryString["id"]);
                    price.ActualPrice = txtActual.Text;
                    price.DiscountPrice = txtDiscount.Text;
                    price.ProductSize = txtSize.Text;
                    price.SizeDesc = txtDesc.Text;
                    price.AddedOn = TimeStamps.UTCTime();
                    price.Status = "Active";
                    int result = ProductDetails.InsertProductPrices(conGV, price);
                    if (result > 0)
                    {
                        GetAllPrices();
                        txtActual.Text = txtDiscount.Text = txtSize.Text = txtDesc.Text = "";
                        lblStatus.Text = "Price Details added successfully.";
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
            ProductPrices prices = new ProductPrices();
            prices.Id = Convert.ToInt32(id);
            prices.AddedOn = TimeStamps.UTCTime();
            int exec = ProductDetails.DeleteProductPrices(conGV, prices);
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
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "DeleteP", ex.Message);
        }
        return x;
    }
}