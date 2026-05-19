using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_tags_m : System.Web.UI.Page
{
    SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
    public string strTagMaster = "", strUKey = "";
    protected void Page_Load(object sender, EventArgs e)
    {
        btnSave.Attributes.Add("onclick", " this.disabled = 'true';this.value='Please Wait...'; " + ClientScript.GetPostBackEventReference(btnSave, null) + ";");
        GetAllTagMaster();
        if (!IsPostBack)
        {
            if (Request.QueryString["id"] != null)
            {
                GetTagMaster();
            }
        }
    }

    public void GetAllTagMaster()
    {
        try
        {
            strTagMaster = "";
            List<TagMaster> categories = TagMaster.GetAllTags(conGV);
            int i = 0;
            foreach (TagMaster cat in categories)
            {
                strTagMaster += @"<tr>
                                                <td>" + (i + 1) + @"</td>
                                                <td>" + cat.TagName + @"</td>
                                                <td>" + cat.AddedOn.ToString("dd/MMM/yyyy") + @"</td>
                                                <td class='text-center'> 
                                                    <a href='tags-m.aspx?id=" + cat.Id + @"' class='bs-tooltip' data-id='" + cat.Id + @"' data-toggle='tooltip' data-placement='top' title='' data-original-title='Edit'>
                                                        <svg xmlns='http://www.w3.org/2000/svg' width='20' height='24' viewBox='0 0 24 24' fill='none' stroke='currentColor' stroke-width='2' stroke-linecap='round' stroke-linejoin='round' class='feather feather-edit'><path d='M11 4H4a2 2 0 0 0-2 2v14a2 2 0 0 0 2 2h14a2 2 0 0 0 2-2v-7'></path><path d='M18.5 2.5a2.121 2.121 0 0 1 3 3L12 15l-4 1 1-4 9.5-9.5z'></path></svg></a>
                                                    <a href='javascript:void(0);' class='bs-tooltip deleteItem warning confirm' data-id='" + cat.Id + @"' data-toggle='tooltip' data-placement='top' title='' data-original-title='Delete'>
                                                        <svg xmlns='http://www.w3.org/2000/svg' width='20' height='24' viewBox='0 0 24 24' fill='none' stroke='currentColor' stroke-width='2' stroke-linecap='round' stroke-linejoin='round' class='feather feather-trash-2'><polyline points='3 6 5 6 21 6'></polyline><path d='M19 6v14a2 2 0 0 1-2 2H7a2 2 0 0 1-2-2V6m3 0V4a2 2 0 0 1 2-2h4a2 2 0 0 1 2 2v2'></path><line x1='10' y1='11' x2='10' y2='17'></line><line x1='14' y1='11' x2='14' y2='17'></line></svg></a>
                                                </td>

                                            </tr>";
                i++;
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetAllTagMaster", ex.Message);
        }
    }

    public void GetTagMaster()
    {
        try
        {
            List<TagMaster> categories = TagMaster.GetTagMaster(conGV, Convert.ToInt32(Request.QueryString["id"]));
            if (categories.Count > 0)
            {
                btnSave.Text = "Update";
                txtTag.Text = categories[0].TagName;
                txtMetaKeys.Text = categories[0].MetaKeys;
                txtMetaDesc.Text = categories[0].MetaDesc;
                txtPageTitle.Text = categories[0].PageTitle;
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetTagMaster", ex.Message);
        }
    }

    protected void btnSave_Click(object sender, EventArgs e)
    {
        lblStatus.Visible = true;
        try
        {
            if (Page.IsValid)
            {
                TagMaster cat = new TagMaster();
                if (btnSave.Text == "Update")
                {
                    cat.Id = Convert.ToInt32(Request.QueryString["id"]);
                    cat.TagName = txtTag.Text;
                    cat.MetaDesc = txtMetaDesc.Text;
                    cat.MetaKeys = txtMetaKeys.Text;
                    cat.PageTitle = txtPageTitle.Text;
                    cat.AddedIP = CommonModel.IPAddress();
                    cat.AddedOn = TimeStamps.UTCTime();
                    cat.Status = "Active";
                    int result = TagMaster.UpdateTagMaster(conGV, cat);
                    if (result > 0)
                    {
                        GetAllTagMaster();
                        lblStatus.Text = "Tag Updated successfully.";
                        lblStatus.Attributes.Add("class", "alert alert-success");
                    }
                    else
                    {
                        lblStatus.Text = "There is some problem now. Please try after some time";
                        lblStatus.Attributes.Add("class", "alert alert-danger");
                    }
                }
                else
                {
                    cat.TagName = txtTag.Text;
                    cat.MetaDesc = txtMetaDesc.Text;
                    cat.MetaKeys = txtMetaKeys.Text;
                    cat.PageTitle = txtPageTitle.Text;
                    cat.AddedIP = CommonModel.IPAddress();
                    cat.AddedOn = TimeStamps.UTCTime();
                    cat.Status = "Active";
                    int result = TagMaster.InsertTagMaster(conGV, cat);
                    if (result > 0)
                    {
                        GetAllTagMaster();
                        txtTag.Text = "";
                        lblStatus.Text = "Tag added successfully.";
                        lblStatus.Attributes.Add("class", "alert alert-success");
                    }
                    else
                    {
                        lblStatus.Text = "There is some problem now. Please try after some time";
                        lblStatus.Attributes.Add("class", "alert alert-danger");
                    }
                }
            }
        }
        catch (Exception ex)
        {
            lblStatus.Text = "There is some problem now. Please try after some time";
            lblStatus.Attributes.Add("class", "alert alert-danger");
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "btnSave_Click", ex.Message);
        }
    }

    [WebMethod(EnableSession = true)]
    public static string Delete(string id)
    {
        string x = "";
        try
        {
            SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
            TagMaster cat = new TagMaster();
            cat.Id = Convert.ToInt32(id);
            cat.AddedOn = TimeStamps.UTCTime();
            cat.AddedIP = CommonModel.IPAddress();
            int exec = TagMaster.DeleteTagMaster(conGV, cat);
            if (exec > 0)
            {
                x = "Success";
            }
            else
            {
                x = "W";
            }

        }
        catch (Exception ex)
        {
            x = "W";
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "DeleteP", ex.Message);
        }
        return x;
    }

}