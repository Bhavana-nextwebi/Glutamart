using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_product_review : System.Web.UI.Page
{
    SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
    public string strReviews = "";
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            BindReviews();
        }
    }

    public List<Reviews> BindReviews()
    {
        List<Reviews> orders = null;
        try
        {
            orders = Reviews.BindAllRiview(conGV).Where(s => (ddlStatus.SelectedItem.Value == "" || s.Status == ddlStatus.SelectedItem.Value)).OrderByDescending(s => s.Id).ToList();

            if (orders.Count > 0)
            {
                myTable.DataSource = orders;
                myTable.DataBind();
                myTable.Visible = true;
            }
            else
            {
                myTable.Visible = false;
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "BindReviews", ex.Message);
        }
        return orders;
    }

    protected void myTable_RowUpdating(object sender, GridViewUpdateEventArgs e)
    {
        lblStatus.Visible = true;
        try
        {
            string id = myTable.DataKeys[e.RowIndex].Values["Id"].ToString();
            int x = Reviews.ApproveReview(conGV, id);
            if (x > 0)
            {
                BindReviews();
                lblStatus.Text = "Approved successfully.";
                lblStatus.Attributes.Add("class", "alert alert-success");
            }
            else
            {
                lblStatus.Text = "There is some problem now. Please try after some time";
                lblStatus.Attributes.Add("class", "alert alert-danger");
            }
        }

        catch (Exception ex)
        {
            lblStatus.Text = "There is some problem now. Please try after some time";
            lblStatus.Attributes.Add("class", "alert alert-danger");
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "myTable_RowUpdating", ex.Message);
        }
    }

    protected void myTable_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {
        lblStatus.Visible = true;
        try
        {
            string id = myTable.DataKeys[e.RowIndex].Values["Id"].ToString();
            int x = Reviews.DeleteReview(conGV, id);
            if (x > 0)
            {
                BindReviews();
                lblStatus.Text = "Deleted successfully.";
                lblStatus.Attributes.Add("class", "alert alert-success");
            }
            else
            {
                lblStatus.Text = "There is some problem now. Please try after some time";
                lblStatus.Attributes.Add("class", "alert alert-danger");
            }
        }
        catch (Exception ex)
        {
            lblStatus.Text = "There is some problem now. Please try after some time";
            lblStatus.Attributes.Add("class", "alert alert-danger");
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "myTable_RowDeleting", ex.Message);
        }
    }

    protected void myTable_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        try
        {
            myTable.PageIndex = e.NewPageIndex;
            BindReviews();
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "myTable_PageIndexChanging", ex.Message);
        }
    }

    protected void ddlStatus_SelectedIndexChanged(object sender, EventArgs e)
    {
        BindReviews();
    }
}