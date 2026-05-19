using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class product_detail : System.Web.UI.Page
{
    SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
    public string strProduct = "", strCategoryName = "", strCatUrl = "", strProductName = "", strItemNo = "", strStatus = "", strStock = "", strDurability = "", strForm = "", strColor = "", strShortDesc = "", strFullDesc = "", strGalleryImage = "";
    public string strDeliveryTime = "", strPrices = "", strFaqs = "", strItemNo1 = "", strPImage = "", strActualPrice = "", strDiscount = "", strDiscountPrice = "", strAddToCart = "", strBigImage = "", strId = "", strTop5Result = "", strReviews = "";

    protected void Page_Load(object sender, EventArgs e)
    {
        
        btnSubmit.Attributes.Add("onclick", " this.disabled = 'true';this.value='Please Wait...'; " + ClientScript.GetPostBackEventReference(btnSubmit, null) + ";");

        strProduct = CommonModel.urlval(Convert.ToString(RouteData.Values["ProductName"]));
        BindProductDetails();
        BindTopProducts();
        //BindRelatedProductDetails();
        UserReview();
    }
    public void BindProductDetails()
    {
        try
        {
            List<ProductDetails> categories = ProductDetails.GetProduct(conGV, strProduct);
            if (categories.Count > 0)
            {
                strId = categories[0].Id.ToString();
                Page.Title = categories[0].PageTitle;
                Page.MetaKeywords = categories[0].MetaKeys;
                Page.MetaDescription = categories[0].MetaDesc;
                strProductName = categories[0].ProductName;
                strCategoryName = categories[0].Category;
                strCatUrl = categories[0].Category.Replace(" ", "-").ToLower();
                strItemNo1 = "MAGPOC" + categories[0].Id.ToString();
                strItemNo = categories[0].ItemNo == "" ? "" : "<p id='product_reference'><label>Artikel-Nr. : </label><span class='editable'>" + categories[0].ItemNo + "</span></p>";
                strStatus = categories[0].PStatus == "" ? "" : "<p id='product_reference1'><label>Zustand : </label><span class='editable'>" + categories[0].PStatus + "</span></p>";
                strStock = categories[0].Stock == "No" ? "<p id='availability_statut'><label>Available : </label><span class='label label-danger'>Out of stock</span></p>" : "<p id='availability_statut'><label>Available: </label><span class='label label-success'>In stock</span></p>";
                strForm = categories[0].ProductForm == "" ? "" : "<p><label>Form : </label><span class='editable'>" + categories[0].ProductForm + "</span></p>";
                strDurability = categories[0].Durability == "" ? "" : "<p><label>Haltbarkeit : </label><span class='editable'>" + categories[0].Durability + "</span></p>";
                strDeliveryTime = categories[0].DeliveryTime == "" ? "" : "<p><label>Delivery time : </label><span class='editable'>" + categories[0].DeliveryTime + "</span></p>";
                strColor = categories[0].ColorName == "" ? "" : "<p><label>Farbe : </label><span class='editable'>" + categories[0].ColorName.Replace("|", "-").TrimEnd('-') + "</span></p>";
                strShortDesc = categories[0].ShortDesc;
                strFullDesc = categories[0].FullDesc;
                strAddToCart = categories[0].Stock == "No" ? "" : "<button data-id=" + categories[0].Id + " id='add_to_cart' class='exclusive btn button btn-primary buttonDownload' data-toggle='modal' data-target='#myModal' title='Quick Enquiry'>Quick Enquiry</button>";
                Faqs(Convert.ToString(categories[0].Id));
                List<ProductImages> images = ProductDetails.GetAllProductImage(conGV, categories[0].Id.ToString());
                int imgRow = 0;
                foreach (ProductImages pi in images)
                {
                    string fNl = imgRow == 0 ? "first" : imgRow == images.Count - 1 ? "last" : "";
                    strPImage = "https://www.glutamart.in/" + images[0].BigImage;
                    strBigImage = "<img src='/" + images[0].BigImage + "' alt='" + categories[0].ProductName + "' class='img-responsive' width='470' height='627'>";
                    strGalleryImage += @"<li class='" + fNl + "'><img src='/" + pi.BigImage + "' alt='" + categories[0].ProductName + "' class='img-responsive' width='102' height='136'></li>";
                    imgRow++;
                }

                List<ProductPrices> prices = ProductDetails.GetAllProductPrices(conGV, categories[0].Id.ToString());
                int prRow = 0;
                foreach (ProductPrices pr in prices)
                {
                    decimal act = 0;
                    decimal dis = 0;
                    if (prRow == 0)
                    {
                        decimal.TryParse(prices[0].ActualPrice, out act);
                        decimal.TryParse(prices[0].DiscountPrice, out dis);
                        strActualPrice = prRow == 0 ? act > 0 ? "₹" + act.ToString("#,##,#0.00") : "" : "";
                        strDiscountPrice = prRow == 0 ? dis > 0 ? "₹" + dis.ToString("#,##,#0.00") : "" : "";
                        strDiscount = prRow == 0 ? dis > 0 ? "" + dis.ToString("#,##,#0.00") : "" : "";
                    }

                    decimal.TryParse(pr.ActualPrice, out act);
                    decimal.TryParse(pr.DiscountPrice, out dis);

                    strPrices += @"<option act-price='" + act.ToString("#,##,#0.00") + "' dis-price='" + dis.ToString("#,##,#0.00") + "'  value='" + pr.Id + "'>" + pr.ProductSize + " " + pr.SizeDesc + "</option>";
                    prRow++;
                }
                if (prices.Count == 0)
                {
                    strDiscountPrice = "Contact Us for Price";
                }
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "BindProductDetails", ex.Message);
        }
    }


    public void BindTopProducts()
    {
        List<ProductDetails> products = TopProducts.GetTopProducts();
        foreach (ProductDetails pro in products)
        {
            var product = ProductDetails.GetProduct(conGV, pro.Id.ToString()).FirstOrDefault();
            decimal act = 0;
            decimal dis = 0;
            decimal.TryParse(product.ActualPrice, out act);
            decimal.TryParse(product.DiscountPrice, out dis);

            string taggg = "", disPrice = "";

            decimal per = dis != 0 ? Math.Round(Convert.ToDecimal(100) - (Convert.ToDecimal(dis) / (Convert.ToDecimal(act) / Convert.ToDecimal(100)))) : 0;
            if (per > 0)
            {
                disPrice = "<span class='old-price product-price'>₹" + act.ToString("#,##,#0.00") + "</span>";
                taggg = "<span class='label-sale label'>Sale</span><span class='label-reduction label'>-" + per + "%</span>";
            }
            else
            {
                taggg = "<span class='label-new label'>New</span>";
            }


            string disshow = "";
            if (dis == 0)
            {
                disPrice = "";
                disshow = "<span class='price product-price'>ContactUs</span>";
            }
            else
            {
                disshow = "<span class='price product-price'>₹" + dis.ToString("#,##,#0.00") + @"</span>";
            }

            strTop5Result += @"<div class='item'>
                                <div class='product-container'>
                                    <div class='left-block'>
                                        <div class='product-image-container'>
                                            <a class='product_img_link' href='/shop/" + CommonModel.seourl(product.ProductUrl.ToLower()) + @"' title='" + product.ProductName + @"'>
                                                <img src='/" + product.ThumbImage + @"' alt='" + product.ProductName + @"' class='img-responsive image-effect' width='480' height='640'>
                                            </a>
                                            " + taggg + @"
                                        </div>

                                    </div>
                                    <div class='right-block'>
                                        <div class='product-box'>
                                            <h5 class='name'>
                                                <a class='product-name' href='/shop/" + CommonModel.seourl(product.ProductUrl.ToLower()) + @"' title='" + product.ProductName + @"'>" + product.ProductName + @"
                                                </a>
                                            </h5>
                                            <div class='content_price'>
                                                " + disshow + @"
                                                " + disPrice + @"
                                            </div>
                                            <div class='product_comments clearfix'>
                                                <button data-id='" + product.Id + @"' data-pid='" + product.PriceId + @"'  class='exclusive btn button btn-primary btnToCart' >In den Warenkorb legen</button>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>";
        }

    }

    public void BindRelatedProductDetails()
    {
        try
        {
            List<ProductDetails> products = ProductDetails.GetAllProduct(conGV).Where(s => s.Id != Convert.ToInt32(strId)).Take(5).ToList();
            foreach (ProductDetails product in products)
            {
                decimal act = 0;
                decimal dis = 0;
                decimal.TryParse(product.ActualPrice, out act);
                decimal.TryParse(product.DiscountPrice, out dis);

                string taggg = "", disPrice = "";

                decimal per = dis!=0? Math.Round(Convert.ToDecimal(100) - (Convert.ToDecimal(dis) / (Convert.ToDecimal(act) / Convert.ToDecimal(100)))):0;
                if (per > 0)
                {
                    disPrice = "<span class='old-price product-price'>₹" + act.ToString("#,##,#0.00") + "</span>";
                    taggg = "<span class='label-sale label'>Sale</span><span class='label-reduction label'>-" + per + "%</span>";
                }
                else
                {
                    taggg = "<span class='label-new label'>New</span>";
                }


                string disshow = "";
                if (dis == 0)
                {
                    disPrice = "";
                    disshow = "<span class='price product-price'>ContactUs</span>";
                }
                else
                {
                    disshow = "<span class='price product-price'>₹" + dis.ToString("#,##,#0.00") + @"</span>";
                }

                strTop5Result += @"<div class='item'>
                                <div class='product-container'>
                                    <div class='left-block'>
                                        <div class='product-image-container'>
                                            <a class='product_img_link' href='/shop/" + CommonModel.seourl(product.ProductUrl.ToLower()) + @"' title='" + product.ProductName + @"'>
                                                <img src='/" + product.ThumbImage + @"' alt='" + product.ProductName + @"' class='img-responsive image-effect' width='480' height='640'>
                                            </a>
                                            " + taggg + @"
                                        </div>

                                    </div>
                                    <div class='right-block'>
                                        <div class='product-box'>
                                            <h5 class='name'>
                                                <a class='product-name' href='/shop/" + CommonModel.seourl(product.ProductUrl.ToLower()) + @"' title='" + product.ProductName + @"'>" + product.ProductName + @"
                                                </a>
                                            </h5>
                                            <div class='content_price'>
                                                "+disshow+@"
                                                " + disPrice + @"
                                            </div>
                                            <div class='product_comments clearfix'>
                                                <button data-id='" + product.Id + @"' data-pid='" + product.PriceId + @"'  class='exclusive btn button btn-primary btnToCart' >In den Warenkorb legen</button>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>";
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "BindProductDetails", ex.Message);
        }
    }

    public void UserReview()
    {
        try
        {
            List<Reviews> reviews = Reviews.BindAllRiview(conGV).Where(s => s.ProductId == strId).OrderByDescending(s => s.Id).ToList();

            for (int i = 0; i < reviews.Count; i++)
            {

                string stars = "<div class='star'></div><div class='star'></div><div class='star '></div><div class='star'></div><div class='star'></div>";
                switch (reviews[i].Ratings)
                {
                    case 1:
                        stars = "<div class='star star_on'></div><div class='star'></div><div class='star '></div><div class='star'></div><div class='star'></div>";
                        break;
                    case 2:
                        stars = "<div class='star star_on'></div><div class='star star_on'></div><div class='star '></div><div class='star'></div><div class='star'></div>";
                        break;
                    case 3:
                        stars = "<div class='star star_on'></div><div class='star star_on'></div><div class='star star_on'></div><div class='star'></div><div class='star'></div>";
                        break;
                    case 4:
                        stars = "<div class='star star_on'></div><div class='star star_on'></div><div class='star star_on'></div><div class='star star_on'></div><div class='star '></div>";
                        break;
                    case 5:
                        stars = "<div class='star star_on'></div><div class='star star_on'></div><div class='star star_on'></div><div class='star star_on'></div><div class='star star_on'></div>";
                        break;
                }

                strReviews += @"<div class='comments-list'>
                                            <div class='media comments'>
                                                <div class='pull-left'>
                                                    <p class='avatar'>
                                                        <img src='img/default/avatar/avatar1.jpg' alt='' width='70' height='70'>
                                                    </p>
                                                    <div class='star_content'>
                                                        " + stars + @"
                                                    </div>
                                                    <p class='author'>" + reviews[i].UserName + @"</p>
                                                </div>
                                                <div class='media-body'>
                                                    <p class='comment-datetime'>" + (reviews[i].AddedOn).ToString("MMMM dd, yyyy") + @"</p>
                                                    <div class='comment-desc'>" + reviews[i].Comments + @". </div>
                                                </div>
                                            </div>
                                        </div>";
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "UserReview", ex.Message);
        }
    }

    public void Faqs(string id)
    {
        string stri = "";
        try
        {
            List<FAQ> reviews = FAQ.BindAllFaqs(conGV, id).Where(s => s.Pid == id).OrderByDescending(s => s.Id).ToList();
            if (reviews.Count > 0)
            {
                int j = 1;
                for (int i = 0; i < reviews.Count; i++)
                {
                    stri = i == 0 ? "in" : "";

                    strFaqs += @"<div class='panel panel-default'>
      <div class='panel-heading' role='tab' id='heading" + reviews[i].Id + @"'>
        <h4 class='panel-title'>
        <a role='button' data-toggle='collapse' style='display:block;text-align:start;' data-parent='#accordion' href='#collapse" + reviews[i].Id + @"' aria-expanded='true' aria-controls='collapseOne'>
          <b>Q</b> : " + reviews[i].Question + @"
        </a>
      </h4>
      </div>
      <div id='collapse" + reviews[i].Id + @"' style='text-align:start;' class='panel-collapse collapse " + stri + @"' role='tabpanel' aria-labelledby='heading" + reviews[i].Id + @"'>
        <div class='panel-body'>
          <p><b>A</b> : " + reviews[i].Answer + @"</p>
        </div>
      </div>
    </div>";

                    j++;
                }
            }
            else
            {
                strFaqs = "<p style='text-align:center'><b>Faqs are not Available For This Product...!!!!</b></p>";
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "UserReview", ex.Message);
        }
    }

    //protected void btnReview_Click(object sender, EventArgs e)
    //{
    //    lblStatus.Visible = true;
    //    try
    //    {
    //        if (Page.IsValid)
    //        {
    //            if (Request.Cookies["mp_i"] != null)
    //            {
    //                Reviews reviews = new Reviews();
    //                reviews.ProductId = strId;
    //                reviews.ProductName = strProductName;
    //                reviews.UserGuid = Request.Cookies["mp_i"].Value;
    //                reviews.Ratings = rating.CurrentRating;
    //                reviews.Comments = comment.Text;
    //                int ecec = Reviews.WriteReview(conGV, reviews);
    //                if (ecec > 0)
    //                {
    //                    lblStatus.Text = "Danke dir. Ihre Bewertung wurde erfolgreich veröffentlicht.";
    //                    lblStatus.Attributes.Add("class", "alert alert-success");
    //                }
    //                else
    //                {
    //                    lblStatus.Text = "Es gibt ein Problem. Bitte versuchen Sie es nach einiger Zeit.";
    //                    lblStatus.Attributes.Add("class", "alert alert-danger");
    //                }
    //            }
    //            else
    //            {
    //                Response.Redirect("/login.aspx");
    //            }
    //        }
    //    }
    //    catch (Exception ex)
    //    {
    //        lblStatus.Text = "Es gibt ein Problem. Bitte versuchen Sie es nach einiger Zeit.";
    //        lblStatus.Attributes.Add("class", "alert alert-danger");
    //        ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "btnReview_Click", ex.Message);
    //    }
    //}

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        try
        {
            lblStat.Visible = true;
            if (Page.IsValid)
            {
                DateTime date = TimeStamps.UTCTime();
                string path = HttpContext.Current.Request.Url.AbsolutePath;
                Emails.ContactRequest(txtName.Text, txtEmail.Text, txtNum.Text, txtMessg.Text, strProductName, path);
                
                    SqlCommand cmd1 = new SqlCommand("Insert into ProdEnq (name_,email,number,messg,url_,prod,AddedOn) values (@name_,@email,@number,@messg,@url_,@prod,@AddedOn)", conGV);
                    cmd1.Parameters.AddWithValue("@name_", SqlDbType.VarChar).Value = txtName.Text;
                    cmd1.Parameters.AddWithValue("@email", SqlDbType.VarChar).Value = txtEmail.Text ==""?"NA":txtEmail.Text;
                    cmd1.Parameters.AddWithValue("@number", SqlDbType.VarChar).Value = txtNum.Text;
                    cmd1.Parameters.AddWithValue("@messg", SqlDbType.VarChar).Value = txtMessg.Text == "" ? "NA" : txtMessg.Text;
                    cmd1.Parameters.AddWithValue("@url_", SqlDbType.VarChar).Value = path;
                    cmd1.Parameters.AddWithValue("@prod", SqlDbType.VarChar).Value = strProductName;
                    cmd1.Parameters.AddWithValue("@AddedOn", SqlDbType.VarChar).Value = date;
                    conGV.Open();
                    int exec = cmd1.ExecuteNonQuery();
                    conGV.Close();
                    if (exec > 0)
                    {
                    //ScriptManager.RegisterStartupScript(this, this.GetType(), "Message", "alert('Dear "+txtName.Text+" your responce is recorded successfully, we will reach you with in a 24 hour's Thankyou..!!! ');window.location='" + Request.RawUrl + "';", true);
                    lblStat.Text = "Dear " + txtName.Text + ", your enquiry submitted successfully.";
                    lblStat.Attributes.Add("class", "alert alert-success");
                    txtName.Text = txtEmail.Text = txtNum.Text = txtMessg.Text = "";
                    
                }
                    else
                    {
                    //ScriptManager.RegisterStartupScript(this, this.GetType(), "Message", "alert('There is some problem please try after sometime..!!! ');window.location='" + Request.RawUrl + "';", true);
                    lblStat.Text = "There is some problem please try again after sometime.";
                    lblStat.Attributes.Add("class", "alert alert-danger");
                }
            }
            //else
            //{
            //    ScriptManager.RegisterStartupScript(this, this.GetType(), "Message", "alert('Please fill all the details properly..!!! ');", true);

            //}
        }
        catch(Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "btnSubmit_Click", ex.Message);

        }
    }
}