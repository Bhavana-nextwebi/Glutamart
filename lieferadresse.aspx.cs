using Ingenico.Connect.Sdk;
using Ingenico.Connect.Sdk.Domain.Definitions;
using Ingenico.Connect.Sdk.Domain.Hostedcheckout;
using Ingenico.Connect.Sdk.Domain.Hostedcheckout.Definitions;
using Ingenico.Connect.Sdk.Domain.Payment.Definitions;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class lieferadresse : System.Web.UI.Page
{
    SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
    public string strSubTotal = "", strTotal = "", strDiscount = "", strShipping = "", strCarts = "", strChkoutDate = "", strChkoutDay = "";
    protected void Page_Load(object sender, EventArgs e)
    {
        btnSubmit.Attributes.Add("onclick", " this.disabled = 'true';this.value='Please Wait...'; " + ClientScript.GetPostBackEventReference(btnSubmit, null) + ";");

        if (!IsPostBack)
        {
            if (Request.Cookies["tr_i"] != null)
            {
                GetUserDetails();
            }
        }
        BindCart();
    }

    public void BindCart()
    {
        try
        {
            string cCode = "";
            List<CartDetails> carts = CartDetails.GetCartDetails(conGV);
            DateTime chkDate = TimeStamps.UTCTime();
            if (carts.Count > 0)
            {
                string uid = HttpContext.Current.Request.Cookies["tr_i"] != null ? HttpContext.Current.Request.Cookies["tr_i"].Value : HttpContext.Current.Request.Cookies["tr_v"].Value;
                var chkDetails = CartDetails.GetCheckoutDetails(conGV, uid);
                if (chkDetails != null)
                {
                    chkDate = chkDetails.EstDelDate;
                    strChkoutDate = chkDetails.EstDelDate.ToString("dd.MM.yyyy");
                    strChkoutDay = chkDetails.EstDelDate.Date.DayOfWeek.ToString();
                    cCode = chkDetails.CouponCode;
                }
                string listings = "";
                decimal price = 0, sameDayShip = 0, shipAmount = 0, pqtys = 0, shpAmt = 0;

                //to check each zipcode shipping price
                if (txtZip2.Text != "")
                {
                    List<ZipCode> zips = ZipCode.GetZipCode(conGV, txtZip2.Text.Trim());
                    if (zips.Count > 0)
                    {
                        decimal.TryParse(zips[0].ShippingCharge, out shpAmt);
                    }
                }


                for (var i = 0; i < carts.Count; i++)
                {
                    decimal.TryParse(carts[0].ShippingFee, out shipAmount);
                    decimal.TryParse(carts[0].SameDayShippingFee, out sameDayShip);

                    if (chkDate.Date == TimeStamps.UTCTime().Date)
                    {
                        shipAmount = sameDayShip;
                    }

                    var qty = Convert.ToDecimal(carts[i].Qty);
                    price += (Convert.ToDecimal(carts[i].DiscountPrice) * qty);
                    pqtys += Convert.ToDecimal(carts[i].Qty);


                    listings += "<div class='single-product'>";
                    listings += "<div class='row'>";
                    listings += "<div class='col-md-3'>";
                    listings += "<img src='/" + carts[i].ProductImage + "' class='img-responsive' />";
                    listings += "</div>";
                    listings += "<div class='col-md-9'>";
                    listings += "<h5>" + carts[i].ProductName + "</h5>";
                    listings += "<p>₹" + carts[i].DiscountPrice + "</p>";
                    listings += "<p>Qty - " + carts[i].Qty + "</p>";
                    listings += "</div>";
                    listings += "</div>";
                    listings += "</div>";

                }
                decimal dis = 0;
                if (cCode != "")
                {
                    var coupon = CouponCode.GetAllCoupon(conGV).Where(s => s.CCode == cCode).FirstOrDefault();
                    if (coupon != null)
                    {
                        if (coupon.ExpiryDate.Date >= TimeStamps.UTCTime().Date)
                        {
                            if (coupon.CType == "Value")
                            {
                                decimal.TryParse(coupon.CValue, out dis);
                            }
                            else
                            {
                                decimal perV = 0;
                                decimal.TryParse(coupon.CValue, out perV);
                                dis = (price / (decimal)100) * perV;

                            }
                        }
                    }
                }

                strCarts = listings;



                decimal sh = shpAmt < shipAmount ? shipAmount : shpAmt;
                strSubTotal = "₹" + price;
                strShipping = "₹" + sh;
                strTotal = "₹" + ((price - dis) + sh).ToString(".##");
                strDiscount = "₹" + dis.ToString(".##");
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

    public void GetUserDetails()
    {
        try
        {
            List<UserDetails> details = UserDetails.GetLoggedUser(conGV, Request.Cookies["tr_i"].Value);
            if (details.Count > 0)
            {
                txtEmail.Text = details[0].EmailId;
                List<UserAddress> addresses = details[0].Address;
                if (addresses.Count > 0)
                {
                    txtAddress1.Text = txtAddress11.Text = addresses[0].AddressLine1;
                    txtAddress2.Text = txtAddress22.Text = addresses[0].AddressLine2;
                    txtCity1.Text = txtCity2.Text = addresses[0].City;
                    txtCompany1.Text = txtCompany2.Text = addresses[0].Company;
                    txtFName1.Text = txtFName2.Text = addresses[0].FirstName;
                    txtLName1.Text = txtLName2.Text = addresses[0].LastName;
                    txtMobile1.Text = txtMobile2.Text = addresses[0].Mobile;
                    //txtSup1.Text = txtSup2.Text = addresses[0].AddlInfo;
                    txtZip1.Text = txtZip2.Text = addresses[0].Zip;
                    ddlCountry1.SelectedIndex = ddlCountry2.SelectedIndex = addresses[0].Country == "" ? 0 : ddlCountry1.Items.IndexOf(ddlCountry1.Items.FindByText(addresses[0].Country));
                }
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetUserDetails", ex.Message);
        }
    }

    public async void CreateOrderAsync(string amount, string orderGuid, string oid)
    {
        try
        {
            using (Client client = UserCheckout.GetClient())
            {

                HostedCheckoutSpecificInput hostedCheckoutSpecificInput = new HostedCheckoutSpecificInput();
                hostedCheckoutSpecificInput.Locale = "nl_NL";
                hostedCheckoutSpecificInput.Variant = "100";
                hostedCheckoutSpecificInput.ReturnUrl = ConfigurationManager.AppSettings["domain"] + "/payment-status.aspx?oGuid=" + orderGuid;

                AmountOfMoney amountOfMoney = new AmountOfMoney();
                amountOfMoney.Amount = (long)(Convert.ToDecimal(amount) * 100);
                amountOfMoney.CurrencyCode = "EUR";

                Address billingAddress = new Address();
                billingAddress.CountryCode = "NL";

                Customer customer = new Customer();
                customer.BillingAddress = billingAddress;
                customer.MerchantCustomerId = oid;

                Order order = new Order();
                order.AmountOfMoney = amountOfMoney;
                order.Customer = customer;


                CreateHostedCheckoutRequest body = new CreateHostedCheckoutRequest();
                body.HostedCheckoutSpecificInput = hostedCheckoutSpecificInput;
                body.Order = order;

                CreateHostedCheckoutResponse response = await client.Merchant(ConfigurationManager.AppSettings["MerchantId"]).Hostedcheckouts().Create(body);

                Response.Redirect("https://payment." + response.PartialRedirectUrl);
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "CreateOrderAsync", ex.Message);
        }
    }

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        lblStatus.Visible = true;
        try
        {
            if (Page.IsValid)
            {
                //AppSettings app = AppSettings.GetAppSettings(conGV);
                List<ZipCode> zip1 = ZipCode.GetAllZipCode(conGV, txtZip2.Text.Trim());

                if (zip1.Count > 0)
                {
                    decimal shpAmt = 0;
                    decimal.TryParse(zip1[0].ShippingCharge, out shpAmt);


                    decimal price = 0, sameDayShip = 0, shipAmount = 0, codLimit = 0, codCharge = 0;
                    List<CartDetails> cart = CartDetails.GetCartDetails(conGV);

                    if (cart.Count > 0)
                    {


                        string oid = UserCheckout.GetOMax(conGV);
                        string rMax = UserCheckout.GetRMax(conGV);
                        string oGuid = Guid.NewGuid().ToString();
                        string uid = HttpContext.Current.Request.Cookies["tr_i"] != null ? HttpContext.Current.Request.Cookies["tr_i"].Value : HttpContext.Current.Request.Cookies["tr_v"].Value;
                        string bType = HttpContext.Current.Request.Cookies["tr_i"] != null ? "Customer" : "Guest";
                        string payType = "Payment Gateway";

                        string ipAddress = CommonModel.IPAddress();
                        DateTime orderedOn = TimeStamps.UTCTime();



                        decimal taxAmount = 0;

                        //order items table
                        foreach (CartDetails cd in cart)
                        {

                            shipAmount = cd.ShippingFee == "" ? 0 : Convert.ToDecimal(cd.ShippingFee);
                            sameDayShip = cd.SameDayShippingFee == "" ? 0 : Convert.ToDecimal(cd.SameDayShippingFee);


                            decimal p1 = Convert.ToDecimal(cd.DiscountPrice == "" ? "0" : cd.DiscountPrice);
                            decimal qty = Convert.ToDecimal(cd.Qty);
                            price += (p1 * qty);
                            decimal taxPercent = 0;
                            decimal.TryParse(cd.TaxGroup, out taxPercent);
                            taxPercent = taxPercent == 0 ? (decimal)1.07 : ((taxPercent + (decimal)100) / (decimal)100);
                            decimal tax = ((p1 * qty) - ((p1 * qty) / Convert.ToDecimal(taxPercent)));
                            taxAmount = (tax + taxAmount);


                            CheckoutItems items = new CheckoutItems();
                            items.OrderGuid = oGuid;
                            items.AddedOn = orderedOn;
                            items.ItemId = cd.PriceId.ToString();
                            items.ProductId = cd.ProductId.ToString();
                            items.ProductName = cd.ProductName;
                            items.Price = cd.DiscountPrice;
                            items.TaxGroup = cd.TaxGroup;
                            items.Size = cd.ProductSize;
                            items.SizeDesc = cd.SizeDesc;
                            items.Price = cd.DiscountPrice;
                            items.Qty = cd.Qty.ToString();
                            UserCheckout.InsertCheckOutItem(conGV, items);

                        }

                        DateTime delDate = orderedOn.AddDays(1);
                        string grText = "", cCode = "";
                        var checkDetails = CartDetails.GetCheckoutDetails(conGV, uid);
                        if (checkDetails != null)
                        {
                            delDate = checkDetails.EstDelDate;
                            grText = checkDetails.GreetingCardText;
                            cCode = checkDetails.CouponCode;
                        }

                        codCharge = 0;

                        if (delDate.Date == TimeStamps.UTCTime().Date)
                        {
                            shipAmount = sameDayShip;
                        }

                        // decimal dis = txtCoupon.Text == "" ? 0 : ApplyCouponCode();
                        decimal ship = shpAmt < shipAmount ? shipAmount : shpAmt;
                        decimal dis = 0;


                        if (cCode != "")
                        {
                            var coupon = CouponCode.GetAllCoupon(conGV).Where(s => s.CCode == cCode).FirstOrDefault();
                            if (coupon != null)
                            {
                                if (coupon.ExpiryDate.Date >= TimeStamps.UTCTime().Date)
                                {

                                    if (coupon.CType == "Value")
                                    {
                                        decimal.TryParse(coupon.CValue, out dis);
                                    }
                                    else
                                    {
                                        decimal perV = 0;
                                        decimal.TryParse(coupon.CValue, out perV);
                                        dis = (price / (decimal)100) * perV;
                                    }
                                }
                            }
                            else
                            {
                                cCode = "";
                            }
                        }
                        else
                        {
                            cCode = "";
                        }
                        decimal finalPrice = ((price + ship + codCharge) - dis);

                        decimal subWithoutTax = (finalPrice - taxAmount);



                        if (finalPrice > 0)
                        {   //buyer table
                            UserBillingAddress bill = new UserBillingAddress();
                            bill.AddedDateTime = orderedOn;
                            bill.AddlInfo = "";
                            bill.Address1 = txtAddress11.Text;
                            bill.Address2 = txtAddress22.Text;
                            bill.City = txtCity2.Text;
                            bill.Company = txtCompany2.Text;
                            bill.Country = ddlCountry2.SelectedIndex > 0 ? ddlCountry1.SelectedItem.Text : "";
                            bill.FirstName = txtFName2.Text;
                            bill.LastName = txtLName2.Text;
                            bill.Landline = "";
                            bill.Mobile = txtMobile2.Text;
                            bill.OrderGuid = oGuid;
                            bill.UserGuid = uid;
                            bill.VATNo = "";
                            bill.Zip = txtZip2.Text;
                            bill.OtherInfo = "";
                            bill.EmailId = txtEmail.Text;
                            UserCheckout.InsertBillingAddress(conGV, bill);

                            UserDeliveryAddress delA = new UserDeliveryAddress();
                            delA.AddedDateTime = orderedOn;
                            delA.AddlInfo = "";
                            delA.Address1 = txtAddress1.Text;
                            delA.Address2 = txtAddress2.Text;
                            delA.City = txtCity1.Text;
                            delA.Company = txtCompany1.Text;
                            delA.Country = ddlCountry1.SelectedIndex > 0 ? ddlCountry1.SelectedItem.Text : "";
                            delA.FirstName = txtFName1.Text;
                            delA.LastName = txtLName1.Text;
                            delA.Landline = "";
                            delA.Mobile = txtMobile1.Text;
                            delA.OrderGuid = oGuid;
                            delA.UserGuid = uid;
                            delA.VATNo = "";
                            delA.Zip = txtZip1.Text;
                            UserCheckout.InsertDeliveryAddress(conGV, delA);


                            //Order table 
                            Orders od = new Orders();
                            od.CODCharges = codCharge.ToString(".##");
                            od.Discount = dis.ToString(".##");
                            od.LastUpdatedOn = orderedOn;
                            od.OrderedIP = ipAddress;
                            od.OrderGuid = oGuid;
                            od.OrderId = "TRO" + oid;

                            od.EstDelDate = delDate;
                            od.GreetingText = grText;

                            od.OrderMax = oid;
                            od.OrderOn = orderedOn;
                            od.OrderStatus = payType.ToLower() == "cod" ? "In Process" : "Initiated";
                            od.OtherInfo = "";
                            od.PaymentId = "";
                            od.PaymentMode = payType;
                            od.PaymentStatus = "Initiated";
                            od.PromoCode = cCode;
                            od.ReceiptNo = payType.ToLower() == "cod" ? "TRT" + rMax : "";
                            od.RMax = payType.ToLower() == "cod" ? rMax : "";
                            od.Shipping = ship.ToString(".##");
                            od.ShippingType = "";
                            od.SubTotal = price.ToString(".##");
                            od.SubTotalWithoutTax = subWithoutTax.ToString(".##");
                            od.Tax = taxAmount.ToString(".##");
                            od.TotalPrice = finalPrice.ToString(".##");
                            od.UserGuid = uid;
                            od.UserType = bType;
                            int ord = UserCheckout.CreateUserOrder(conGV, od);
                            if (ord > 0)
                            {
                                CreateOrderAsync(finalPrice.ToString(".##"), oGuid, "TRO" + oid);
                                //UserCheckout.SendToUser(conGV, oGuid);
                                //if (payType.ToLower() == "cod")
                                //{
                                //    Response.Redirect("cod-success.aspx?order=RGO" + oid);
                                //}
                                //else
                                //{
                                //    Response.Redirect("pay-now.aspx?order=" + oGuid);
                                //}
                            }
                        }
                    }
                }
                else
                {
                    lblStatus.Text = "Lieferung für diese Postleitzahl nicht möglich";
                    lblStatus.Attributes.Add("class", "alert alert-danger");
                }
            }
        }
        catch (Exception ex)
        {

            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "btnSubmit_Click", ex.Message);
        }
    }

    protected void txtZip1_TextChanged(object sender, EventArgs e)
    {
        lblStatus.Visible = true;
        try
        {
            List<ZipCode> zip = ZipCode.GetAllZipCode(conGV, txtZip1.Text.Trim());
            if (zip.Count > 0)
            {

            }
            else
            {
                lblStatus.Text = "Lieferung für diese Postleitzahl nicht möglich";
                lblStatus.Attributes.Add("class", "alert alert-danger");
            }
        }
        catch (Exception ex)
        {

            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "txtZip1_TextChanged", ex.Message);
        }
    }
}