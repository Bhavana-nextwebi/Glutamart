using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class product_listing : System.Web.UI.Page
{
    SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
    public string strCategories = "", strTags = "", strCategory = "", strCategoryName = "", strFullDesc = "";
    protected void Page_Load(object sender, EventArgs e)
    {
        strCategory = CommonModel.urlval(Convert.ToString(RouteData.Values["CName"]));
        BindCategory();
        BindCategoryDetails();
        if (!IsPostBack)
        {
            BindColors();
        }
    }

    public void BindCategoryDetails()
    {
        try
        {
            List<Category> categories = Category.GetCategory(conGV, strCategory);
            if (categories.Count > 0)
            {
                Page.Title = categories[0].PageTitle;
                Page.MetaKeywords = categories[0].MetaKeys;
                Page.MetaDescription = categories[0].MetaDesc;
                strCategoryName = categories[0].CategoryName;
                if (categories[0].FullDesc != "")
                {
                    strFullDesc = categories[0].FullDesc;
                }
                else
                {
                    columndesc.Visible = false;
                }


            }
            else if (strCategory == "All")
            {
                Page.Title = "All Collections";
                Page.MetaKeywords = "All Collections";
                Page.MetaDescription = "All Collections";
                strCategoryName = "All";
            }

        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "BindCategoryDetails", ex.Message);
        }
    }

    public void BindCategory()
    {
        try
        {
            List<Category> cats = Category.GetAllCategory(conGV).OrderBy(x => x.DisplayOrder).ToList();
            foreach (Category cat in cats)
            {

                strCategories += @"<li>
                                    <a href='/category/" + CommonModel.seourl(cat.CategoryName.ToLower()) + @"' title='" + cat.CategoryName + @"'>" + cat.CategoryName + @"
                                    </a>
                                </li>";
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "BindCategory", ex.Message);
        }
    }

    public void BindColors()
    {
        try
        {
            List<ColorMaster> colors = ColorMaster.GetAllColors(conGV);
            if (colors.Count > 0)
            {
                chkColor.DataSource = colors;
                chkColor.DataTextField = "ColorName";
                chkColor.DataValueField = "ColorName";
                chkColor.DataBind();
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "BindColors", ex.Message);
        }
    }


}