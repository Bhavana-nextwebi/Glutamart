using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Web;
using Razorpay.Api;

public partial class payment_status : System.Web.UI.Page
{
    SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
    public string payStatus = "";
    protected void Page_Load(object sender, EventArgs e)
    {

        #region   4. Get details of this payment order Using TransactionId
        ////  Get details of this payment order Using TransactionId
        try
        {

            string paymentId = Request.Form["razorpay_payment_id"];

            string orderid = Request.Form["orderIdd"].ToString();
            string buyerAmount = Request.Form["buyerAmount"].ToString();

            Dictionary<string, object> input = new Dictionary<string, object>();
            input.Add("amount", Convert.ToInt32(buyerAmount)); // this amount should be same as transaction amount

            
            string key = "rzp_live_nMooh6Cu6Glp8l";
            string secret = "Ie6IkYppF8KeRdERupqOQkEl";

            RazorpayClient client = new RazorpayClient(key, secret);

            Razorpay.Api.Payment payment = client.Payment.Fetch(paymentId);
            Razorpay.Api.Payment capturedPayment = payment.Capture(input);
            string sts = capturedPayment["status"];

            NameValueCollection nvc = Request.Form;

            Orders orders = new Orders();
            if (sts == "captured")
            {
                string Oid = UserCheckout.GetOrderId(conGV, orderid);
                string rId = UserCheckout.GetRMax(conGV);
                orders.OrderGuid = orderid;
                orders.PaymentStatus = "Paid";
                orders.OrderStatus = "In Process";
                orders.PaymentId = paymentId;
                orders.hostedCheckoutId = "";
                orders.RMax = rId;
                orders.ReceiptNo = "MPR" + rId;
                int x = UserCheckout.UpdateUserOrder(conGV, orders);
                if (x > 0)
                {
                    string uid = HttpContext.Current.Request.Cookies["bs_i"] != null ? HttpContext.Current.Request.Cookies["bs_i"].Value : HttpContext.Current.Request.Cookies["bs_v"].Value;
                    //ProductDetails.UpdateProductQuantity(conGV, orderid);
                    UserCheckout.SendToUser(conGV, orderid);
                    CartDetails.RemoveAllItemsFromCart(conGV, uid);
                    Response.Redirect("pay-success.aspx?o=" + Oid);
                }
            }
            else
            {
                string Oid = UserCheckout.GetOrderId(conGV, orderid);
                string rId = UserCheckout.GetRMax(conGV);
                orders.OrderGuid = Request.QueryString["oGuid"];
                orders.PaymentStatus = "Failed";
                orders.OrderStatus = "Failed";
                orders.PaymentId = "";
                orders.hostedCheckoutId = "";
                orders.RMax = "";
                orders.ReceiptNo = "";
                int x = UserCheckout.UpdateUserOrder(conGV, orders);

                Response.Redirect("pay-error.aspx");

            }

            //ScriptManager.RegisterStartupScript(this, this.GetType(), "Message", "alert('Transaction Id = '+'" + objPaymentRequestDetailsResponse.status + "');", true);
            // MessageBox.Show("Transaction Id = " + objPaymentRequestDetailsResponse.transaction_id);
        }
        catch (ArgumentNullException ex)
        {

            Response.Write(ex.Message);
            payStatus = @"There is some problem now. Please try again later ";
        }
        catch (WebException ex)
        {
            Response.Write(ex.Message);
            payStatus = @"There is some problem now. Please try again later ";
        }
        catch (Exception ex)
        {
            Response.Write("Error:" + ex.Message);
            payStatus = @"There is some problem now. Please try again later ";
        }
        #endregion

    }
}

