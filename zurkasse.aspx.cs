using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Ingenico.Connect.Sdk;
using Ingenico.Connect.Sdk.Domain.Definitions;
using Ingenico.Connect.Sdk.Domain.Hostedcheckout;
using Ingenico.Connect.Sdk.Domain.Hostedcheckout.Definitions;
using Ingenico.Connect.Sdk.Domain.Payment.Definitions;

public partial class zurkasse : System.Web.UI.Page
{
    SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
    public string strSubTotal = "", strTotal = "", strShipping = "", strCarts = "";
    protected void Page_Load(object sender, EventArgs e)
    {
        btnSubmit.Attributes.Add("onclick", " this.disabled = 'true';this.value='Please Wait...'; " + ClientScript.GetPostBackEventReference(btnSubmit, null) + ";");
        
        if (!IsPostBack)
        {
            if (Request.Cookies["mp_i"] != null)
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
            List<CartDetails> carts = CartDetails.GetCartDetails(conGV);
            if (carts.Count > 0)
            {
                string listings = "";
                decimal price = 0, minShip = 0, shipAmount = 0, pqtys = 0, shpAmt = 0;

                //to check each zipcode shipping price
                if (txtZip1.Text != "")
                {
                    List<ZipCode> zips = ZipCode.GetZipCode(conGV, txtZip1.Text.Trim());
                    if (zips.Count > 0)
                    {
                        decimal.TryParse(zips[0].ShippingCharge, out shpAmt);
                    }
                }


                for (var i = 0; i < carts.Count; i++)
                {
                    decimal.TryParse(carts[0].ShippingFee, out shipAmount);

                    var qty = Convert.ToDecimal(carts[i].Qty);
                    price += (Convert.ToDecimal(carts[i].DiscountPrice) * qty);
                    pqtys += Convert.ToDecimal(carts[i].Qty);
                    listings += "<tr class='cart_table_item'>";
                    listings += "<td class='product-thumbnail text-center'>";
                    listings += "<a href='/shop/" + carts[i].ProductUrl + "'>";
                    listings += "<img width='80' height='107' alt='' class='img-responsive' src='/" + carts[i].ProductImage + "'>";
                    listings += "</a>";
                    listings += "</td>";
                    listings += "<td class='product-name'>";
                    listings += "<a href='/shop/" + carts[i].ProductUrl + "'>" + carts[i].ProductName + "</a>";
                    listings += "<p><span>Artikelposition :</span> " + carts[i].ItemNo + "</p>";
                    listings += "<p><span>Size</span> : " + carts[i].ProductSize + "</p>";
                    listings += "</td>";
                    listings += "<td class='product-price text-right'>";
                    listings += "<span class='amount'>€" + carts[i].DiscountPrice + "</span>";
                    listings += "</td>";
                    listings += "<td class='product-quantity text-center'>";
                    listings += "<div class='quantity'>";
                    listings += carts[i].Qty;
                    listings += "</div>";
                    listings += "</td>";
                    listings += "<td class='product-subtotal text-right'>";
                    listings += "<span class='amount'>€" + (Convert.ToDecimal(carts[i].DiscountPrice) * qty) + "</span>";
                    listings += "</td>";
                    listings += "</tr>";

                }
                strCarts = listings;

                decimal sh = shpAmt == 0 ? shipAmount : shpAmt;
                strSubTotal = "€" + price;
                strShipping = "€" + sh;
                strTotal = "€" + (price + sh);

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
            List<UserDetails> details = UserDetails.GetLoggedUser(conGV, Request.Cookies["mp_i"].Value);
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
                    txtSup1.Text = txtSup2.Text = addresses[0].AddlInfo;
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

    public async void CreateOrderAsync(long amount, string orderGuid, string oid)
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
                amountOfMoney.Amount = amount;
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
                List<ZipCode> zip1 = ZipCode.GetAllZipCode(conGV, txtZip1.Text.Trim());

                if (zip1.Count > 0)
                {
                    decimal shpAmt = 0;
                    decimal.TryParse(zip1[0].ShippingCharge, out shpAmt);


                    decimal price = 0, shipMin = 0, shipAmount = 0, codLimit = 0, codCharge = 0;
                    List<CartDetails> cart = CartDetails.GetCartDetails(conGV);

                    if (cart.Count > 0)
                    {
                        string oid = UserCheckout.GetOMax(conGV);
                        string rMax = UserCheckout.GetRMax(conGV);
                        string oGuid = Guid.NewGuid().ToString();
                        string uid = HttpContext.Current.Request.Cookies["mp_i"] != null ? HttpContext.Current.Request.Cookies["mp_i"].Value : HttpContext.Current.Request.Cookies["mp_v"].Value;
                        string bType = HttpContext.Current.Request.Cookies["mp_i"] != null ? "Customer" : "Guest";
                        string payType = "Payment Gateway";

                        string ipAddress = CommonModel.IPAddress();
                        DateTime orderedOn = TimeStamps.UTCTime();



                        decimal taxAmount = 0;

                        //order items table
                        foreach (CartDetails cd in cart)
                        {
                            shipMin = 0;
                            shipAmount = cd.ShippingFee == "" ? 0 : Convert.ToDecimal(cd.ShippingFee);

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



                        codCharge = 0;

                        // decimal dis = txtCoupon.Text == "" ? 0 : ApplyCouponCode();
                        decimal ship = shpAmt == 0 ? shipAmount : shpAmt;
                        decimal dis = 0;
                        decimal finalPrice = ((price + ship + codCharge) - dis);

                        //decimal taxAmount = (finalPrice - (finalPrice / Convert.ToDecimal(.7)));


                        decimal subWithoutTax = (finalPrice - taxAmount);
                        if (finalPrice > 0)
                        {   //buyer table
                            UserBillingAddress bill = new UserBillingAddress();
                            bill.AddedDateTime = orderedOn;
                            bill.AddlInfo = txtSup2.Text;
                            bill.Address1 = txtAddress11.Text;
                            bill.Address2 = txtAddress22.Text;
                            bill.City = txtCity2.Text;
                            bill.Company = txtCompany2.Text;
                            bill.Country = ddlCountry2.SelectedIndex > 0 ? ddlCountry1.SelectedItem.Text : "";
                            bill.FirstName = txtFName2.Text;
                            bill.LastName = txtLName2.Text;
                            bill.Landline = txtLandline2.Text;
                            bill.Mobile = txtMobile2.Text;
                            bill.OrderGuid = oGuid;
                            bill.UserGuid = uid;
                            bill.VATNo = txtVat2.Text;
                            bill.Zip = txtZip2.Text;
                            bill.OtherInfo = txtOtherInfo.Text;
                            bill.EmailId = txtEmail.Text;
                            UserCheckout.InsertBillingAddress(conGV, bill);

                            UserDeliveryAddress delA = new UserDeliveryAddress();
                            delA.AddedDateTime = orderedOn;
                            delA.AddlInfo = txtSup1.Text;
                            delA.Address1 = txtAddress1.Text;
                            delA.Address2 = txtAddress2.Text;
                            delA.City = txtCity1.Text;
                            delA.Company = txtCompany1.Text;
                            delA.Country = ddlCountry1.SelectedIndex > 0 ? ddlCountry1.SelectedItem.Text : "";
                            delA.FirstName = txtFName1.Text;
                            delA.LastName = txtLName1.Text;
                            delA.Landline = txtLandline1.Text;
                            delA.Mobile = txtMobile1.Text;
                            delA.OrderGuid = oGuid;
                            delA.UserGuid = uid;
                            delA.VATNo = txtVat1.Text;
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
                            od.OrderMax = oid;
                            od.OrderOn = orderedOn;
                            od.OrderStatus = payType.ToLower() == "cod" ? "In Process" : "Initiated";
                            od.OtherInfo = txtOtherInfo.Text;
                            od.PaymentId = "";
                            od.PaymentMode = payType;
                            od.PaymentStatus = "Initiated";
                            od.PromoCode = "";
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
                                CreateOrderAsync((long)finalPrice, oGuid, "TRO" + oid);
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

    //protected void txtZip2_TextChanged(object sender, EventArgs e)
    //{
    //    lblStatus.Visible = true;
    //    try
    //    {
    //        List<ZipCode> zip = ZipCode.GetAllZipCode(conGV, txtZip2.Text.Trim());
    //        if (zip.Count > 0)
    //        {

    //        }
    //        else
    //        {
    //            lblStatus.Text = "Es gibt ein Problem. Bitte versuchen Sie es nach einiger Zeit.";
    //            lblStatus.Attributes.Add("class", "alert alert-danger");
    //        }
    //    }
    //    catch (Exception ex)
    //    {
    //        lblStatus.Text = "Es gibt ein Problem. Bitte versuchen Sie es nach einiger Zeit.";
    //        lblStatus.Attributes.Add("class", "alert alert-danger");
    //        ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "txtZip1_TextChanged", ex.Message);
    //    }
    //}
}