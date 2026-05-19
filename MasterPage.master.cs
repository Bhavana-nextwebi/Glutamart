using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class MasterPage : System.Web.UI.MasterPage
{
    SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ToString());
    public string strUserName = "", strLink1 = "", strLink2 = "", strLink3 = "";
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Request.Cookies["mp_i"] == null)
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
        Get3Category();
        BindTags();
        //<li><a href='#' title='Bouquets 1'>Blumengruß „Dornröschen“</a></li>
    }

    public void BindTags()
    {
        try
        {
            List<TagMaster> tags = TagMaster.GetAllTags(conGV).OrderBy(x => x.DisplayOrder).ToList();
            foreach (TagMaster tag in tags)
            {

                strLink2 += @"<li>
                                    <a href='/brand/" + CommonModel.seourl(tag.TagName.ToLower()) + @"' title='" + tag.TagName + @"'>" + tag.TagName + @"
                                    </a>
                                </li>";

            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "BindTags", ex.Message);
        }
    }

    public void Get3Category()
    {
        try
        {
            var cats = Category.GetAllCategory(conGV).OrderBy(x => x.DisplayOrder).ToList();
            foreach (Category cat in cats)
            {

                string url = "/category/" + CommonModel.seourl(cat.CategoryName.ToLower());
                strLink1 += "<li><a href='" + url + "' title='" + cat.CategoryName + "'>" + cat.CategoryName + "</a></li>";

            }

            //var products = ProductDetails.GetAllProduct(conGV);
            //var products1 = products.Where(s => s.Category == "BLUMENSTRAUß" && s.Featured == "Yes").Take(3).ToList();
            //foreach (ProductDetails product in products1)
            //{
            //    string url = "/shop/" + CommonModel.seourl(product.ProductUrl.ToLower());
            //    strLink1 += "<li><a href='" + url + "' title='" + product.ProductName + "'>" + product.ProductName + "</a></li>";
            //}
            //var products2 = products.Where(s => s.Category == "INFINITY COLLECTION" && s.Featured == "Yes").Take(3).ToList();
            //foreach (ProductDetails product in products2)
            //{
            //    string url = "/shop/" + CommonModel.seourl(product.ProductUrl.ToLower());
            //    strLink2 += "<li><a href='" + url + "' title='" + product.ProductName + "'>" + product.ProductName + "</a></li>";
            //}

            //var product3 = products.Where(s => s.Category == "FLOWERBOX MIT FRISCHEN BLUMEN" && s.Featured == "Yes").Take(3).ToList();
            //foreach (ProductDetails product in product3)
            //{
            //    string url = "/shop/" + CommonModel.seourl(product.ProductUrl.ToLower());
            //    strLink3 += "<li><a href='" + url + "' title='" + product.ProductName + "'>" + product.ProductName + "</a></li>";
            //}
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetTop3ProductFromCategory", ex.Message);
        }
    }


    public void GetUserDestails()
    {
        try
        {
            List<UserDetails> ud = UserDetails.GetLoggedUser(conGV, Request.Cookies["mp_i"].Value);
            if (ud.Count > 0)
            {
                strUserName = ud[0].FirstName;
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetUserDestails", ex.Message);
        }
    }

    public void CreateVisitedUser()
    {
        if (HttpContext.Current.Request.Cookies["mp_v"] == null)
        {
            HttpCookie cookie = new HttpCookie("mp_v");
            cookie.Value = Guid.NewGuid().ToString();
            cookie.Expires = TimeStamps.UTCTime().AddDays(30);
            Response.Cookies.Add(cookie);
        }
    }

}
