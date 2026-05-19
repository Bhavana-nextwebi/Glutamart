using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class blogs : System.Web.UI.Page
{
    SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
    public string strBlogs = "", strTop5Blogs = "";
    protected void Page_Load(object sender, EventArgs e)
    {
        GetAllBlogs();
        GetTop5Blogs();
    }

    public void GetAllBlogs()
    {
        try
        {
            strBlogs = "";
            List<Blogs> blog = Blogs.GetAllBlog(conGV).OrderByDescending(s => s.Id).ToList();
            int i = 0;
            string shortDesc = "";
            foreach (Blogs pro in blog)
            {
                string url = "/blog/" + CommonModel.seourl(pro.BlogUrl.ToLower());
                if(pro.ShortDesc.Length >280)
                {
                    shortDesc = pro.ShortDesc.Substring(0, 280) + "  . . .";
                }
                else
                {
                    shortDesc = pro.ShortDesc;
                }
                strBlogs += @" <div class='col-md-4'>
<div class='post post-large margin-bottom-30'>
                                    <div class='post-image'>
                                        <a href='" + url + @"'>
                                            <img src='/" + pro.BlogImg + @"' alt='" + pro.BlogName + @"' title='" + pro.BlogName + @"' class='img-responsive'>
                                        </a>
                                        <div class='post-meta'>
                                            <div class='post-meta-lr'>
                                                <span class='post-author'>
                                                    <i class='zmdi zmdi-account'></i>
                                                    By <a href='#'>" + pro.PostedBy + @"</a>
                                                </span>
                                                <span class='post-date'><i class='zmdi zmdi-calendar'></i> " + pro.PostedOn.ToString("MMM dd, yyyy") + @"</span>
                                            </div>
                                        </div>
                                    </div>
                                    <div class='post-content'>
                                        <h4 class='title_block title-blog'><a href='" + url + @"' title='" + pro.BlogName + @"'>" + pro.BlogName + @"</a></h4>
                                        <div class='des'>" + shortDesc + @"</div>
                                        <a class='btn-readmore' href='" + url + @"' title='Read more'>Read more <i class='zmdi zmdi-chevron-right'></i></a>
                                    </div>
                                </div></div>";
                i++;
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
                string url = "/blog/" + CommonModel.seourl(pro.BlogUrl.ToLower());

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