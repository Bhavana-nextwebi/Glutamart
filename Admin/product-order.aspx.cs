using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_product_order : System.Web.UI.Page
{
    SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
    protected void Page_Load(object sender, EventArgs e)
    {
        if(!IsPostBack)
        {
            GetAllCategory();
        }
    }

    public void GetAllCategory()
    {
        try
        {
            ddlCategory.Items.Clear();
            List<Category> cats = Category.GetAllCategory(conGV);
            if (cats.Count > 0)
            {
                ddlCategory.DataSource = cats;
                ddlCategory.DataTextField = "CategoryName";
                ddlCategory.DataValueField = "CategoryName";
                ddlCategory.DataBind();
            } 
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetAllCategory", ex.Message);
        }
    }


    [WebMethod(EnableSession = true)]
    public static int ProductOrderUpdate(string product)
    {
        int status = 1;

        string[] str = product.Split('|');
        SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
        try
        {
            for (int i = 0; i < str.Length; i++)
            {
                ProductDetails catG = new ProductDetails();
                catG.ProductName = str[i];
                catG.ProductOrder = i;
                ProductDetails.UpdateProductOrder(conGV, catG);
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
    public static List<ProductDetails> ProductOrder(string category)
    {
        List<ProductDetails> fpl = new List<ProductDetails>();

        string isfeatured = string.Empty;
        SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
        try
        {
            List<ProductDetails> products = ProductDetails.GetAllProduct(conGV).Where(x => x.Category.ToLower().Trim() == category.ToLower().Trim()).OrderBy(x => x.ProductOrder).ToList();
            foreach (var cat in products)
            {
                fpl.Add(new ProductDetails() { ProductName = cat.ProductName, Id = cat.Id, ThumbImage = cat.ThumbImage });

            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "ProductOrder", ex.Message);
        }
        return fpl;
    }

    protected void ddlCategory_SelectedIndexChanged(object sender, EventArgs e)
    {

    }
}