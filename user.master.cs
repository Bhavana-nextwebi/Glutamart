using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class user : System.Web.UI.MasterPage
{
    SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
    public string strUserName = "", strLink1 = "", strLink2 = "", strLink3 = "";
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Request.Cookies["mp_i"] == null)
        {
            Response.Redirect("/login.aspx");
        }
        MakeActiveLi();
        GetUserDestails();
        BindTags();
        Get3Category();
    }


    public void BindTags()
    {
        try
        {
            List<TagMaster> tags = TagMaster.GetAllTags(conGV);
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
            var cats = Category.GetAllCategory(conGV).Where(s => s.CategoryName != "Zusatzprodukte" || s.CategoryName != "Grußkarten");
            foreach (Category cat in cats)
            {
                string url = "/category/" + CommonModel.seourl(cat.CategoryName.ToLower());
                strLink1 += "<li><a href='" + url + "' title='" + cat.CategoryName + "'>" + cat.CategoryName + "</a></li>";
            }

        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetTop3ProductFromCategory", ex.Message);
        }
    }


    //public void GetTop3ProductFromCategory()
    //{
    //    try
    //    {
    //        var products = ProductDetails.GetAllProduct(conGV);
    //        var products1 = products.Where(s => s.Category == "BLUMENSTRAUß" && s.Featured == "Yes").Take(3).ToList();
    //        foreach (ProductDetails product in products1)
    //        {
    //            string url = "/shop/" + CommonModel.seourl(product.ProductUrl.ToLower());
    //            strLink1 += "<li><a href='" + url + "' title='" + product.ProductName + "'>" + product.ProductName + "</a></li>";
    //        }
    //        var products2 = products.Where(s => s.Category == "INFINITY COLLECTION" && s.Featured == "Yes").Take(3).ToList();
    //        foreach (ProductDetails product in products2)
    //        {
    //            string url = "/shop/" + CommonModel.seourl(product.ProductUrl.ToLower());
    //            strLink2 += "<li><a href='" + url + "' title='" + product.ProductName + "'>" + product.ProductName + "</a></li>";
    //        }

    //        var product3 = products.Where(s => s.Category == "FLOWERBOX MIT FRISCHEN BLUMEN" && s.Featured == "Yes").Take(3).ToList();
    //        foreach (ProductDetails product in product3)
    //        {
    //            string url = "/shop/" + CommonModel.seourl(product.ProductUrl.ToLower());
    //            strLink3 += "<li><a href='" + url + "' title='" + product.ProductName + "'>" + product.ProductName + "</a></li>";
    //        }
    //    }
    //    catch (Exception ex)
    //    {
    //        ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetTop3ProductFromCategory", ex.Message);
    //    }
    //}

    public void MakeActiveLi()
    {
        try
        {
            if (Page.Title == "MY PERSONAL INFORMATION")
            {
                liProfile.Attributes["class"] = "active-li";
            }
            if (Page.Title == "MY ADDRESS")
            {
                liAddress.Attributes["class"] = "active-li";
            }
            if (Page.Title == "MY ORDERS")
            {
                liOrder.Attributes["class"] = "active-li";
            }
            if (Page.Title == "CHANGE PASSWORD")
            {
                liChange.Attributes["class"] = "active-li";
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetUserDestails", ex.Message);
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


    protected void lnkLogout_Click(object sender, EventArgs e)
    {
        try
        {
            Response.Cookies["mp_i"].Expires = TimeStamps.UTCTime().AddDays(-5);
            Session.Abandon();
            Session.Clear();
            Response.Redirect("/login.aspx");
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "lnkLogout_Click", ex.Message);
        }
    }
}
