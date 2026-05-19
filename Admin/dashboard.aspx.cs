using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.Services;

public partial class Admin_dashboard : System.Web.UI.Page
{
    SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
    public string strTotalSales = "", strTotalProduct = "", strContact="", strTotalOrder = "", strTotalCustomer = "", strOrders = "", strReviews = "", strBlogs = "", strEmails="";
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            strTotalSales = DashBoard.GetTotalSales(conGV).ToString(".##");
            strTotalProduct = DashBoard.GetProductCount(conGV).ToString();
            strTotalOrder = DashBoard.GetOrderCount(conGV).ToString();
            strTotalCustomer = DashBoard.GetCustomerCount(conGV).ToString();
            strBlogs = DashBoard.NoOfBlogs(conGV).ToString();
            strReviews = DashBoard.NoOfReviews(conGV).ToString();
            strEmails = DashBoard.NoOfEmailSubscribed(conGV).ToString();
            strContact = DashBoard.ContactUs(conGV).ToString();
            BindTop10();
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "Page_Load", ex.Message);
        }
    }

    public void BindTop10()
    {
        try
        {
            strOrders = "";
            List<Orders> orders = DashBoard.GetLast10Orders(conGV).OrderBy(s => s.Id).Take(10).ToList();
            int i = 0;
            foreach (Orders ord in orders)
            {
                 
                strOrders += @"<tr>
                                                <td>" + (i + 1) + @"</td>
                                                <td><a class='shadow-none badge outline-badge-primary' target='_blank' href='/receipt.aspx?o=" + ord.OrderGuid + @"'>" + ord.OrderId + @"</a></td>
  <td>" + ord.UserName + @"</td> 
<td>" + ord.EmailId + @"</td>
 <td>" + ord.Contact + @"</td>  
 <td>" + ord.SubTotal + @"</td> 
 <td>" + ord.Shipping + @"</td>
 <td>" + ord.Discount + @"</td>
 <td>" + ord.TotalPrice + @"</td>
 <td>" + ord.OrderStatus + @"</td>
 <td>" + ord.PaymentStatus + @"</td>
 <td>" + ord.PaymentId + @"</td>
                                                <td>" + ord.OrderOn.ToString("dd/MMM/yyyy") + @"</td>
 
                                                
                                            </tr>";
                i++;

            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "BindTop10", ex.Message);
        }
    }

    [WebMethod(EnableSession = true)]
    public static MonthlyChart DashBoardD()
    {
        SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
        MonthlyChart slp = DashBoard.GetMonthlyValue(conGV);
        return slp;
    }

}