using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Razorpay.Api;

public partial class pay_now : System.Web.UI.Page
{

    SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ToString());
    public string strUserName = "", strLink1 = "", strLink2 = "", strLink3 = "", buyerEmail = "", buyerName = "", BuyerMobile = "", paybleAmount = "", buyerAmount = "", orderIdd = "";
    public string strSubTotal = "", strTotal = "", strShipping = "", strCarts = "", strDiscount = "";
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Request.Cookies["bs_i"] == null)
        {
            CreateVisitedUser();
            liAccount.Visible = liLogName.Visible = false;
            liRegister.Visible = liLogin.Visible = true;
        }
        else
        {
            liAccount.Visible = liLogName.Visible = true;
            liRegister.Visible = liLogin.Visible = false;
            GetUserDestails();
        }
        LoadCategories();
        BindCart();
        CreateOrder();
    }

    public void BindCart()
    {
        try
        {
            List<CartDetails> carts = CartDetails.GetCartDetails(conGV);
            if (carts.Count > 0)
            {
                string listings = "";
                decimal price = 0, minShip = 0, shipAmount = 0, pqtys = 0, shpAmt = 0;




                for (var i = 0; i < carts.Count; i++)
                {
                    decimal.TryParse(carts[0].ShippingFee, out shipAmount);

                    var qty = Convert.ToDecimal(carts[i].Qty);
                    price += (Convert.ToDecimal(carts[i].DiscountPrice) * qty);
                    pqtys += Convert.ToDecimal(carts[i].Qty);

                    string cutPrice = "";
                    if (carts[i].ActualPrice != "")
                    {
                        cutPrice = "<strike><b>₹" + carts[i].ActualPrice + @"</b></strike>";
                    }

                    listings += @"<div class='checkout-items'>
                                <div class='row'>
                                    <div class='col-md-3'>
                                        <img style='height: 100px;' src='/" + carts[i].ProductImage + @"' class='img-responsive' />
                                    </div>
                                    <div class='col-md-6'>
                                        <h4>" + carts[i].ProductName + @"</h4>
                                        <p><b>₹" + carts[i].DiscountPrice + @"</b> " + cutPrice + @"</p>

                                    </div>

                                </div>
                            </div>";

                }
                strCarts = listings; 

            }
            else
            {
                Response.Redirect("/category/All");
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "BindCart", ex.Message);
        }
    }

    protected void CreateOrder()
    {
        if (Request.QueryString["order"] == null)
        {
            Response.Redirect("Default.aspx");
        }
        try
        {
            double cost = 0;
            string orderid = Convert.ToString(Request.QueryString["o"]);
            Session["orderid"] = orderid;
            string cart = string.Empty;

            var ord = Reports.GetaAllOrders(conGV).Where(x => x.OrderGuid == Request.QueryString["order"]).FirstOrDefault();
            if (ord != null)
            {


                cost = Convert.ToDouble(ord.TotalPrice);
                strSubTotal = ord.SubTotal;
                strShipping = ord.Shipping;
                strDiscount = ord.Discount;
                strTotal = ord.TotalPrice;

                buyerEmail = ord.EmailId;
                buyerName = ord.UserName;
                BuyerMobile = ord.Contact;

                paybleAmount = cost.ToString(); ;
                buyerAmount = (cost * 100).ToString();
                 
                Session["payble"] = buyerAmount;

                Dictionary<string, object> input = new Dictionary<string, object>();
                input.Add("amount", buyerAmount); // this amount should be same as transaction amount
                input.Add("currency", "INR");
                input.Add("receipt", orderid);


                string key = "rzp_live_nMooh6Cu6Glp8l";
                string secret = "Ie6IkYppF8KeRdERupqOQkEl";
                //string key = "rzp_live_fdLBVg2qORT29J";
                //string secret = "HdTizOcN54hEBYbFJucbwWKI";
                RazorpayClient client = new RazorpayClient(key, secret);

                ServicePointManager.Expect100Continue = true;
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                Razorpay.Api.Order order = client.Order.Create(input);
                orderIdd = order["id"].ToString();

                
            }

        }
        catch (Exception ex)
        {

        }

    }

    public void LoadCategories()
    {
        try
        {
            var categories = Category.GetAllCategory(conGV).OrderBy(x => x.DisplayOrder);

            foreach (Category cat in categories.Where(s => s.CatType.ToLower() == "men").ToList())
            {
                string url = "/category/" + CommonModel.seourl(cat.CategoryName.ToLower());
                strLink1 += "<li><a href='" + url + "' title='" + cat.CategoryName + "'>" + cat.CategoryName + "</a></li>";
            }

            var catW = categories.Where(s => s.CatType.ToLower() == "women").ToList();
            string wCats = "";
            int rows = 1;
            foreach (Category cat in catW)
            {
                string url = "/category/" + CommonModel.seourl(cat.CategoryName.ToLower());
                wCats += "<li><a href='" + url + "' title='" + cat.CategoryName + "'>" + cat.CategoryName + "</a></li>";

                if (rows % (Math.Round(catW.Count / (decimal)2) + 1) == 0 || catW.Count == rows)
                {
                    strLink2 += @"<div class='col-lg-4 col-md-4 col-sm-12 col-xs-12'>
                                                                    <div class='block-subcategories'> 
                                                                        <ul><li>" + wCats + @"</li></ul>
                                                                    </div>
                                                                </div>";
                    wCats = "";
                }
                rows++;

            }

        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "LoadCategories", ex.Message);
        }
    }

    public void GetUserDestails()
    {
        try
        {
            List<UserDetails> ud = UserDetails.GetLoggedUser(conGV, Request.Cookies["bs_i"].Value);
            if (ud.Count > 0)
            {
                strUserName = ud[0].FirstName + " " + ud[0].LastName;
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetUserDestails", ex.Message);
        }
    }

    public void CreateVisitedUser()
    {
        if (HttpContext.Current.Request.Cookies["bs_v"] == null)
        {
            HttpCookie cookie = new HttpCookie("bs_v");
            cookie.Value = Guid.NewGuid().ToString();
            cookie.Expires = TimeStamps.UTCTime().AddDays(30);
            Response.Cookies.Add(cookie);
        }
    }
}