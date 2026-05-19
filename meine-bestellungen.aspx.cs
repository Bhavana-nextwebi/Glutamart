using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class meine_bestellungen : System.Web.UI.Page
{
    SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
    public string strUserOrders = "";
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Request.Cookies["mp_i"] == null)
        {
            Response.Redirect("/login.aspx");
        }
        BindUserOrder();
    }

    public void BindUserOrder()
    {
        try
        {
            List<Orders> report = Reports.GetaAllOrders(conGV).Where(s => s.UserGuid == Request.Cookies["mp_i"].Value).ToList() ;
            if(report.Count > 0)
            {
                for(int i= 0; i < report.Count; i++)
                {
                    string cancel = report[i].OrderStatus.ToLower() == "in process" ? "<a href='javascript:void();' data-id='" + report[i].OrderGuid + @"'  class='btn btn-danger cancelOrder'>Cancel</a>" : "";

                    strUserOrders += @"<tr style='border: 2px solid #d8d2d2;'>
                                            <td><a href='receipt.aspx?o=" + report[i].OrderGuid + @"'>" + report[i].OrderId+ @"</a></td>
                                            <td>" + report[i].OrderOn.ToString("dd-MMM-yyyy") + @"</td>
                                         
                                            <td>" + report[i].OrderStatus + @"</td>
                                            <td>€" + report[i].TotalPrice + @"</td>
                                            <td><a href='order-detail.aspx?o=" + report[i].OrderGuid + @"'><span class='btn-view'>View items</span></a></td>
                                            <td>"+ cancel + @"</td>
                                        </tr>";
                }
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "BindUserOrder", ex.Message);
        }
    }

}