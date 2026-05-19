using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_write_blog : System.Web.UI.Page
{
    SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
    public string strColors = "", strThumbImage = "";
    protected void Page_Load(object sender, EventArgs e)
    {
        btnSave.Attributes.Add("onclick", " this.disabled = 'true';this.value='Please Wait...'; " + ClientScript.GetPostBackEventReference(btnSave, null) + ";");

        if (!IsPostBack)
        {
            if (Request.QueryString["id"] != null)
            {
                GetBlogDetails();
            }
        }
    }



    public void GetBlogDetails()
    {
        try
        {
            List<Blogs> pro = Blogs.GetBlog(conGV, Convert.ToInt32(Request.QueryString["id"]));
            if (pro.Count > 0)
            {
                btnSave.Text = "Update";

                txtBlogName.Text = pro[0].BlogName;
                txtURL.Text = pro[0].BlogUrl;
                txtDesc.Text = pro[0].FullDesc;
                txtPostedBy.Text = pro[0].PostedBy;
                txtPageTitle.Text = pro[0].PageTitle;
                txtMetaKeys.Text = pro[0].MetaKeys;
                txtMetaDesc.Text = pro[0].MetaDesc;
                txtShortDesc.Text = pro[0].ShortDesc;
                txtDesc.Text = pro[0].FullDesc;
                txtDate.Text = pro[0].PostedOn.ToString("dd/MMM/yyyy");
                if (pro[0].BlogImg.Trim() != "")
                {
                    strThumbImage = "<img src='/" + pro[0].BlogImg.Trim() + "' style='max-height:60px;' />";
                    lblThumb.Text = pro[0].BlogImg.Trim();
                }



            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetColorMaster", ex.Message);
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

                    string fileExtension = Path.GetExtension(FileUpload1.PostedFile.FileName.ToLower()), ImageGuid1 = Guid.NewGuid().ToString();
                    string iconPath = Server.MapPath(".") + "\\../UploadImages\\" + ImageGuid1 + "_blog" + fileExtension;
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
                        thumbImage = "UploadImages/" + ImageGuid1 + "_blog" + fileExtension;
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


                Blogs pro = new Blogs();
                if (btnSave.Text == "Update")
                {
                    pro.Id = Convert.ToInt32(Request.QueryString["id"]);
                    pro.BlogName = txtBlogName.Text.Trim();
                    pro.BlogUrl = txtURL.Text.Trim();
                    pro.PostedBy = txtPostedBy.Text.Trim();
                    pro.PostedOn = txtDate.Text == "" ? TimeStamps.UTCTime() : Convert.ToDateTime(txtDate.Text);
                    pro.PageTitle = txtPageTitle.Text;
                    pro.MetaKeys = txtMetaKeys.Text;
                    pro.MetaDesc = txtMetaDesc.Text;
                    pro.ShortDesc = txtShortDesc.Text;
                    pro.FullDesc = txtDesc.Text;
                    pro.BlogImg = thumbImage;
                    pro.AddedIP = CommonModel.IPAddress();
                    pro.AddedOn = TimeStamps.UTCTime();
                    pro.Status = "Active";
                    int result = Blogs.UpdateBlog(conGV, pro);
                    if (result > 0)
                    {
                        GetBlogDetails();
                        lblStatus.Text = "Blog Updated successfully.";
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
                    pro.BlogName = txtBlogName.Text.Trim();
                    pro.BlogUrl = txtURL.Text.Trim();
                    pro.PostedBy = txtPostedBy.Text.Trim();
                    pro.PostedOn = txtDate.Text == "" ? TimeStamps.UTCTime() : Convert.ToDateTime(txtDate.Text);
                    pro.PageTitle = txtPageTitle.Text;
                    pro.MetaKeys = txtMetaKeys.Text;
                    pro.MetaDesc = txtMetaDesc.Text;
                    pro.ShortDesc = txtShortDesc.Text;
                    pro.FullDesc = txtDesc.Text;
                    pro.BlogImg = thumbImage;
                    pro.AddedIP = CommonModel.IPAddress();
                    pro.AddedOn = TimeStamps.UTCTime();
                    pro.Status = "Active";
                    int result = Blogs.WriteBlog(conGV, pro);
                    if (result > 0)
                    {

                        txtBlogName.Text = txtDesc.Text = txtPostedBy.Text = txtDate.Text = txtMetaDesc.Text = txtMetaKeys.Text = txtPageTitle.Text = txtShortDesc.Text = txtURL.Text = "";

                        lblStatus.Text = "Blog added successfully.";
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


}