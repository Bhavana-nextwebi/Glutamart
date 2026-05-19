using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class _Default : System.Web.UI.Page
{
    SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
    public string strTop8ResultBLUMENSTRAUß = "", strTop2Blogs = "", strCategory = "", strProducts = "", strTop8ResultInfinity = "", strTop8ResultFlowerBox = "";
    public string strBindTop4SkinWhiteningInjections = "", strHomeBanner = "", strBindTop4SkinWhiteningPills = "", strBindTop4SkinWhiteningCreams = "", strBindTop4SkinWhiteningSoaps = "", strBindTop4Dankeschön = "", strBindTop4Flowerbox = "";
    List<ProductDetails> products = null;
    protected void Page_Load(object sender, EventArgs e)
    {
        BindBanner();
        Bind5CategoryAndProduct();
    }

    public void Bind5CategoryAndProduct()
    {
        try
        {
            var categories = Category.GetAllCategory(conGV).Where(x => x.DisplayHome.ToLower() == "yes").OrderBy(x => x.DisplayOrder);
            int i = 1;
            foreach (var catTabs in categories)
            {
                string url = "/category/" + CommonModel.seourl(catTabs.CategoryName.ToLower());
                strCategory += "<div class='col-md-3'><div class='new-category'><a href='" + url + "'><img src='/" + catTabs.ImageUrl + "' alt='Alternate Text' class='img-responsive'></a><a href='" + url + "'><h4>" + catTabs.CategoryName + "</h4></a></div></div>";
                if (i % 4 == 0)
                {
                    strCategory += "<div class='clearfix'></div>";
                }
                i++;
            }
            //            var categories = Category.GetAllCategory(conGV).Where(x => x.DisplayHome.ToLower() == "yes").Take(5).OrderBy(x => x.DisplayOrder);
            //            foreach (var catTabs in categories)
            //            {
            //                string actClass = "";
            //                if (i == 0)
            //                {
            //                    actClass = "active";
            //                }

            //                strCategory += "<li role='presentation' class='" + actClass + "'><a href='#category" + i + "' aria-controls='bouquets' role='tab' data-toggle='tab'>" + catTabs.CategoryName + "</a></li>";

            //                string xProduct = BindProduct(catTabs.CategoryName);
            //                string url = "/category/" + CommonModel.seourl(catTabs.CategoryName.ToLower());
            //                strProducts += @" <div role='tabpanel' class='tab-pane " + actClass + @"' id='category" + i + @"'>
            //                            <div class='block_content container'>" + xProduct + @"
            //<div class='row'>
            //                                    <div class='col-md-12'>
            //                                        <div class='seperator'></div>
            //                                    </div>
            //                                    <div class='col-md-12 centered-div'>
            //                                        <a href='" + url + @"' class='bg-dark-btn'>View All Products</a>
            //                                    </div>
            //                                </div>
            //                            </div>
            //                        </div>";

            //                i++;
            //            }

        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "Bind5CategoryAndProduct", ex.Message);
        }
    }

    public void BindBanner()
    {
        try
        {
            strHomeBanner = "";
            List<HomeBanner> banners = HomeBanner.GetHomePageBanners(conGV);
            int i = 0;
            foreach (HomeBanner banner in banners)
            {

                strHomeBanner += @"<a href='" + banner.BannerLink + @"' title='" + banner.BannerTitle + @"'>
                <img class='img-responsive' src='/" + banner.BannerImage + @"' title='#caption1' alt='" + banner.BannerTitle + @"'></a>";


                i++;
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetTop5Blogs", ex.Message);
        }
    }

    public string BindProduct(string cat)
    {
        string xProduct = "";
        try
        {
            string conts = "";
            int i = 1;
            products = ProductDetails.GetAllProduct(conGV);
            var products1 = products.Where(s => s.Category.ToLower() == cat.ToLower()).OrderBy(x => x.ProductOrder).Take(4).ToList();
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



                conts += @"<div class='col-lg-3 col-md-3 col-sm-6 col-xs-6 col-sp-12'>
											<div class='product-container'>
												<div class='left-block'>
													<div class='product-image-container'>
														<a class='product_img_link' href='/shop/" + CommonModel.seourl(product.ProductUrl.ToLower()) + @"' title='" + product.ProductName + @"'>
															<img src='/" + product.ThumbImage + @"' alt='" + product.ProductName + @"' class='img-responsive' width='480' height='640'>
														</a>" + taggg + @"
													</div>
												</div>
												<div class='right-block'>
													<div class='product-box'>
														<h5 class='name'>
															<a class='product-name' href='/shop/" + CommonModel.seourl(product.ProductUrl.ToLower()) + @"' title='" + product.ProductName + @"'>
																" + product.ProductName + @"
															</a>
														</h5>
														<div class='content_price'>
															<span class='price product-price'>₹" + dis.ToString("#,##,#0.00") + @"</span>
															    " + disPrice + @"
														</div>
														<div class='product_comments clearfix'> 
<button data-id='" + product.Id + @"' data-pid='" + product.PriceId + @"'  class='exclusive btn button btn-primary btnToCart' ><i class='zmdi zmdi-shopping-cart'></i> View Details</button>
														</div>
													</div>
												</div>
											</div>
										</div>";
                if (i % 4 == 0 || i == products1.Count)
                {
                    xProduct += "<div class='row'>" + conts + "</div>";
                    conts = "";
                }

                i++;

            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "BindTop4Geburtstag", ex.Message);
        }
        return xProduct;
    }

    public void GetTop2Blogs()
    {
        try
        {
            strTop2Blogs = "";
            List<Blogs> blog = Blogs.GetAllBlog(conGV).Take(2).OrderBy(s => s.Id).ToList();
            int i = 0;
            foreach (Blogs pro in blog)
            {
                string url = "/blog/" + CommonModel.seourl(pro.BlogUrl.ToLower());

                string shortDesc = pro.ShortDesc.Length > 200 ? pro.ShortDesc.Substring(0, 200) : pro.ShortDesc;

                if (i == 0)
                {
                    strTop2Blogs += @"<div class='tv-table block'>
                    <div class='tv-tablecell'>
                        <div class='block-html block'>
                            <!--<h4>Flowers for the</h4>-->
                            <h3 class='home-blog-heading'>" + pro.BlogName + @"</h3>
                            <p class='block-htmldes'>" + shortDesc + @"</p>

                            <div class='row'>
                                <div class='col-md-12'>
                                    <a class='bg-btn-style' href='" + url + @"' title='" + pro.BlogName + @"'>Lesen Sie mehr</a>
                                </div>
                            </div>
                        </div>
                    </div>
                    <div class='tv-tablecell box-image'>
                        <div class='banner-item effectbanner'>
                            <a class='image-wrap' href='" + url + @"'>
                                <img class='img-responsive' src='/" + pro.BlogImg + @"' title='" + pro.BlogName + @"' alt='" + pro.BlogName + @"'></a>
                        </div>
                    </div>
                </div>";
                }
                if (i == 1)
                {
                    strTop2Blogs += @"<div class='tv-table block'>
                    <div class='tv-tablecell box-image'>
                        <div class='banner-item effectbanner'>
                            <a class='image-wrap' href='" + url + @"'>
                                <img class='img-responsive' src='/" + pro.BlogImg + @"' title='" + pro.BlogName + @"' alt='" + pro.BlogName + @"'></a>
                        </div>
                    </div>
                    <div class='tv-tablecell'>
                        <div class='block-html block'>
                            <!--<h4>Flowers for the</h4>-->
                            <h3 class='home-blog-heading'>" + pro.BlogName + @"</h3>
                            <p class='block-htmldes'>" + shortDesc + @".</p>
                            <a class='bg-btn-style' href='" + url + @"' title='" + pro.BlogName + @"'>Lesen Sie mehr</a>
                        </div>
                    </div>
                </div>";
                }

                i++;
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetTop5Blogs", ex.Message);
        }
    }

    public void BindTop4SkinWhiteningInjections()
    {
        try
        {
            string conts = "";
            int i = 1;
            var products1 = products.Where(s => s.Category.Contains("Skin Whitening Injections")).Take(4).ToList();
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



                conts += @"<div class='col-lg-3 col-md-3 col-sm-6 col-xs-6 col-sp-12'>
											<div class='product-container'>
												<div class='left-block'>
													<div class='product-image-container'>
														<a class='product_img_link' href='/shop/" + CommonModel.seourl(product.ProductUrl.ToLower()) + @"' title='" + product.ProductName + @"'>
															<img src='/" + product.ThumbImage + @"' alt='" + product.ProductName + @"' class='img-responsive' width='480' height='640'>
														</a>" + taggg + @"
													</div>
												</div>
												<div class='right-block'>
													<div class='product-box'>
														<h5 class='name'>
															<a class='product-name' href='/shop/" + CommonModel.seourl(product.ProductUrl.ToLower()) + @"' title='" + product.ProductName + @"'>
																" + product.ProductName + @"
															</a>
														</h5>
														<div class='content_price'>
															<span class='price product-price'>₹" + dis.ToString("#,##,#0.00") + @"</span>
															    " + disPrice + @"
														</div>
														<div class='product_comments clearfix'> 
<button data-id='" + product.Id + @"' data-pid='" + product.PriceId + @"'  class='exclusive btn button btn-primary btnToCart' ><i class='zmdi zmdi-shopping-cart'></i> View Details</button>
														</div>
													</div>
												</div>
											</div>
										</div>";
                if (i % 4 == 0 || i == products1.Count)
                {
                    strBindTop4SkinWhiteningInjections += "<div class='row'>" + conts + "</div>";
                    conts = "";
                }

                i++;

            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "BindTop4Geburtstag", ex.Message);
        }
    }

    public void BindTop4SkinWhiteningPills()
    {
        try
        {
            string conts = "";
            int i = 1;
            var products2 = products.Where(s => s.Category.Contains("Skin Whitening Pills")).Take(4).ToList();
            foreach (ProductDetails product in products2)
            {
                decimal act = 0;
                decimal dis = 0;
                decimal.TryParse(product.ActualPrice, out act);
                decimal.TryParse(product.DiscountPrice, out dis);

                string taggg = "", disPrice = "";

                decimal per = Math.Round(Convert.ToDecimal(100) - (Convert.ToDecimal(dis) / (Convert.ToDecimal(act) / Convert.ToDecimal(100))));
                if (per > 0)
                {
                    disPrice = "<span class='old-price product-price'>₹" + product.ActualPrice + "</span>";
                    taggg = "<span class='label-sale label'>Sale</span><span class='label-reduction label'>-" + per + "%</span>";
                }
                else
                {
                    taggg = "<span class='label-new label'>New</span>";
                }



                conts += @"<div class='col-lg-3 col-md-3 col-sm-6 col-xs-6 col-sp-12'>
											<div class='product-container'>
												<div class='left-block'>
													<div class='product-image-container'>
														<a class='product_img_link' href='/shop/" + CommonModel.seourl(product.ProductUrl.ToLower()) + @"' title='" + product.ProductName + @"'>
															<img src='/" + product.ThumbImage + @"' alt='" + product.ProductName + @"' class='img-responsive' width='480' height='640'>
														</a>" + taggg + @"
													</div>
												</div>
												<div class='right-block'>
													<div class='product-box'>
														<h5 class='name'>
															<a class='product-name' href='/shop/" + CommonModel.seourl(product.ProductUrl.ToLower()) + @"' title='" + product.ProductName + @"'>
																" + product.ProductName + @"
															</a>
														</h5>
														<div class='content_price'>
															<span class='price product-price'>₹" + product.DiscountPrice + @"</span>
															    " + disPrice + @"
														</div>
														<div class='product_comments clearfix'> 
<button data-id='" + product.Id + @"' data-pid='" + product.PriceId + @"'  class='exclusive btn button btn-primary btnToCart' ><i class='zmdi zmdi-shopping-cart'></i> View Details</button>
														</div>
													</div>
												</div>
											</div>
										</div>";
                if (i % 4 == 0 || i == products2.Count)
                {
                    strBindTop4SkinWhiteningPills += "<div class='row'>" + conts + "</div>";
                    conts = "";
                }

                i++;

            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "BindTop4SkinWhiteningPills ", ex.Message);
        }
    }

    public void BindTop4SkinWhiteningSoaps()
    {
        try
        {
            string conts = "";
            int i = 1;
            var product3 = products.Where(s => s.Category.Contains("Skin Whitening Soaps")).Take(4).ToList();
            foreach (ProductDetails product in product3)
            {
                decimal act = 0;
                decimal dis = 0;
                decimal.TryParse(product.ActualPrice, out act);
                decimal.TryParse(product.DiscountPrice, out dis);

                string taggg = "", disPrice = "";

                decimal per = Math.Round(Convert.ToDecimal(100) - (Convert.ToDecimal(dis) / (Convert.ToDecimal(act) / Convert.ToDecimal(100))));
                if (per > 0)
                {
                    disPrice = "<span class='old-price product-price'>₹" + product.ActualPrice + "</span>";
                    taggg = "<span class='label-sale label'>Sale</span><span class='label-reduction label'>-" + per + "%</span>";
                }
                else
                {
                    taggg = "<span class='label-new label'>New</span>";
                }



                conts += @"<div class='col-lg-3 col-md-3 col-sm-6 col-xs-6 col-sp-12'>
											<div class='product-container'>
												<div class='left-block'>
													<div class='product-image-container'>
														<a class='product_img_link' href='/shop/" + CommonModel.seourl(product.ProductUrl.ToLower()) + @"' title='" + product.ProductName + @"'>
															<img src='/" + product.ThumbImage + @"' alt='" + product.ProductName + @"' class='img-responsive' width='480' height='640'>
														</a>" + taggg + @"
													</div>
												</div>
												<div class='right-block'>
													<div class='product-box'>
														<h5 class='name'>
															<a class='product-name' href='/shop/" + CommonModel.seourl(product.ProductUrl.ToLower()) + @"' title='" + product.ProductName + @"'>
																" + product.ProductName + @"
															</a>
														</h5>
														<div class='content_price'>
															<span class='price product-price'>₹" + product.DiscountPrice + @"</span>
															    " + disPrice + @"
														</div>
														<div class='product_comments clearfix'> 
<button data-id='" + product.Id + @"' data-pid='" + product.PriceId + @"'  class='exclusive btn button btn-primary btnToCart' ><i class='zmdi zmdi-shopping-cart'></i> View Details</button>
														</div>
													</div>
												</div>
											</div>
										</div>";
                if (i % 4 == 0 || i == product3.Count)
                {
                    strBindTop4SkinWhiteningSoaps += "<div class='row'>" + conts + "</div>";
                    conts = "";
                }

                i++;

            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "BindTop4SkinWhiteningSoaps", ex.Message);
        }
    }

    public void BindTop4SkinWhiteningCreams()
    {
        try
        {
            string conts = "";
            int i = 1;
            var product3 = products.Where(s => s.Category.Contains("Skin Whitening Creams")).Take(4).ToList();
            foreach (ProductDetails product in product3)
            {
                decimal act = 0;
                decimal dis = 0;
                decimal.TryParse(product.ActualPrice, out act);
                decimal.TryParse(product.DiscountPrice, out dis);

                string taggg = "", disPrice = "";

                decimal per = Math.Round(Convert.ToDecimal(100) - (Convert.ToDecimal(dis) / (Convert.ToDecimal(act) / Convert.ToDecimal(100))));
                if (per > 0)
                {
                    disPrice = "<span class='old-price product-price'>₹" + product.ActualPrice + "</span>";
                    taggg = "<span class='label-sale label'>Sale</span><span class='label-reduction label'>-" + per + "%</span>";
                }
                else
                {
                    taggg = "<span class='label-new label'>New</span>";
                }



                conts += @"<div class='col-lg-3 col-md-3 col-sm-6 col-xs-6 col-sp-12'>
											<div class='product-container'>
												<div class='left-block'>
													<div class='product-image-container'>
														<a class='product_img_link' href='/shop/" + CommonModel.seourl(product.ProductUrl.ToLower()) + @"' title='" + product.ProductName + @"'>
															<img src='/" + product.ThumbImage + @"' alt='" + product.ProductName + @"' class='img-responsive' width='480' height='640'>
														</a>" + taggg + @"
													</div>
												</div>
												<div class='right-block'>
													<div class='product-box'>
														<h5 class='name'>
															<a class='product-name' href='/shop/" + CommonModel.seourl(product.ProductUrl.ToLower()) + @"' title='" + product.ProductName + @"'>
																" + product.ProductName + @"
															</a>
														</h5>
														<div class='content_price'>
															<span class='price product-price'>₹" + product.DiscountPrice + @"</span>
															    " + disPrice + @"
														</div>
														<div class='product_comments clearfix'> 
<button data-id='" + product.Id + @"' data-pid='" + product.PriceId + @"'  class='exclusive btn button btn-primary btnToCart' ><i class='zmdi zmdi-shopping-cart'></i> View Details</button>
														</div>
													</div>
												</div>
											</div>
										</div>";
                if (i % 4 == 0 || i == product3.Count)
                {
                    strBindTop4SkinWhiteningCreams += "<div class='row'>" + conts + "</div>";
                    conts = "";
                }

                i++;

            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "BindTop4Liebe", ex.Message);
        }
    }

    public void BindTop4Dankeschön()
    {
        try
        {
            string conts = "";
            int i = 1;
            var product3 = products.Where(s => s.Tags.Contains("Dankeschön")).Take(4).ToList();
            foreach (ProductDetails product in product3)
            {
                decimal act = 0;
                decimal dis = 0;
                decimal.TryParse(product.ActualPrice, out act);
                decimal.TryParse(product.DiscountPrice, out dis);

                string taggg = "", disPrice = "";

                decimal per = Math.Round(Convert.ToDecimal(100) - (Convert.ToDecimal(dis) / (Convert.ToDecimal(act) / Convert.ToDecimal(100))));
                if (per > 0)
                {
                    disPrice = "<span class='old-price product-price'>₹" + product.ActualPrice + "</span>";
                    taggg = "<span class='label-sale label'>Sale</span><span class='label-reduction label'>-" + per + "%</span>";
                }
                else
                {
                    taggg = "<span class='label-new label'>New</span>";
                }



                conts += @"<div class='col-lg-3 col-md-3 col-sm-6 col-xs-6 col-sp-12'>
											<div class='product-container'>
												<div class='left-block'>
													<div class='product-image-container'>
														<a class='product_img_link' href='/shop/" + CommonModel.seourl(product.ProductUrl.ToLower()) + @"' title='" + product.ProductName + @"'>
															<img src='/" + product.ThumbImage + @"' alt='" + product.ProductName + @"' class='img-responsive' width='480' height='640'>
														</a>" + taggg + @"
													</div>
												</div>
												<div class='right-block'>
													<div class='product-box'>
														<h5 class='name'>
															<a class='product-name' href='/shop/" + CommonModel.seourl(product.ProductUrl.ToLower()) + @"' title='" + product.ProductName + @"'>
																" + product.ProductName + @"
															</a>
														</h5>
														<div class='content_price'>
															<span class='price product-price'>₹" + product.DiscountPrice + @"</span>
															    " + disPrice + @"
														</div>
														<div class='product_comments clearfix'> 
<button data-id='" + product.Id + @"' data-pid='" + product.PriceId + @"'  class='exclusive btn button btn-primary btnToCart' ><i class='zmdi zmdi-shopping-cart'></i> View Details</button>
														</div>
													</div>
												</div>
											</div>
										</div>";
                if (i % 4 == 0 || i == product3.Count)
                {
                    strBindTop4Dankeschön += "<div class='row'>" + conts + "</div>";
                    conts = "";
                }

                i++;

            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "BindTop4Dankeschön", ex.Message);
        }
    }

    public void BindTop4Flowerbox()
    {
        try
        {
            string conts = "";
            int i = 1;
            var product3 = products.Where(s => s.Tags.Contains("Flowerbox")).Take(4).ToList();
            foreach (ProductDetails product in product3)
            {
                decimal act = 0;
                decimal dis = 0;
                decimal.TryParse(product.ActualPrice, out act);
                decimal.TryParse(product.DiscountPrice, out dis);

                string taggg = "", disPrice = "";

                decimal per = Math.Round(Convert.ToDecimal(100) - (Convert.ToDecimal(dis) / (Convert.ToDecimal(act) / Convert.ToDecimal(100))));
                if (per > 0)
                {
                    disPrice = "<span class='old-price product-price'>₹" + product.ActualPrice + "</span>";
                    taggg = "<span class='label-sale label'>Sale</span><span class='label-reduction label'>-" + per + "%</span>";
                }
                else
                {
                    taggg = "<span class='label-new label'>New</span>";
                }



                conts += @"<div class='col-lg-3 col-md-3 col-sm-6 col-xs-6 col-sp-12'>
											<div class='product-container'>
												<div class='left-block'>
													<div class='product-image-container'>
														<a class='product_img_link' href='/shop/" + CommonModel.seourl(product.ProductUrl.ToLower()) + @"' title='" + product.ProductName + @"'>
															<img src='/" + product.ThumbImage + @"' alt='" + product.ProductName + @"' class='img-responsive' width='480' height='640'>
														</a>" + taggg + @"
													</div>
												</div>
												<div class='right-block'>
													<div class='product-box'>
														<h5 class='name'>
															<a class='product-name' href='/shop/" + CommonModel.seourl(product.ProductUrl.ToLower()) + @"' title='" + product.ProductName + @"'>
																" + product.ProductName + @"
															</a>
														</h5>
														<div class='content_price'>
															<span class='price product-price'>₹" + product.DiscountPrice + @"</span>
															    " + disPrice + @"
														</div>
														<div class='product_comments clearfix'> 
<button data-id='" + product.Id + @"' data-pid='" + product.PriceId + @"'  class='exclusive btn button btn-primary btnToCart' ><i class='zmdi zmdi-shopping-cart'></i> View Details</button>
														</div>
													</div>
												</div>
											</div>
										</div>";
                if (i % 4 == 0 || i == product3.Count)
                {
                    strBindTop4Flowerbox += "<div class='row'>" + conts + "</div>";
                    conts = "";
                }

                i++;

            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "BindTop4Flowerbox", ex.Message);
        }
    }

    protected void btnSubscribe_Click(object sender, EventArgs e)
    {
        lblStatus.Visible = true;

        try
        {
            EmailSubscribe email = new EmailSubscribe();
            email.Email = txtEmail.Text;
            email.AddedOn = TimeStamps.UTCTime();
            email.Status = "Subscribed";
            int x = EmailSubscribe.InsertEmailSubscribe(conGV, email);
            if (x > 0)
            {
                txtEmail.Text = "";
                txtEmail.Focus();
                lblStatus.Text = "Thanks for subscribing to our news letter.";
                lblStatus.Attributes.Add("class", "alert alert-success");
            }
            else
            {
                lblStatus.Text = "There is a problem. Please try again after some time.";
                lblStatus.Attributes.Add("class", "alert alert-danger");
            }
        }
        catch (Exception ex)
        {
            lblStatus.Text = "There is a problem. Please try again after some time.";
            lblStatus.Attributes.Add("class", "alert alert-danger");
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "BindTop8FlowerBox", ex.Message);
        }
    }
}