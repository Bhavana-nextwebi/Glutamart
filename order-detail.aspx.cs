using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class order_detail : System.Web.UI.Page
{

    SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
    public string strUserOrders = "", strSubTotal="", strDelivery="", strFinal="";
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Request.Cookies["mp_i"] == null)
        {
            Response.Redirect("/login.aspx");
        }
        BindOrderDetails();
    }

    public void BindOrderDetails()
    {
        try
        {
            List<OrderItems> report = Reports.GetOrderItems(conGV, Request.QueryString["o"]);
            if (report.Count > 0)
            {
                decimal fPrice = 0;
                for (int i = 0; i < report.Count; i++)
                {

                    decimal price = 0, qty = 0;
                    decimal.TryParse(report[i].Quantity, out qty);
                    decimal.TryParse(report[i].Price, out price);
                    fPrice += (qty * price);
                    strUserOrders += @"<tr style='border: 2px solid #d8d2d2;'>
                                            <td>" + report[i].ProductName + @"</td>
                                            <td>₹" + report[i].Price + @"</td>
                                            <td>" + report[i].Quantity + @"</td>
                                            <td>₹" + (qty * price).ToString(".##") + @"</td>
                                        </tr>";
                }
                strSubTotal = fPrice.ToString(".##");
                strDelivery = "0";
                strFinal = fPrice.ToString(".##");

            }
            else
            {
                Response.Redirect("/es/my-orders.aspx");
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "BindOrderDetails", ex.Message);
        }
    }
}