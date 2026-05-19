using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_tag_order : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

    }

    [WebMethod(EnableSession = true)]
    public static int TagOrderUpdate(string category)
    {
        int status = 1;

        string[] str = category.Split(',');
        SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
        try
        {
            for (int i = 0; i < str.Length; i++)
            {
                TagMaster catG = new TagMaster();
                catG.TagName = str[i];
                catG.DisplayOrder = i;
                TagMaster.UpdateTagMasterOrder(conGV, catG);
            }
            status = 0;
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "TagOrderUpdate", ex.Message);
            status = 1;
        }

        return status;
    }


    [WebMethod(EnableSession = true)]
    public static List<string> TagOrder()
    {
        List<string> fpl = new List<string>();

        string isfeatured = string.Empty;
        SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
        try
        {
            List<TagMaster> categories = TagMaster.GetAllTags(conGV).OrderBy(x => x.DisplayOrder).ToList();
            foreach (var cat in categories)
            {
                fpl.Add(Convert.ToString(cat.TagName));
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "TagOrder", ex.Message);
        }
        return fpl;
    }
}