using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_product_images_order : System.Web.UI.Page
{
    SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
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
            ddlCategory.Items.Insert(0, new ListItem("- Select Category -", ""));
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetAllCategory", ex.Message);
        }
    }
    private void GetAllProducts(string value)
    {
        try
        {
            ddlProduct.Items.Clear();
            List<ProductDetails> cats = ProductDetails.GetAllProduct(conGV).Where(x=>x.Category == value).ToList();
            if (cats.Count > 0)
            {
                ddlProduct.DataSource = cats;
                ddlProduct.DataTextField = "ProductName";
                ddlProduct.DataValueField = "Id";
                ddlProduct.DataBind();
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetAllCategory", ex.Message);
        }
    }

    [WebMethod(EnableSession = true)]
    public static List<ProductImages> ProductImagesOrder(string productId)
    {
        List<ProductImages> fpl = new List<ProductImages>();

        string isfeatured = string.Empty;
        SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
        try
        {
            List<ProductImages> products = ProductImages.GetAllProductImagesByProId(conGV, productId).OrderBy(x => Convert.ToInt32(x.ProductImageOrder)).ToList();
            foreach (var cat in products)
            {
                fpl.Add(new ProductImages() { Id = cat.Id, BigImage = cat.BigImage, ProductId = cat.ProductId, ProductImageOrder =  cat.ProductImageOrder, ProductName = cat.ProductName });

            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "ProductOrder", ex.Message);
        }
        return fpl;
    }



    [WebMethod(EnableSession = true)]
    public static int ProductImagesOrderUpdate(string product)
    {
        int status = 1;

        string[] str = product.Split('|');
        SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
        try
        {
            for (int i = 0; i < str.Length; i++)
            {
                ProductImages catG = new ProductImages();
                catG.Id = Convert.ToInt32(str[i]);
                catG.ProductImageOrder = i;
               
                ProductImages.UpdateProductImageOrder(conGV, catG);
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

    protected void ddlCategory_SelectedIndexChanged(object sender, EventArgs e)
    {
        GetAllProducts(ddlCategory.SelectedItem.Value);
    }

    protected void ddlProduct_SelectedIndexChanged(object sender, EventArgs e)
    {

    }
}