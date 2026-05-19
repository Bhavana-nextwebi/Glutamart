using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_product_report : System.Web.UI.Page
{
    SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
    public string strOrders = "";
    protected void Page_Load(object sender, EventArgs e)
    {
        btnCancel.Attributes.Add("onclick", " this.disabled = 'true';this.value='Please Wait...'; " + ClientScript.GetPostBackEventReference(btnCancel, null) + ";");
        btnDelete.Attributes.Add("onclick", " this.disabled = 'true';this.value='Please Wait...'; " + ClientScript.GetPostBackEventReference(btnDelete, null) + ";");
        btnDelivered.Attributes.Add("onclick", " this.disabled = 'true';this.value='Please Wait...'; " + ClientScript.GetPostBackEventReference(btnDelivered, null) + ";");
        btnDispatch.Attributes.Add("onclick", " this.disabled = 'true';this.value='Please Wait...'; " + ClientScript.GetPostBackEventReference(btnDispatch, null) + ";");
        btnExport.Attributes.Add("onclick", " this.disabled = 'true';this.value='Please Wait...'; " + ClientScript.GetPostBackEventReference(btnExport, null) + ";");
        if (!IsPostBack)
        {
            BindDetailedReport();
        }
    }

    public List<Orders> BindDetailedReport()
    {
        List<Orders> orders = null;
        try
        {
            strOrders = "";
            // Reports.GetaAllOrders(conGV).OrderByDescending(s => s.Id).ToList();
            if (txtSearch.Text != "" || ddlStatus.SelectedIndex > 0 || ddlDay.SelectedIndex > 0 || txtFrom.Text != "" || txtTo.Text != "")
            {
                DateTime startDate = TimeStamps.UTCTime().AddDays(-30);
                DateTime endDate = TimeStamps.UTCTime();
                if (ddlDay.SelectedIndex > 0)
                {
                    switch (ddlDay.SelectedIndex)
                    {
                        case 1:
                            startDate = TimeStamps.UTCTime().AddDays(-1);
                            endDate = TimeStamps.UTCTime();
                            break;
                        case 2:
                            startDate = TimeStamps.UTCTime().AddDays(-7);
                            endDate = TimeStamps.UTCTime();
                            break;
                        case 3:
                            startDate = TimeStamps.UTCTime().AddDays(-30);
                            endDate = TimeStamps.UTCTime();
                            break;
                    }
                }
                if (txtFrom.Text != "" && txtTo.Text != "")
                {
                    orders = Reports.GetaAllOrders(conGV).Where(s => (txtSearch.Text == "" || s.OrderId == txtSearch.Text || s.UserName.Contains(txtSearch.Text) || s.EmailId.Contains(txtSearch.Text) || s.LandLine.Contains(txtSearch.Text) || s.Contact.Contains(txtSearch.Text)) && (s.OrderOn.Date >= Convert.ToDateTime(txtFrom.Text).Date && s.OrderOn.Date <= Convert.ToDateTime(txtTo.Text).Date) && (ddlDay.SelectedItem.Value == "" || (s.OrderOn.Date >= startDate.Date && s.OrderOn.Date <= endDate.Date)) && (ddlStatus.SelectedItem.Value == "" || s.OrderStatus == ddlStatus.SelectedItem.Value)).OrderByDescending(s => s.Id).ToList();
                }
                else
                {
                    orders = Reports.GetaAllOrders(conGV).Where(s => (txtSearch.Text == "" || s.OrderId == txtSearch.Text || s.UserName.Contains(txtSearch.Text) || s.EmailId.Contains(txtSearch.Text) || s.LandLine.Contains(txtSearch.Text) || s.Contact.Contains(txtSearch.Text)) && (ddlDay.SelectedItem.Value == "" || (s.OrderOn.Date >= startDate.Date && s.OrderOn.Date <= endDate.Date)) && (ddlStatus.SelectedItem.Value == "" || s.OrderStatus == ddlStatus.SelectedItem.Value)).OrderByDescending(s => s.Id).ToList();
                }
            }
            else
            {
                orders = Reports.GetaAllOrders(conGV).OrderByDescending(s => s.Id).ToList();
            }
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
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "BindDetailedReport", ex.Message);
        }
        return orders;
    }

    protected void GridView1_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {
        try
        {

        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GridView1_RowDeleting", ex.Message);
        }
    }

    protected void GridView1_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        try
        {
            myTable.PageIndex = e.NewPageIndex;
            BindDetailedReport();
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GridView1_PageIndexChanging", ex.Message);
        }
    }

    protected void myTable_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                string status = myTable.DataKeys[e.Row.RowIndex].Values["OrderStatus"].ToString();
                Label lbl = (Label)e.Row.FindControl("lblOrderStatus");
                lbl.Text = status;
                switch (status)
                {
                    case "Initiated":
                        lbl.Attributes.Add("class", " shadow badge outline-badge-warning");
                        break;
                    case "Pending":
                        lbl.Attributes.Add("class", " badge outline-badge-secondary shadow");
                        break;
                    case "In Process":
                        lbl.Attributes.Add("class", " badge outline-badge-info shadow");
                        break;
                    case "Cancelled":
                        lbl.Attributes.Add("class", " shadow badge outline-badge-danger");
                        break;
                    case "Dispatched":
                        lbl.Attributes.Add("class", " shadow badge outline-badge-primary");
                        break;
                    case "Delivered":
                        lbl.Attributes.Add("class", " shadow badge outline-badge-success");
                        break;
                }

            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "myTable_RowDataBound", ex.Message);
        }
    }

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        BindDetailedReport();
    }

    protected void btnDispatch_Click(object sender, EventArgs e)
    {
        lblStatus.Visible = true;
        try
        {
            if (Page.IsValid)
            {
                int i = 0;
                foreach (GridViewRow gd in myTable.Rows)
                {
                    CheckBox chk = (gd.FindControl("CheckBox1") as CheckBox);
                    if (chk.Checked)
                    {
                        string oGuid = myTable.DataKeys[gd.RowIndex].Values["OrderGuid"].ToString();
                        i += Reports.DispatchOrder(conGV, oGuid, txtAwbNumber.Text, txtCourierName.Text, txtLink.Text);
                        Reports.SendToUserMail(conGV, oGuid, "dispatch", txtAwbNumber.Text, txtCourierName.Text, txtLink.Text);
                    
                    }
                }
                lblStatus.Text = i + " Rows updated";
                lblStatus.Attributes.Add("class", "alert alert-success");
                BindDetailedReport();
            }
        }
        catch (Exception ex)
        {
            lblStatus.Text = ex.Message;
            lblStatus.Attributes.Add("class", "alert alert-danger");
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "btnDispatch_Click", ex.Message);
        }
    }

    protected void btnDelivered_Click(object sender, EventArgs e)
    {
        lblStatus.Visible = true;
        try
        {
            int i = 0;
            foreach (GridViewRow gd in myTable.Rows)
            {
                CheckBox chk = (gd.FindControl("CheckBox1") as CheckBox);
                if (chk.Checked)
                {
                    string oGuid = myTable.DataKeys[gd.RowIndex].Values["OrderGuid"].ToString();
                    i += Reports.DeliveredOrder(conGV, oGuid);
                    Reports.SendToUserMail(conGV, oGuid, "deliver", "", "", "");
                }
            }
            lblStatus.Text = i + " Rows updated";
            lblStatus.Attributes.Add("class", "alert alert-success");
            BindDetailedReport();

        }
        catch (Exception ex)
        {
            lblStatus.Text = ex.Message;
            lblStatus.Attributes.Add("class", "alert alert-danger");
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "btnDelivered_Click", ex.Message);
        }
    }

    protected void btnCancel_Click(object sender, EventArgs e)
    {
        lblStatus.Visible = true;
        try
        {
            int i = 0;
            foreach (GridViewRow gd in myTable.Rows)
            {
                CheckBox chk = (gd.FindControl("CheckBox1") as CheckBox);
                if (chk.Checked)
                {
                    string oGuid = myTable.DataKeys[gd.RowIndex].Values["OrderGuid"].ToString();
                    i += Reports.CancelOrder(conGV, oGuid);
                    Reports.SendToUserMail(conGV, oGuid, "cancel", "", "", "");
                }
            }
            lblStatus.Text = i + " Rows updated";
            lblStatus.Attributes.Add("class", "alert alert-success");
            BindDetailedReport();

        }
        catch (Exception ex)
        {
            lblStatus.Text = ex.Message;
            lblStatus.Attributes.Add("class", "alert alert-danger");
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "btnCancel_Click", ex.Message);
        }
    }

    protected void btnDelete_Click(object sender, EventArgs e)
    {
        lblStatus.Visible = true;
        try
        {
            int i = 0;
            foreach (GridViewRow gd in myTable.Rows)
            {
                CheckBox chk = (gd.FindControl("CheckBox1") as CheckBox);
                if (chk.Checked)
                {
                    string oGuid = myTable.DataKeys[gd.RowIndex].Values["OrderGuid"].ToString();
                    i += Reports.DeleteOrder(conGV, oGuid);
                }
            }
            lblStatus.Text = i + " Rows updated";
            lblStatus.Attributes.Add("class", "alert alert-success");
            BindDetailedReport();

        }
        catch (Exception ex)
        {
            lblStatus.Text = ex.Message;
            lblStatus.Attributes.Add("class", "alert alert-danger");
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "btnDelete_Click", ex.Message);
        }
    }

    public override void VerifyRenderingInServerForm(Control control)
    {
        /* Verifies that the control is rendered */
    }

    protected void btnExport_Click(object sender, EventArgs e)
    {
        try
        {
            Response.ClearContent();
            Response.Buffer = true;
            Response.AddHeader("content-disposition", string.Format("attachment; filename={0}", "Orders.xls"));
            Response.ContentType = "application/ms-excel";
            StringWriter sw = new StringWriter();
            HtmlTextWriter htw = new HtmlTextWriter(sw);
            GridView GridView1 = new GridView();

            GridView1.AllowPaging = false;
            GridView1.DataSource = BindDetailedReport();
            GridView1.DataBind();

            GridView1.RenderControl(htw);
            Response.Write(sw.ToString());
            Response.End();
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "btnExport_Click", ex.Message);
        }
    }

}