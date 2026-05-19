using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class checkout : System.Web.UI.Page
{
    SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
    public string strSubTotal = "", strTotal = "", strShipping = "", strCarts = "", strDiscount = "";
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
                                            <img src='/" + carts[i].ProductImage + @"' class='img-responsive' />
                                        </div>
                                        <div class='col-md-9'>
                                            <h4>" + carts[i].ProductName + @"</h4>
                                            <p><b>₹" + carts[i].DiscountPrice + @"</b> " + cutPrice + @"</p>
                                        </div> 
                                    </div>
                                </div>";

                }
                strCarts = listings;
                lblCoupon.Text = "";
                decimal dis = 0;
                if (txtCoupon.Text.Trim() != "")
                {
                    var coupon = CouponCode.GetAllCoupon(conGV).Where(s => s.CCode == txtCoupon.Text.Trim()).FirstOrDefault();
                    if (coupon != null)
                    {
                        if (coupon.ExpiryDate.Date >= TimeStamps.UTCTime().Date)
                        {
                            if (coupon.CType == "Value")
                            {
                                decimal.TryParse(coupon.CValue, out dis);
                                lblCoupon.Text = "Coupon added successfully";
                                lblCoupon.ForeColor = System.Drawing.Color.Green;
                            }
                            else
                            {
                                decimal perV = 0;
                                decimal.TryParse(coupon.CValue, out perV);
                                dis = (price / (decimal)100) * perV;
                                lblCoupon.Text = "Coupon added successfully";
                                lblCoupon.ForeColor = System.Drawing.Color.Green;
                            }
                        }
                        else
                        {
                            lblCoupon.Text = "Invalid coupon code.";
                            lblCoupon.ForeColor = System.Drawing.Color.Red;
                        }
                    }
                    else
                    {
                        lblCoupon.Text = "Invalid coupon code.";
                        lblCoupon.ForeColor = System.Drawing.Color.Red;
                    }

                }

                decimal sh = price > 10000 ? 0 : shipAmount;
                strSubTotal = "₹" + Math.Round(price);
                strShipping = "₹" + sh;
                strDiscount = "₹" + Math.Round(dis);
                strTotal = "₹" + Math.Round((price + sh) - dis);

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
                    txtAddress1.Text = addresses[0].AddressLine1;
                    txtAddress2.Text = addresses[0].AddressLine2;
                    txtCity1.Text = addresses[0].City;
                    //txtCompany1.Text = txtCompany2.Text = addresses[0].Company;
                    txtFName1.Text = addresses[0].FirstName;
                    txtLName1.Text = addresses[0].LastName;
                    txtMobile1.Text = addresses[0].Mobile;
                    txtSup1.Text = addresses[0].AddlInfo;
                    txtZip1.Text = addresses[0].Zip;
                    //ddlCountry1.SelectedIndex = ddlCountry2.SelectedIndex = addresses[0].Country == "" ? 0 : ddlCountry1.Items.IndexOf(ddlCountry1.Items.FindByText(addresses[0].Country));
                }
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetUserDetails", ex.Message);
        }
    }

    protected bool StockCheck()
    {
        bool stock = true;
        try
        {
            int flag = 1;
            List<CartDetails> carts = CartDetails.GetCartDetails(conGV);
            if (carts.Count > 0)
            {
                foreach (var cart in carts)
                {
                    var product = ProductDetails.GetProduct(conGV, cart.ProductId.ToString()).FirstOrDefault();
                    if (product != null)
                    {
                        decimal qty = 0;
                        string sto = product.Stock;
                        decimal.TryParse(product.Durability, out qty);
                        if (qty < 1 || sto.ToLower() == "no")
                        {
                            flag = 0;
                        }
                    }

                }

                if (flag == 0)
                {
                    stock = false;
                }

            }

        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetUserDetails", ex.Message);
        }
        return stock;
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

                //if (zip1.Count > 0)
                //{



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
                        decimal ship = price > 10000 ? 0 : shipAmount;
                        decimal dis = 0;
                        if (txtCoupon.Text.Trim() != "")
                        {
                            var coupon = CouponCode.GetAllCoupon(conGV).Where(s => s.CCode == txtCoupon.Text.Trim()).FirstOrDefault();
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

                        decimal finalPrice = ((price + ship + codCharge) - dis);

                        //decimal taxAmount = (finalPrice - (finalPrice / Convert.ToDecimal(.7)));


                        decimal subWithoutTax = (finalPrice - taxAmount);
                        if (finalPrice > 0)
                        {   //buyer table
                            UserBillingAddress bill = new UserBillingAddress();
                            bill.AddedDateTime = orderedOn;
                            bill.AddlInfo = txtSup1.Text;
                            bill.Address1 = txtAddress1.Text;
                            bill.Address2 = txtAddress2.Text;
                            bill.City = txtCity1.Text;
                            bill.Company = txtState1.Text;
                            bill.Country = "India";
                            bill.FirstName = txtFName1.Text;
                            bill.LastName = txtLName1.Text;
                            bill.Landline = "";
                            bill.Mobile = txtMobile1.Text;
                            bill.OrderGuid = oGuid;
                            bill.UserGuid = uid;
                            bill.VATNo = "";
                            bill.Zip = txtZip1.Text;
                            bill.OtherInfo = "";
                            bill.EmailId = txtEmail.Text;
                            UserCheckout.InsertBillingAddress(conGV, bill);

                            UserDeliveryAddress delA = new UserDeliveryAddress();
                            delA.AddedDateTime = orderedOn;
                            delA.AddlInfo = txtSup1.Text;
                            delA.Address1 = txtAddress1.Text;
                            delA.Address2 = txtAddress2.Text;
                            delA.City = txtCity1.Text;
                            delA.Company = txtState1.Text;
                            delA.Country = "India";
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
                            od.CODCharges = Math.Round(codCharge).ToString(".##");
                            od.Discount = Math.Round(dis).ToString(".##");
                            od.LastUpdatedOn = orderedOn;
                            od.OrderedIP = ipAddress;
                            od.OrderGuid = oGuid;
                            od.OrderId = "MPO" + oid;
                            od.OrderMax = oid;
                            od.OrderOn = orderedOn;
                            od.OrderStatus = payType.ToLower() == "cod" ? "In Process" : "Initiated";
                            od.OtherInfo = "";
                            od.PaymentId = "";
                            od.PaymentMode = payType;
                            od.PaymentStatus = "Initiated";
                            od.PromoCode = "";
                            od.ReceiptNo = payType.ToLower() == "cod" ? "MPR" + rMax : "";
                            od.RMax = payType.ToLower() == "cod" ? rMax : "";
                            od.Shipping = Math.Round(ship).ToString(".##");
                            od.ShippingType = "";
                            od.SubTotal = Math.Round(price).ToString(".##");
                            od.SubTotalWithoutTax = Math.Round(subWithoutTax).ToString(".##");
                            od.Tax = Math.Round(taxAmount).ToString(".##");
                            od.TotalPrice = Math.Round(finalPrice).ToString(".##");
                            od.UserGuid = uid;
                            od.UserType = bType;
                            int ord = UserCheckout.CreateUserOrder(conGV, od);
                            if (ord > 0)
                            {
                                bool stock = true;//StockCheck();
                                if (stock == true)
                                {
                                    if (payType.ToLower() == "cod")
                                    {
                                        UserCheckout.SendToUser(conGV, oGuid);
                                        Response.Redirect("cod-success.aspx?order=RGO" + oid);
                                    }
                                    else
                                    {
                                        Response.Redirect("pay-now.aspx?order=" + oGuid);
                                    }
                                }
                                else
                                {

                                    lblStatus.Text = "Stock not available";
                                    lblStatus.Attributes.Add("class", "alert alert-danger");
                                }
                            }
                        }

                    }
                //}
                //else
                //{
                //    lblStatus.Text = "Delivery not possible for this zipcode";
                //    lblStatus.Attributes.Add("class", "alert alert-danger");
                //}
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
            //List<ZipCode> zip = ZipCode.GetAllZipCode(conGV, txtZip1.Text.Trim());
            //if (zip.Count > 0)
            //{

            //}
            //else
            //{
            //    lblStatus.Text = "Delivery not possible for this zipcode";
            //    lblStatus.Attributes.Add("class", "alert alert-danger");
            //}
        }
        catch (Exception ex)
        {

            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "txtZip1_TextChanged", ex.Message);
        }
    }


}