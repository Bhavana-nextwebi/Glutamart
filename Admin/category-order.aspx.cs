using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_category_order : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

    }

    [WebMethod(EnableSession = true)]
    public static int CategoryOrderUpdate(string category)
    { 
        int status = 1;

        string[] str = category.Split(','); 
        SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
        try
        { 
            for (int i = 0; i < str.Length; i++)
            {
                Category catG = new Category();
                catG.CategoryName = str[i];
                catG.DisplayOrder = i;
                Category.UpdateCategoryOrder(conGV, catG);
            }
            status = 0;
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "CategoryOrderUpdate", ex.Message);
            status = 1;
        }
      
        return status;
    }


    [WebMethod(EnableSession = true)]
    public static List<Category> CategoryOrder()
    {
        List<Category> fpl = new List<Category>();

        string isfeatured = string.Empty;
        SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
        try
        {
            List<Category> categories = Category.GetAllCategory(conGV).OrderBy(x => x.DisplayOrder).ToList();
            foreach (var cat in categories)
            {
                fpl.Add(new Category() { CategoryName = cat.CategoryName, Id = cat.Id, ImageUrl = cat.ImageUrl });
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "CategoryOrder", ex.Message);
        }
        return fpl;
    }


}