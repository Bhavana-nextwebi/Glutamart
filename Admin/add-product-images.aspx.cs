using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_add_product_images : System.Web.UI.Page
{
    SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
    public string strImages = "", strProductName = "";
    protected void Page_Load(object sender, EventArgs e)
    {
        GetAllImages();
        GetProductName();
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


    public void GetAllImages()
    {
        try
        {
            strImages = "";
            List<ProductImages> imagess = ProductDetails.GetAllProductImage(conGV, Request.QueryString["id"]);
            int i = 0;
            foreach (ProductImages img in imagess)
            {
                strImages += @"<tr>
                                                <td>" + (i + 1) + @"</td>
                                                <td><img src='/" + img.BigImage + @"' style='max-height:50px;' /></td>
                                                <td>" + img.AddedOn.ToString("dd/MMM/yyyy") + @"</td>
                                                <td class='text-center'> 
                                                     <a href='javascript:void(0);' class='bs-tooltip deleteItem' data-id='" + img.Id + @"' data-toggle='tooltip' data-placement='top' title='' data-original-title='Delete'>
                                                        <svg xmlns='http://www.w3.org/2000/svg' width='20' height='24' viewBox='0 0 24 24' fill='none' stroke='currentColor' stroke-width='2' stroke-linecap='round' stroke-linejoin='round' class='feather feather-trash-2'><polyline points='3 6 5 6 21 6'></polyline><path d='M19 6v14a2 2 0 0 1-2 2H7a2 2 0 0 1-2-2V6m3 0V4a2 2 0 0 1 2-2h4a2 2 0 0 1 2 2v2'></path><line x1='10' y1='11' x2='10' y2='17'></line><line x1='14' y1='11' x2='14' y2='17'></line></svg></a>
                                                </td>

                                            </tr>";
                i++;
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetAllImages", ex.Message);
        }
    }

    [WebMethod(EnableSession = true)]
    public static string Delete(string id)
    {
        string x = "";
        try
        {
            SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
            int exec = ProductDetails.DeleteProductImage(conGV, Convert.ToInt32(id));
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