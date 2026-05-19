using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class auschecken : System.Web.UI.Page
{
    SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
    List<ProductDetails> products = null;
    public string strZusatzprodukte = "", strToday="", strRelCategory = "", strGiftItem = "";
    protected void Page_Load(object sender, EventArgs e)
    { 
        if(!IsPostBack)
        {
            DateTime dts = TimeStamps.UTCTime();

            if (dts.DayOfWeek == DayOfWeek.Sunday)
            {
                  strToday = dts.AddDays(1).ToString("MM/dd/yyyy");
            }
            else
            {
                if (dts.Hour >= 15)
                {
                    strToday = dts.AddDays(1).ToString("MM/dd/yyyy");
                }
                else
                {
                    strToday = dts.ToString("MM/dd/yyyy");
                }
            }
        }
        products = ProductDetails.GetAllProduct(conGV).Where(s => s.Category == "Grußkarten" || s.Category == "Zusatzprodukte").ToList();
        GetRelatedProductTags();
        BindZusatzprodukte();
        BindGiftItems();
    }

    public void GetRelatedProductTags()
    {
        try
        {
            List<CartDetails> cart = CartDetails.GetCartDetails(conGV);
            if (cart.Count > 0)
            {
                var prod = products.Where(s => s.Id == cart[0].ProductId).FirstOrDefault();
                strRelCategory = prod != null ? prod.Tags == null ? "" : prod.Tags : "";
            }
            else
            {
                Response.Redirect("/");
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetRelatedProductTags", ex.Message);
        }

    }

    public void BindZusatzprodukte()
    {
        try
        {
            string conts = "";
            int i = 1;

            foreach (string tag in strRelCategory.Split('|'))
            {
                var products1 = products.Where(s => s.Tags.Contains(tag) && s.Category == "Zusatzprodukte").Take(3).ToList();
                foreach (ProductDetails product in products1)
                {
                    decimal act = 0;
                    decimal dis = 0;
                    decimal.TryParse(product.ActualPrice, out act);
                    decimal.TryParse(product.DiscountPrice, out dis);

                    string taggg = "", disPrice = "";

                    decimal per = Math.Round(Convert.ToDecimal(100) - (Convert.ToDecimal(dis) / (Convert.ToDecimal(act) / Convert.ToDecimal(100))));
                    if (per > 0)
                    {
                        disPrice = "<span class='old-price product-price'>₹" + act.ToString("#,##,#0.00") + "</span>";
                        taggg = "<span class='label-sale label'>Sale</span><span class='label-reduction label'>-" + per + "%</span>";
                    }
                    else
                    {
                        taggg = "<span class='label-new label'>New</span>";
                    }



                    strZusatzprodukte += @"<div class='type_block_product col-sp-12 col-xs-6 col-sm-4 col-md-4 col-lg-4'>
                                    <div class='product-container'>
                                        <div class='left-block'>
                                            <div class='product-image-container'>
                                                <a class='product_img_link' title='Blumengruß'>
                                                    <img src='/" + product.ThumbImage + @"' alt='Blumengruß' class='img-responsive image-no-effect' width='480' height='640'>
                                                </a>
                                            </div>
                                        </div>
                                        <div class='right-block'>
                                            <div class='product-box'>
                                                <h5 class='name'><a class='product-name' title='" + product.ProductName + @"'>" + product.ProductName + @"</a></h5>
                                                <div class='content_price'><span class='price product-price'>₹" + dis.ToString("#,##,#0.00") + @"</span></div>
                                                <div class='product-detail'>
                                                    <p class='delivery-time'>" + product.ProductForm + @".</p>
                                                </div>
                                                <div><a class='exclusive btn button btn-primary btnToCart OCart' data-id='" + product.Id + @"' data-pid='" + product.PriceId + @"'><i class='fa fa-plus'></i> Add</a></div>
                                            </div>
                                        </div>
                                    </div>
                                </div>";
                    //if (i % 3 == 0 || i == products1.Count)
                    //{
                    //    strZusatzprodukte += "<div class='row'>" + conts + "</div>";
                    //    conts = "";
                    //}

                    i++;

                }
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "BindTop4Geburtstag", ex.Message);
        }
    }

    public void BindGiftItems()
    {
        try
        {
            string conts = "";
            int i = 1;
            foreach (string tag in strRelCategory.Split('|'))
            {
                var products1 = products.Where(s => s.Tags.Contains(tag) && s.Category == "Grußkarten").Take(3).ToList();
                foreach (ProductDetails product in products1)
                {
                    decimal act = 0;
                    decimal dis = 0;
                    decimal.TryParse(product.ActualPrice, out act);
                    decimal.TryParse(product.DiscountPrice, out dis);

                    string taggg = "", disPrice = "";

                    decimal per = Math.Round(Convert.ToDecimal(100) - (Convert.ToDecimal(dis) / (Convert.ToDecimal(act) / Convert.ToDecimal(100))));
                    if (per > 0)
                    {
                        disPrice = "<span class='old-price product-price'>₹" + act.ToString("#,##,#0.00") + "</span>";
                        taggg = "<span class='label-sale label'>Sale</span><span class='label-reduction label'>-" + per + "%</span>";
                    }
                    else
                    {
                        taggg = "<span class='label-new label'>New</span>";
                    }

                    strGiftItem += @"<div class='type_block_product col-sp-12 col-xs-6 col-sm-4 col-md-4 col-lg-4'>
                                    <div class='product-container'>
                                        <div class='left-block'>
                                            <div class='product-image-container'>
                                                <a class='product_img_link' title='Blumengruß'>
                                                    <img src='/" + product.ThumbImage + @"' alt='Blumengruß' class='img-responsive image-no-effect' width='480' height='640'>
                                                </a>
                                            </div>
                                        </div>
                                        <div class='right-block'>
                                            <div class='product-box'>
                                                <h5 class='name'><a class='product-name' title='" + product.ProductName + @"'>" + product.ProductName + @"</a></h5>
                                                <div class='content_price'><span class='price product-price'>₹" + dis.ToString("#,##,#0.00") + @"</span></div>
                                                <div class='product-detail'>
                                                    <p class='delivery-time'>" + product.ProductForm + @".</p>
                                                </div>
                                                <div><a class='exclusive btn button btn-primary btnToCart OCart' data-id='" + product.Id + @"' data-pid='" + product.PriceId + @"'><i class='fa fa-plus'></i> Add</a></div>
                                            </div>
                                        </div>
                                    </div>
                                </div>";

                    //if (i % 3 == 0 || i == products1.Count)
                    //{
                    //    strGiftItem += "<div class='row'>" + conts + "</div>";
                    //    conts = "";
                    //}

                    i++;

                }
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "BindTop4Geburtstag", ex.Message);
        }
    }





    protected void btnFurther_Click(object sender, EventArgs e)
    {
        try
        {
            if (txtDate.Text != "")
            {
                DateTime chkDay = Convert.ToDateTime(txtDate.Text);
             
                if (chkDay.Date == TimeStamps.UTCTime().Date)
                {
                    DateTime dts = TimeStamps.UTCTime();
                    if (dts.Hour >= 15)
                    { 
                        return;
                    } 
                } 




                string uid = HttpContext.Current.Request.Cookies["mp_i"] != null ? HttpContext.Current.Request.Cookies["mp_i"].Value : HttpContext.Current.Request.Cookies["mp_v"].Value;
                CheckoutDetails details = new CheckoutDetails();
                details.UserGuid = uid;
                details.GreetingCardText = txtGrretingText.Text;
                details.CouponCode = txtCoupon.Text;
                details.EstDelDate = txtDate.Text == "" ? TimeStamps.UTCTime().AddDays(1) : Convert.ToDateTime(txtDate.Text);
                details.GreetingCardText = txtGrretingText.Text;
                details.AddedOn = TimeStamps.UTCTime();
                int exec = CartDetails.AddCheckoutDetails(conGV, details);
                if (exec > 0)
                    Response.Redirect("lieferadresse.aspx");
            }
        }
        catch (Exception ex)
        { 
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "btnFurther_Click", ex.Message);
        }
    }
}