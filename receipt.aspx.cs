using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class receipt : System.Web.UI.Page
{
    SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ToString());
    public string productDetails = "", strTo = "", strDelAddress = "", subTotal = "", TotalTaxes = "", strDiscount = "", delCharge = "", FinalPrice = "", payMode = "", orderDate = "", ShipMethod = "";
    public string finalDiscount = "", strTransactional = "", strReceiptNo = "", strOrderId = "", strCODCharge = "", strTaxableAmount = "";
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Request.Cookies["mp_i"] != null || Request.Cookies["mp_aid"] != null)
        {
            if (Request.QueryString["o"] != null)
            {
                ProductDetails();
                GetCustDetails();
            }
        }
        else
        {
            Response.Redirect(ConfigurationManager.AppSettings["domain"]);
        }
    }


    public void ProductDetails()
    {
        try
        {
            List<Orders> report = Reports.GetaAllOrders(conGV).Where(s => s.OrderGuid == Request.QueryString["o"]).ToList();
            if (report.Count > 0)
            {

                TotalTaxes = Convert.ToString(report[0].Tax);
                strTaxableAmount = Convert.ToString(report[0].SubTotalWithoutTax);
                subTotal = Convert.ToString(report[0].SubTotal);
                strOrderId = Convert.ToString(report[0].OrderId);
                strDiscount = Convert.ToString(report[0].Discount);
                delCharge = Convert.ToString(report[0].Shipping);
                FinalPrice = Convert.ToString(report[0].TotalPrice);
                payMode = Convert.ToString(report[0].PaymentMode);
                orderDate = Convert.ToDateTime(report[0].OrderOn).ToString("dd-MMM-yyyy HH:mm:ss tt");
                strReceiptNo = Convert.ToString(report[0].ReceiptNo);

                List<OrderItems> items = Reports.GetOrderItems(conGV, Request.QueryString["o"]);
                if (items.Count > 0)
                {
                    decimal fPrice = 0;
                    for (int i = 0; i < items.Count; i++)
                    {

                        decimal price = 0, qty = 0;
                        decimal.TryParse(items[i].Quantity, out qty);
                        decimal.TryParse(items[i].Price, out price);
                        fPrice += (qty * price);
                        productDetails += @"<tr><td> 
<b>" + items[i].ProductName + @"</b><br>
<small>
" + items[i].Size + @"" + items[i].SizeDesc + @"
</small></td><td align='right'>" + items[i].TaxPercent + @"%</td><td align='right'>" + items[i].Quantity + @"</td><td align='right'>₹ " + (price) + @"</td><td align='right' colspan='2'>₹ " + ((price) * qty) + @"</td></tr>
";
                    }


                }
                else
                {
                    Response.Redirect("my-orders.aspx");
                }
            }

        }
        catch (Exception ex)
        {
            Response.Write(ex.Message);
        }

    }



    public void GetCustDetails()
    {
        try
        {
            List<UserBillingAddress> billing = DashBoard.GetBillingAddress(conGV, Request.QueryString["o"]);
            List<UserDeliveryAddress> delivery = DashBoard.GetDeliveryAddress(conGV, Request.QueryString["o"]);

            if (billing.Count > 0)
            {
                strTo = billing[0].FirstName + " " + billing[0].LastName + "<br>" + billing[0].Mobile + "<br/>" + billing[0].Landline + "<br>" + billing[0].EmailId + "<br>" + billing[0].Address1 + "<br>" + billing[0].Address2 + "<br>" + billing[0].City + ", " + billing[0].Country + " - " + billing[0].Zip;
            }
            if (delivery.Count > 0)
            {
                strDelAddress = delivery[0].FirstName + " " + delivery[0].LastName + "<br>" + delivery[0].Mobile + "<br/>" + delivery[0].Landline + "<br>" + delivery[0].Address1 + "<br>" + delivery[0].Address2 + "<br>" + delivery[0].City + ", " + delivery[0].Country + " - " + delivery[0].Zip;
            }
        }
        catch (Exception ex)
        {

        }
    }


    public string GetPaymentStatus()
    {
        string ss = "";
        try
        {
            string query = "Select * from payment where order_id = @order_id";
            SqlCommand cmd = new SqlCommand(query, conGV);
            cmd.Parameters.Add("@order_id", SqlDbType.NVarChar).Value = Request.QueryString["oid"];
            SqlDataAdapter sDa = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sDa.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                ss = dt.Rows[0]["pay_status"].ToString();
            }
        }
        catch (Exception ex)
        {

        }
        return ss;
    }

}