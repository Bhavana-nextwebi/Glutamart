using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class blog_detail : System.Web.UI.Page
{
    SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
    public string strBlogs = "", strTop5Blogs = "", strBlogDesc = "", strBlogName = "", strBlogUrl = "", strPostedBy = "", strPostedOn = "", strBlogImage = "";
    protected void Page_Load(object sender, EventArgs e)
    {
        strBlogUrl = CommonModel.urlval(Convert.ToString(RouteData.Values["BName"]));
        GetAllBlogs();
        GetTop5Blogs();

    }

    public void GetAllBlogs()
    {
        try
        {
            List<Blogs> blog = Blogs.GetBlogByName(conGV, strBlogUrl);
            if (blog.Count > 0)
            {
                strBlogDesc = blog[0].FullDesc;
                strBlogName = blog[0].BlogName;
                strBlogUrl = blog[0].BlogUrl;
                strPostedBy = blog[0].PostedBy;
                strPostedOn = blog[0].PostedOn.ToString("MMM dd, yyyy");
                strBlogImage = "/" + blog[0].BlogImg;

                Page.Title = blog[0].PageTitle;
                Page.MetaDescription = blog[0].MetaDesc;
                Page.MetaKeywords = blog[0].MetaKeys;
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetAllBlogs", ex.Message);
        }
    }

    public void GetTop5Blogs()
    {
        try
        {
            strTop5Blogs = "";
            List<Blogs> blog = Blogs.GetAllBlog(conGV).Take(5).OrderBy(s => s.Id).ToList();
            int i = 0;
            foreach (Blogs pro in blog)
            {
                string url = "/blog/" + CommonModel.seourl(pro.BlogName.ToLower());

                strTop5Blogs += @"<li>
                                    <div class='media'>
                                        <div class='post-image pull-left'>
                                            <a href='" + url + @"'>
                                                <img class='img-responsive' src='/" + pro.BlogImg + @"'  alt='" + pro.BlogName + @"' title='" + pro.BlogName + @"'  width='90' height='54'>
                                            </a>
                                        </div>
                                        <div class='post-info media-body'>
                                            <h5><a href='" + url + @"' title='" + pro.BlogName + @"'>" + pro.BlogName + @"</a></h5>
                                            <div class='post-meta'>
                                                <span class='post-date'>
                                                    <i class='zmdi zmdi-calendar'></i> " + pro.PostedOn.ToString("MMM dd, yyyy") + @"
                                                </span>
                                            </div>
                                        </div>
                                    </div>
                                </li>";
                i++;
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetTop5Blogs", ex.Message);
        }
    }
}