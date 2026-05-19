using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_product_details : System.Web.UI.Page
{
    SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
    public string strColors = "", strUKey = "";
    protected void Page_Load(object sender, EventArgs e)
    {
        GetAllProduct();
         
    }

    public void GetAllProduct()
    {
        //<td> <a href='add-product-images.aspx?id=" + pro.Id + @"' class='bs-tooltip' data-id='" + pro.Id + @"' data-toggle='tooltip' data-placement='top' title='' data-original-title='Add'>
                                                      //  < svg xmlns = 'http://www.w3.org/2000/svg' width = '20' height = '24' viewBox = '0 0 24 24' fill = 'none' stroke = 'currentColor' stroke - width = '2' stroke - linecap = 'round' stroke - linejoin = 'round' class='feather feather-plus-circle'><circle cx = '12' cy='12' r='10'></circle><line x1 = '12' y1='8' x2='12' y2='16'></line><line x1 = '8' y1='12' x2='16' y2='12'></line></svg></a></td>
        try
        {
            strColors = "";
            List<ProductDetails> products = ProductDetails.GetAllProductAdmin(conGV);
            int i = 0;
            foreach (ProductDetails pro in products)
            {
                strColors += @"<tr>
                                                <td>" + (i + 1) + @"</td> 
<td>" + pro.Category + @"</td>
<td>" + pro.ProductName + @"</td> 


<td> <a href='add-product-prices.aspx?id=" + pro.Id + @"' class='bs-tooltip' data-id='" + pro.Id + @"' data-toggle='tooltip' data-placement='top' title='' data-original-title='Add'>
                                                        <svg xmlns='http://www.w3.org/2000/svg' width='20' height='24' viewBox='0 0 24 24' fill='none' stroke='currentColor' stroke-width='2' stroke-linecap='round' stroke-linejoin='round' class='feather feather-plus-circle'><circle cx='12' cy='12' r='10'></circle><line x1='12' y1='8' x2='12' y2='16'></line><line x1='8' y1='12' x2='16' y2='12'></line></svg></a></td>

<td> <a href='add-product-faqs.aspx?pid=" + pro.Id + @"' class='bs-tooltip' data-id='" + pro.Id + @"' data-toggle='tooltip' data-placement='top' title='' data-original-title='Add'>
                                                        <svg xmlns='http://www.w3.org/2000/svg' width='20' height='24' viewBox='0 0 24 24' fill='none' stroke='currentColor' stroke-width='2' stroke-linecap='round' stroke-linejoin='round' class='feather feather-plus-circle'><circle cx='12' cy='12' r='10'></circle><line x1='12' y1='8' x2='12' y2='16'></line><line x1='8' y1='12' x2='16' y2='12'></line></svg></a></td>
<td>" + pro.AddedOn.ToString("dd/MMM/yyyy") + @"</td>
<td class='text-center'> 
                                                    <a href='add-product.aspx?id=" + pro.Id + @"' class='bs-tooltip' data-id='" + pro.Id + @"' data-toggle='tooltip' data-placement='top' title='' data-original-title='Edit'>
                                                        <svg xmlns='http://www.w3.org/2000/svg' width='20' height='24' viewBox='0 0 24 24' fill='none' stroke='currentColor' stroke-width='2' stroke-linecap='round' stroke-linejoin='round' class='feather feather-edit'><path d='M11 4H4a2 2 0 0 0-2 2v14a2 2 0 0 0 2 2h14a2 2 0 0 0 2-2v-7'></path><path d='M18.5 2.5a2.121 2.121 0 0 1 3 3L12 15l-4 1 1-4 9.5-9.5z'></path></svg></a>
                                                    <a href='javascript:void(0);' class='bs-tooltip deleteItem warning confirm' data-id='" + pro.Id + @"' data-toggle='tooltip' data-placement='top' title='' data-original-title='Delete'>
                                                        <svg xmlns='http://www.w3.org/2000/svg' width='20' height='24' viewBox='0 0 24 24' fill='none' stroke='currentColor' stroke-width='2' stroke-linecap='round' stroke-linejoin='round' class='feather feather-trash-2'><polyline points='3 6 5 6 21 6'></polyline><path d='M19 6v14a2 2 0 0 1-2 2H7a2 2 0 0 1-2-2V6m3 0V4a2 2 0 0 1 2-2h4a2 2 0 0 1 2 2v2'></path><line x1='10' y1='11' x2='10' y2='17'></line><line x1='14' y1='11' x2='14' y2='17'></line></svg></a>
                                                </td>

                                            </tr>";
                i++;
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetAllProduct", ex.Message);
        }
    }

    [WebMethod(EnableSession = true)]
    public static string Delete(string id)
    {
        string x = "";
        try
        {
            SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
            ProductDetails pro = new ProductDetails();
            pro.Id = Convert.ToInt32(id);
            pro.AddedOn = TimeStamps.UTCTime();
            pro.AddedIP = CommonModel.IPAddress();
            int exec = ProductDetails.DeleteProduct(conGV, pro);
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