using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.IO;
using System.Text.RegularExpressions;

public partial class Admin_add_banner : System.Web.UI.Page
{
    SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
    public string strColors = "", strThumbImage = "";
    protected void Page_Load(object sender, EventArgs e)
    {
        btnSave.Attributes.Add("onclick", " this.disabled = 'true';this.value='Please Wait...'; " + ClientScript.GetPostBackEventReference(btnSave, null) + ";");
        GetAllBanner();
        if (!IsPostBack)
        {
            if (Request.QueryString["id"] != null)
            {
                GetBanner();
            }
        }
    }

    public void GetAllBanner()
    {
        try
        {
            strColors = "";
            List<HomeBanner> banners = HomeBanner.GetHomePageBanners(conGV);
            int i = 0;
            foreach (HomeBanner banner in banners)
            {
                strColors += @"<tr>
                                                <td>" + (i + 1) + @"</td>
                                                <td><img src='/" + banner.BannerImage + @"' style='height:50px;' /></td><td>" + banner.BannerLink + @"</td><td>" + banner.BannerTitle + @"</td>
                                                <td>" + banner.AddedOn.ToString("dd/MMM/yyyy") + @"</td>
                                                <td class='text-center'> 
                                                    <a href='add-banner.aspx?id=" + banner.Id + @"' class='bs-tooltip' data-id='" + banner.Id + @"' data-toggle='tooltip' data-placement='top' title='' data-original-title='Edit'>
                                                        <svg xmlns='http://www.w3.org/2000/svg' width='20' height='24' viewBox='0 0 24 24' fill='none' stroke='currentColor' stroke-width='2' stroke-linecap='round' stroke-linejoin='round' class='feather feather-edit'><path d='M11 4H4a2 2 0 0 0-2 2v14a2 2 0 0 0 2 2h14a2 2 0 0 0 2-2v-7'></path><path d='M18.5 2.5a2.121 2.121 0 0 1 3 3L12 15l-4 1 1-4 9.5-9.5z'></path></svg></a>
                                                    <a href='javascript:void(0);' class='bs-tooltip deleteItem ' data-id='" + banner.Id + @"' data-toggle='tooltip' data-placement='top' title='' data-original-title='Delete'>
                                                        <svg xmlns='http://www.w3.org/2000/svg' width='20' height='24' viewBox='0 0 24 24' fill='none' stroke='currentColor' stroke-width='2' stroke-linecap='round' stroke-linejoin='round' class='feather feather-trash-2'><polyline points='3 6 5 6 21 6'></polyline><path d='M19 6v14a2 2 0 0 1-2 2H7a2 2 0 0 1-2-2V6m3 0V4a2 2 0 0 1 2-2h4a2 2 0 0 1 2 2v2'></path><line x1='10' y1='11' x2='10' y2='17'></line><line x1='14' y1='11' x2='14' y2='17'></line></svg></a>
                                                </td>

                                            </tr>";
                i++;
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetAllBanner", ex.Message);
        }
    }

    public void GetBanner()
    {
        try
        {
            HomeBanner banner = HomeBanner.GetHomePageBanners(conGV).Where(s => s.Id == Convert.ToInt32(Request.QueryString["id"])).FirstOrDefault();
            if (banner != null)
            {
                btnSave.Text = "Update";
                txtTitle.Text = banner.BannerTitle; 
                txtLink.Text = banner.BannerLink;
                ddlType.SelectedIndex = ddlType.Items.IndexOf(ddlType.Items.FindByText(banner.BannerType));
                if (banner.BannerImage != "")
                {
                    strThumbImage = "<img src='/" + banner.BannerImage + "' style='max-height:60px;' />";
                    lblThumb.Text = banner.BannerImage;
                }

            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetBanner", ex.Message);
        }
    }

    protected void btnSave_Click(object sender, EventArgs e)
    {
        lblStatus.Visible = true;
        try
        {
            if (Page.IsValid)
            {

                #region upload image
                string thumbImage = "";

                if (FileUpload1.HasFile)
                {

                    string fileExtension = Path.GetExtension(FileUpload1.PostedFile.FileName.ToLower());
                    string ImageGuid1 = Regex.Replace(FileUpload1.FileName.Split('.')[0][0].ToString(), @"[^0-9a-zA-Z-]+","-");
                   // string imagename = Regex.Replace(ImageGuid1, @"[^0-9a-zA-Z-]+", txtTitle.Text);
                    string iconPath = Server.MapPath(".") + "\\../UploadImages\\" + ImageGuid1 +txtTitle.Text+ fileExtension;
                    if ((fileExtension == ".jpg" || fileExtension == ".jpeg" || fileExtension == ".png" || fileExtension == ".gif" || fileExtension == ".webp"))
                    {
                        try
                        {
                            if (File.Exists(Server.MapPath("~/" + Convert.ToString(lblThumb.Text))))
                            {
                                File.Delete(Server.MapPath("~/" + Convert.ToString(lblThumb.Text)));
                            }
                        }
                        catch (Exception eeex)
                        {

                        }

                        System.Drawing.Bitmap bmpPostedImageBig = new System.Drawing.Bitmap(FileUpload1.PostedFile.InputStream);
                        System.Drawing.Image objImagesmallBig = CommonModel.ScaleImageBig(bmpPostedImageBig, bmpPostedImageBig.Height, bmpPostedImageBig.Width);
                        CommonModel.SaveJpeg(iconPath, objImagesmallBig, 80);
                        thumbImage = "UploadImages/" + ImageGuid1 +txtTitle.Text+ fileExtension;
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "Message", "alert('Invalid image format.');", true);
                        return;
                    }
                }
                else
                {
                    thumbImage = lblThumb.Text;
                }
                #endregion

                HomeBanner banner = new HomeBanner();
                if (btnSave.Text == "Update")
                {
                    banner.Id = Convert.ToInt32(Request.QueryString["id"]);
                    banner.BannerType = ddlType.SelectedItem.Text;
                    banner.BannerLink = txtLink.Text;
                    banner.BannerTitle = txtTitle.Text;
                    banner.BannerImage = thumbImage;
                    banner.AddedOn = TimeStamps.UTCTime();
                    banner.AddedIP = CommonModel.IPAddress();
                    banner.Status = "Active";
                    int result = HomeBanner.UpdateHomeBanner(conGV, banner);
                    if (result > 0)
                    {
                        GetAllBanner();
                        lblStatus.Text = "Banner Updated successfully.";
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
                    banner.BannerType = ddlType.SelectedItem.Text;
                    banner.BannerLink = txtLink.Text;
                    banner.BannerTitle = txtTitle.Text;
                    banner.BannerImage = thumbImage;
                    banner.AddedOn = TimeStamps.UTCTime();
                    banner.Status = "Active";
                    banner.AddedIP = CommonModel.IPAddress();
                    int result = HomeBanner.InsertHomeBanner(conGV, banner);
                    if (result > 0)
                    {
                        GetAllBanner();
                        txtTitle.Text = txtLink.Text =  "";
                        lblStatus.Text = "Banner added successfully.";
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
            HomeBanner cat = new HomeBanner();
            cat.Id = Convert.ToInt32(id);
            cat.AddedOn = TimeStamps.UTCTime();
            cat.AddedIP = CommonModel.IPAddress();
            int exec = HomeBanner.DeleteHomeBanner(conGV, cat);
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
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "Delete", ex.Message);
        }
        return x;
    }
}