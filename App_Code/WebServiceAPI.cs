using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Services;

/// <summary>
/// Summary description for WebServiceAPI
/// </summary>
[WebService(Namespace = "http://tempuri.org/")]
[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
// To allow this Web Service to be called from script, using ASP.NET AJAX, uncomment the following line. 
[System.Web.Script.Services.ScriptService]
public class WebServiceAPI : System.Web.Services.WebService
{
    SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);

    public WebServiceAPI()
    {

        //Uncomment the following line if using designed components 
        //InitializeComponent(); 
    }

    [WebMethod]
    public string HelloWorld()
    {
        return "Hello World";
    }

    [WebMethod]
    public List<ProductListing> GetProductList(string cat, string colors, string start_price, string end_price, string sort, string tp, string pno)
    {
        List<ProductListing> productListDetails = new List<ProductListing>();
        try
        {
            ProductListingFilter filter = new ProductListingFilter();
            filter.Category = tp.ToLower() == "category" ? CommonModel.urlval(HttpUtility.UrlDecode(cat.Split('?')[0])) : "";
            filter.Color = colors;
            filter.StartPrice = start_price;
            filter.EndPrice = end_price;
            filter.Sorts = sort;
            filter.pno = pno == "" ? 1 : Convert.ToInt32(pno);
            filter.Tags = tp.ToLower() == "brand" ? CommonModel.urlval(HttpUtility.UrlDecode(cat.Split('?')[0])) : "";
            productListDetails = ProductDetails.GetAllProductListed(conGV, filter).ToList();
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetProductList", ex.Message);
        }

        return productListDetails;
    }

    [WebMethod]
    public List<CartDetails> AddToCart(string id, string p_id, string qty)
    {
        List<CartDetails> cart = new List<CartDetails>();
        try
        {
            cart = CartDetails.GetCartDetails(conGV);
            string tp = "Save";
            for (int i = 0; i < cart.Count; i++)
            {
                var crt = cart[i];
                if (crt != null)
                {
                    if (crt.ProductId == Convert.ToInt32(id) && crt.PriceId == Convert.ToInt32(p_id))
                    {
                        CartDetails details = new CartDetails();
                        details.Id = crt.Id;
                        details.Qty = Convert.ToInt32(qty) + crt.Qty;
                        details.AddedOn = TimeStamps.UTCTime();
                        details.AddedIp = CommonModel.IPAddress();
                        CartDetails.UpdateCart(details, conGV);
                        tp = "Update";
                    }
                }
            }

            if (tp == "Save")
            {
                bool isUser = HttpContext.Current.Request.Cookies["mp_i"] == null ? false : true;
                string uid = HttpContext.Current.Request.Cookies["mp_i"] != null ? HttpContext.Current.Request.Cookies["mp_i"].Value : HttpContext.Current.Request.Cookies["mp_v"].Value;
                CartInputs ci = new CartInputs();
                ci.id = id;
                ci.p_id = p_id;
                ci.qty = qty;
                ci.isUser = isUser;
                ci.uguid = uid;
                int x = CartDetails.SaveCart(conGV, ci);
            }
            cart = CartDetails.GetCartDetails(conGV);
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "AddToCart", ex.Message);
        }

        return cart;
    }

    [WebMethod]
    public List<CartDetails> AddOtherToCart(string id, string p_id, string qty, string dVal)
    {
        List<CartDetails> cart = new List<CartDetails>();
        try
        {
            cart = CartDetails.GetCartDetails(conGV);
            string tp = "Save";
            for (int i = 0; i < cart.Count; i++)
            {
                var crt = cart[i];
                if (crt != null)
                {
                    if (crt.ProductId == Convert.ToInt32(id) && crt.PriceId == Convert.ToInt32(p_id))
                    {
                        CartDetails details = new CartDetails();
                        details.Id = crt.Id;
                        details.Qty = Convert.ToInt32(qty) + crt.Qty;
                        details.AddedOn = TimeStamps.UTCTime();
                        details.AddedIp = CommonModel.IPAddress();
                        CartDetails.UpdateCart(details, conGV);
                        tp = "Update";
                    }
                }
            }

            if (tp == "Save")
            {
                bool isUser = HttpContext.Current.Request.Cookies["mp_i"] == null ? false : true;
                string uid = HttpContext.Current.Request.Cookies["mp_i"] != null ? HttpContext.Current.Request.Cookies["mp_i"].Value : HttpContext.Current.Request.Cookies["mp_v"].Value;
                CartInputs ci = new CartInputs();
                ci.id = id;
                ci.p_id = p_id;
                ci.qty = qty;
                ci.isUser = isUser;
                ci.uguid = uid;
                int x = CartDetails.SaveCart(conGV, ci);
            }
            cart = CartDetails.GetCartDetails(conGV);
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "AddToCart", ex.Message);
        }

        return cart;
    }

    [WebMethod]
    public List<CartDetails> GetUserCart()
    {
        List<CartDetails> newCart = new List<CartDetails>();
        try
        {
            newCart = CartDetails.GetCartDetails(conGV);
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetUserCart", ex.Message);
        }
        return newCart;
    }

    [WebMethod]
    public string CheckCartItem()
    {
        string x = "No";
        try
        {
            string uid = HttpContext.Current.Request.Cookies["mp_i"] != null ? HttpContext.Current.Request.Cookies["mp_i"].Value : HttpContext.Current.Request.Cookies["mp_v"].Value;
            //List<CartDetails> newCart = CartDetails.GetCartDetails(conGV).Where(obj => ((obj.PType.ToLower() == "case") && (obj.UserId == uid))).ToList();
            //if (newCart.Count > 0)
            //{
            //    x = "Yes";
            //}
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "CheckCartItem", ex.Message);
        }
        return x;
    }

    [WebMethod]
    public List<CartDetails> UpdateCart(string id, string qty)
    {
        List<CartDetails> newCart = new List<CartDetails>();
        try
        {
            CartDetails details = new CartDetails();
            details.Id = Convert.ToInt32(id);
            details.Qty = Convert.ToInt32(qty);
            details.AddedOn = TimeStamps.UTCTime();
            details.AddedIp = CommonModel.IPAddress();
            CartDetails.UpdateCart(details, conGV);
            newCart = CartDetails.GetCartDetails(conGV);
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "UpdateCart", ex.Message);
        }

        return newCart;
    }

    [WebMethod]
    public List<CartDetails> RemoveCart(string id)
    {
        List<CartDetails> newCart = new List<CartDetails>();
        try
        {
            CartDetails.DeleteCart(id, conGV);
            newCart = CartDetails.GetCartDetails(conGV);
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "RemoveCart", ex.Message);
        }

        return newCart;
    }

    [WebMethod]
    public string SubscribeE(string email)
    {
        string sts = "";
        try
        {
            //SqlCommand cmd = new SqlCommand("insert into SubscribeEmail (AddedOn,AddedIp,EmailId) values(@AddedOn,@AddedIp,@EmailId)", conGV);
            //cmd.Parameters.AddWithValue("@AddedOn", SqlDbType.NVarChar).Value = TimeStamps.UTCTime();
            //cmd.Parameters.AddWithValue("@AddedIp", SqlDbType.DateTime).Value = CommonModel.IPAddress();
            //cmd.Parameters.AddWithValue("@EmailId", SqlDbType.Bit).Value = email;
            //conGV.Open();
            //int res = cmd.ExecuteNonQuery();
            //conGV.Close();
            //if (res > 0)
            //{
            //    sts = "Success";
            //}
        }
        catch (Exception ex)
        {

            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "SubscribeE", ex.Message);
        }

        return sts;
    }

    [WebMethod]
    public string AddCoupon(string cCode, string cDate)
    {
        string sts = "";
        try
        {
            decimal price = 0, dis = 0, sameDayShip = 0, shipAmount = 0, pqtys = 0;
            List<CartDetails> carts = CartDetails.GetCartDetails(conGV);
            if (carts.Count > 0)
            {

                for (var i = 0; i < carts.Count; i++)
                {
                    decimal.TryParse(carts[0].ShippingFee, out shipAmount);
                    decimal.TryParse(carts[0].SameDayShippingFee, out sameDayShip);

                    var qty = Convert.ToDecimal(carts[i].Qty);
                    price += (Convert.ToDecimal(carts[i].DiscountPrice) * qty);
                    pqtys += Convert.ToDecimal(carts[i].Qty);
                }


                var coupon = CouponCode.GetAllCoupon(conGV).Where(s => s.CCode == cCode).FirstOrDefault();
                if (coupon != null)
                {
                    if (coupon.ExpiryDate.Date >= TimeStamps.UTCTime().Date)
                    {
                        if (TimeStamps.UTCTime().Date == Convert.ToDateTime(cDate))
                        {
                            shipAmount = sameDayShip;
                        }


                        if (coupon.CType == "Value")
                        {
                            decimal.TryParse(coupon.CValue, out dis);
                            sts = "Success|₹" + ((price - dis) + shipAmount).ToString(".##") + "|₹" + dis.ToString(".##");
                        }
                        else
                        {
                            decimal perV = 0;
                            decimal.TryParse(coupon.CValue, out perV);

                            dis = (price / (decimal)100) * perV;


                            sts = "Success|₹" + ((price - dis) + shipAmount).ToString(".##") + "|₹" + dis.ToString(".##");

                        }
                        //strSubTotal = "€" + price;
                        //strShipping = "€" + shipAmount;
                        //strTotal = "€" + (price + shipAmount);
                        //strDiscount = "€0";
                    }
                    else
                    {
                        sts = "Invalid|₹" + (price + shipAmount).ToString(".##") + "|" + dis.ToString(".##");
                    }
                }
                else
                {
                    sts = "Invalid|₹" + (price + shipAmount).ToString(".##") + "|" + dis.ToString(".##");
                }
            }

        }
        catch (Exception ex)
        {

            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "AddCoupon", ex.Message);
        }

        return sts;
    }

    [WebMethod]
    public string CancelOrder(string id, string reason, string specify)
    {
        string sts = "";
        try
        {
            reason = (reason == "Some other reason") ? specify : reason;
            SqlCommand cmd = new SqlCommand("Update Orders Set OrderStatus=@OrderStatus,CancelReason=@CancelReason,LastUpdatedOn=@LastUpdatedOn,OrderedIP=@AddedIp Where OrderGuid=@id", conGV);
            cmd.Parameters.AddWithValue("@id", SqlDbType.NVarChar).Value = id;
            cmd.Parameters.AddWithValue("@OrderStatus", SqlDbType.NVarChar).Value = "Cancelled";
            cmd.Parameters.AddWithValue("@CancelReason", SqlDbType.NVarChar).Value = reason;
            cmd.Parameters.AddWithValue("@LastUpdatedOn", SqlDbType.NVarChar).Value = TimeStamps.UTCTime();
            cmd.Parameters.AddWithValue("@AddedIp", SqlDbType.DateTime).Value = CommonModel.IPAddress();
            conGV.Open();
            int res = cmd.ExecuteNonQuery();
            conGV.Close();
            if (res > 0)
            {
                SendToUser(id);
                sts = "Success";
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "CancelOrder", ex.Message);
        }

        return sts;
    }

    public void SendToUser(string oGuid)
    {
        try
        {
            string query = "Select o.*, b.FirstName+' '+b.LastName as Name, b.EmailId, b.ContactNo  from Orders as o inner join Buyer as b on b.OrderGuid = o.OrderGuid where o.OrderGuid=@OrderGuid";
            SqlCommand cmd = new SqlCommand(query, conGV);
            cmd.Parameters.AddWithValue("@OrderGuid", SqlDbType.NVarChar).Value = oGuid;
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            if (dt.Rows.Count > 0)
            {


                string pType = Convert.ToString(dt.Rows[0]["PaymentMode"]);
                string pTable = ""; //CommonModel.ProductDetails(oGuid);

                string address = Convert.ToString(dt.Rows[0]["AddressLine1"]) + "<br>" + Convert.ToString(dt.Rows[0]["AddressLine2"]) + "<br>" + Convert.ToString(dt.Rows[0]["City"]) + "," + Convert.ToString(dt.Rows[0]["State"]) + "-" + Convert.ToString(dt.Rows[0]["ZipCode"]) + "<br>T: " + Convert.ToString(dt.Rows[0]["ContactNo"]);

                decimal codCharge = 0;
                string cod = "";
                decimal.TryParse(Convert.ToString(dt.Rows[0]["CODCharges"]), out codCharge);

                if (codCharge > 0)
                {
                    cod = "<tr style='padding-bottom:5px;border-top:1px solid #856869'><th align='left' valign='top' style='float:left;width:46%;color:#856869;font-size:15px;padding:1%;' class='flexibleContainerCell'> COD Charges </th><th align='left' valign='top' style='float:left;width:46%;color:#856869;font-size:15px;text-align:right;padding:1%;' class='flexibleContainerCell'>₹" + Convert.ToString(dt.Rows[0]["CODCharges"]) + "</th></tr>";
                }

                string table = pTable + "<tr style='padding-bottom:5px;border-top:1px solid #856869'><th align='left' valign='top' style='float:left;width:46%;color:#856869;font-size:15px;padding:1%;' class='flexibleContainerCell'> Sub Total </th><th align='left' valign='top' style='float:left;width:46%;color:#856869;font-size:15px;text-align:right;padding:1%;' class='flexibleContainerCell'>₹" + Convert.ToString(dt.Rows[0]["SubTotal"]) + "</th></tr>" +
                    "<tr style='padding-bottom:5px;border-top:1px solid #856869'><th align='left' valign='top' style='float:left;width:46%;color:#856869;font-size:15px;padding:1%;' class='flexibleContainerCell'> Shipping & Handling </th><th align='left' valign='top' style='float:left;width:46%;color:#856869;font-size:15px;text-align:right;padding:1%;' class='flexibleContainerCell'>₹" + Convert.ToString(dt.Rows[0]["Shipping"]) + "</th></tr>" +
                   cod +
                    "<tr style='padding-bottom:5px;border-top:1px solid #856869'><th align='left' valign='top' style='float:left;width:46%;color:#856869;font-size:15px;padding:1%;' class='flexibleContainerCell'> Discount ('" + Convert.ToString(dt.Rows[0]["PromoCode"]) + "') </th><th align='left' valign='top' style='float:left;width:46%;color:#856869;font-size:15px;text-align:right;padding:1%;' class='flexibleContainerCell'>₹" + Convert.ToString(dt.Rows[0]["Discount"]) + "</th></tr>" +
                    "<tr style='padding-bottom:15px;'><br /></tr>" +
                    "<tr style='padding-bottom:5px;border-top:1px solid #856869'><th align='left' valign='top' style='float:left;width:46%;color:#856869;font-size:15px;padding:1%;' class='flexibleContainerCell'>  Grand Total </th><th align='left' valign='top' style='float:left;width:46%;color:#856869;font-size:15px;text-align:right;padding:1%;' class='flexibleContainerCell'>₹" + Convert.ToString(dt.Rows[0]["TotalPrice"]) + "</th></tr>";


                // EmailTemplate.CancellationMail(Convert.ToString(dt.Rows[0]["OrderId"]), table + "", Convert.ToString(dt.Rows[0]["Name"]), Convert.ToString(dt.Rows[0]["EmailId"]), Convert.ToString(dt.Rows[0]["ContactNo"]), pType, address, Convert.ToString(dt.Rows[0]["OrderOn"]));

            }

        }
        catch (Exception ex)
        {

        }
    }

    [WebMethod(EnableSession = true)]
    public List<AutoCompleteSearch> AutoComplete(string type, string para)
    {
        List<AutoCompleteSearch> slp = AutoCompleteSearch.GetSearchedProduct(conGV, para).Where(s => s.category != "Zusatzprodukte" && s.category != "Grußkarten").ToList();
        return slp;
    }


}
