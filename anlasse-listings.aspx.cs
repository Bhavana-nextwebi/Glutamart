using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class anlasse_listings : System.Web.UI.Page
{
    SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
    public string strCategories = "", strTags = "", strTag = "", strTagName = "";
    protected void Page_Load(object sender, EventArgs e)
    {
        strTag = CommonModel.urlval(Convert.ToString(RouteData.Values["AName"]));
        BindTags();
        BindTagDetails();
        if (!IsPostBack)
        {
            BindColors();
        }


    }

    public void BindTagDetails()
    {
        try
        {
            List<TagMaster> categories = TagMaster.GetAllTags(conGV).Where(s => s.TagName.ToLower() == HttpUtility.UrlDecode(strTag).ToLower()).ToList();
            if (categories.Count > 0)
            {
                Page.Title = categories[0].PageTitle;
                Page.MetaKeywords = categories[0].MetaKeys;
                Page.MetaDescription = categories[0].MetaDesc;
                strTagName = categories[0].TagName;
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "BindTagDetails", ex.Message);
        }
    }

    public void BindTags()
    {
        try
        {
            List<TagMaster> tags = TagMaster.GetAllTags(conGV);
            foreach (TagMaster tag in tags)
            {
                strTags += @"<li>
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