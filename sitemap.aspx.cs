using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI.WebControls;

public partial class sitemap : System.Web.UI.Page
{
    SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
    public string strAllTestCenters = "";
    protected void Page_Load(object sender, EventArgs e)
    {
        getAllTestcenters();
    }
    public void getAllTestcenters()
    {
        try
        {
            List<IGrouping<string, ProductDetails>> lcds = ProductDetails.GetAllProduct(conGV).GroupBy(s => s.Category).OrderBy(s => s.Key).ToList();
            foreach (var group in lcds)
            {
                strAllTestCenters += @"<div class='col-lg-4 col-md-6 col-12 mt-4 mt-sm-0 pt-2 pt-sm-0'><h5>" + group.Key + @"</h5><ul class='list-unstyled mt-4 mb-0'>";
                foreach (ProductDetails cds in group)
                {
                    strAllTestCenters += @" <li class='mt-2'><a href='/shop/" + CommonModel.seourl(Convert.ToString(cds.ProductUrl.ToLower())) + @"' class='text-muted'><i class='mdi mdi-arrow-right text-primary me-2'></i>" + cds.ProductName + @"</a></li>";
                }
                strAllTestCenters += @"</ul></div>";
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(Request.Url.PathAndQuery, "getAllTestcenters", ex.Message);
        }
    }
}