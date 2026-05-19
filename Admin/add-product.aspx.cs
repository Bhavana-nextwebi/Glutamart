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
using System.Text.RegularExpressions;

public partial class Admin_add_product : System.Web.UI.Page
{
    SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
    public string strColors = "", strThumbImage = "", strImages="", strPreviewDiv = "";
    public int strMaxId = 0;
    protected void Page_Load(object sender, EventArgs e)
    {
        btnSave.Attributes.Add("onclick", " this.disabled = 'true';this.value='Please Wait...'; " + ClientScript.GetPostBackEventReference(btnSave, null) + ";");
     
        if (!IsPostBack)
        {
            GetMaxId();
            GetAllColor();
            GetAllCategory();
            GetAllTags();
            if (Request.QueryString["id"] != null)
            {
                GetProductDetails();
                GetAllImages();
            }
        }
    }

    public void GetMaxId()
    {
        try
        {
            int id = ProductDetails.GetProductLastId(conGV);
            if (Request.QueryString["id"] == null)
            {
                strMaxId = id;
            }
            else
            {
                strMaxId = Convert.ToInt32(Request.QueryString["id"]);
            }
            
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetMaxId", ex.Message);
        }

    }
    public void GetAllImages()
    {
        try
        {
            strImages = "";
            List<ProductImages> imagess = ProductDetails.GetAllProductImage(conGV, Request.QueryString["id"]);
            int i = 0;
            foreach(ProductImages img in imagess)
            {
                strPreviewDiv += "<div class='custom-file-container__image-multi-preview' style='background-image: url(/" + img.BigImage + @");'><span class='custom-file-container__image-multi-preview__single-image-clear'>
                                    <span data-id='" + img.Id + @"' class='custom-file-container__image-multi-preview__single-image-clear__icon deleteItem' data-upload-token='poyypsoridi7vjkv9fipmr'>×</span>
                                </span></div>";

                //strImages += @"<tr>
                //                                <td>" + (i + 1) + @"</td>
                //                                <td><img src='/" + img.BigImage + @"' style='max-height:50px;' /></td>
                //                                <td>" + img.AddedOn.ToString("dd/MMM/yyyy") + @"</td>
                //                                <td class='text-center'> 
                //                                     <a href='javascript:void(0);' class='bs-tooltip deleteItem' data-id='" + img.Id + @"' data-toggle='tooltip' data-placement='top' title='' data-original-title='Delete'>
                //                                        <svg xmlns='http://www.w3.org/2000/svg' width='20' height='24' viewBox='0 0 24 24' fill='none' stroke='currentColor' stroke-width='2' stroke-linecap='round' stroke-linejoin='round' class='feather feather-trash-2'><polyline points='3 6 5 6 21 6'></polyline><path d='M19 6v14a2 2 0 0 1-2 2H7a2 2 0 0 1-2-2V6m3 0V4a2 2 0 0 1 2-2h4a2 2 0 0 1 2 2v2'></path><line x1='10' y1='11' x2='10' y2='17'></line><line x1='14' y1='11' x2='14' y2='17'></line></svg></a>
                //                                </td>

                //                            </tr>";
                i++;
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetAllImages", ex.Message);
        }
    }

    [WebMethod(EnableSession = true)]
    public static string Delete(string id)
    {
        string x = "";
        try
        {
            SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
            int exec = ProductDetails.DeleteProductImage(conGV, Convert.ToInt32(id));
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

    public void GetAllColor()
    {
        try
        {
            List<ColorMaster> colors = ColorMaster.GetAllColors(conGV);
            if (colors.Count > 0)
            {
                chkColor.DataSource = colors;
                chkColor.DataTextField = "ColorName";
                chkColor.DataValueField = "ColorName";
                chkColor.DataBind();
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetAllColor", ex.Message);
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
                ddlCategory.DataValueField = "Id";
                ddlCategory.DataBind();
            }
            ddlCategory.Items.Insert(0, new ListItem("Select Category", ""));
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetAllCategory", ex.Message);
        }
    }

    public void GetAllTags()
    {
        try
        {

            List<TagMaster> tags = TagMaster.GetAllTags(conGV);
            if (tags.Count > 0)
            {
                chkTags.DataSource = tags;
                chkTags.DataTextField = "TagName";
                chkTags.DataValueField = "TagName";
                chkTags.DataBind();
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetAllTags", ex.Message);
        }
    }

    public void GetProductDetails()
    {
        try
        {
            List<ProductDetails> pro = ProductDetails.GetProduct(conGV, Request.QueryString["id"]);
            if (pro.Count > 0)
            {
                btnSave.Text = "Update"; 
                txtProduct.Text = pro[0].ProductName;
                txtURL.Text = pro[0].ProductUrl;
                ddlCategory.SelectedIndex = pro[0].Category == "" ? 0 : ddlCategory.Items.IndexOf(ddlCategory.Items.FindByText(pro[0].Category));
                ddlTax.SelectedIndex = pro[0].TaxGroup == "" ? 0 : ddlTax.Items.IndexOf(ddlTax.Items.FindByValue(pro[0].TaxGroup));
                txtItemNo.Text = pro[0].ItemNo;
                txtDurability.Text = pro[0].Durability;
                txtForm.Text = pro[0].ProductForm;
                txtDTime.Text = pro[0].DeliveryTime;
                txtPageTitle.Text = pro[0].PageTitle;
                txtMetaKeys.Text = pro[0].MetaKeys;
                txtMetaDesc.Text = pro[0].MetaDesc;
                txtShortDesc.Text = pro[0].ShortDesc;
                txtStatus.Text = pro[0].PStatus;
                txtDesc.Text = pro[0].FullDesc;
                chkFeatured.Checked = pro[0].Featured.Trim() == "Yes" ? true : false;
                chkStock.Checked = pro[0].Stock.Trim() == "Yes" ? true : false;

                if (pro[0].ThumbImage.Trim() != "")
                {
                    strThumbImage = "<img src='/" + pro[0].ThumbImage.Trim() + "' style='max-height:60px;' />";
                    lblThumb.Text = pro[0].ThumbImage.Trim();
                }
                foreach (string s in pro[0].Tags.Split('|'))
                {
                    foreach (ListItem li in chkTags.Items)
                    {
                        if (s.Trim() == li.Text.Trim())
                            li.Selected = true;
                    }
                }

                foreach (string s1 in pro[0].ColorName.Split('|'))
                {
                    foreach (ListItem li in chkColor.Items)
                    {
                        if (s1.Trim() == li.Text.Trim())
                            li.Selected = true;
                    }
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

                    string fileExtension = Path.GetExtension(FileUpload1.PostedFile.FileName.ToLower());
                    string ImageGuid1 = Regex.Replace(FileUpload1.FileName.Split('.')[0][0].ToString(), @"[^0-9a-zA-Z-]+", "-");

                    string iconPath = Server.MapPath(".") + "\\../UploadImages\\" + ImageGuid1 + txtProduct.Text + fileExtension;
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
                        CommonModel.SaveJpeg(iconPath, objImagesmallBig, 99);
                        thumbImage = "UploadImages/" + ImageGuid1 + txtProduct.Text + fileExtension;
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

                #region tags
                string tags = "";
                foreach (ListItem li in chkTags.Items)
                {
                    if (li.Selected)
                    {
                        tags += li.Text.Trim() + "|";
                    }
                }
                tags = tags.TrimEnd('|');
                #endregion

                #region colors
                string colors = "";
                foreach (ListItem li in chkColor.Items)
                {
                    if (li.Selected)
                    {
                        colors += li.Text.Trim() + "|";
                    }
                }
                colors = colors.TrimEnd('|');
                #endregion

                ProductDetails pro = new ProductDetails();
                if (btnSave.Text == "Update")
                {
                    pro.Id = Convert.ToInt32(Request.QueryString["id"]);
                    pro.ProductName = txtProduct.Text.Trim();
                    pro.ProductUrl = txtURL.Text.Trim();
                    pro.Category = ddlCategory.SelectedIndex > 0 ? ddlCategory.SelectedItem.Text.Trim() : "";
                    pro.ItemNo = txtItemNo.Text.Trim();
                    pro.PStatus = txtStatus.Text.Trim();
                    pro.TaxGroup = ddlTax.SelectedItem.Value.Trim();
                    pro.Durability = txtDurability.Text.Trim();
                    pro.ProductForm = txtForm.Text;
                    pro.DeliveryTime = txtDTime.Text;
                    pro.PageTitle = txtPageTitle.Text;
                    pro.MetaKeys = txtMetaKeys.Text;
                    pro.MetaDesc = txtMetaDesc.Text;
                    pro.ShortDesc = txtShortDesc.Text;
                    pro.Tags = tags;
                    pro.ColorName = colors;
                    pro.Stock = chkStock.Checked ? "Yes" : "No";
                    pro.Featured = chkFeatured.Checked ? "Yes" : "No";
                    pro.ThumbImage = thumbImage;
                    pro.FullDesc = txtDesc.Text;
                    pro.AddedIP = CommonModel.IPAddress();
                    pro.AddedOn = TimeStamps.UTCTime();
                    pro.Status = "Active";
                    int result = ProductDetails.UpdateProduct(conGV, pro);
                    if (result > 0)
                    {
                        GetProductDetails();
                        lblStatus.Text = "Product Updated successfully.";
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
                    pro.ProductName = txtProduct.Text.Trim();
                    pro.Category = ddlCategory.SelectedIndex > 0 ? ddlCategory.SelectedItem.Text.Trim() : "";
                    pro.ProductUrl = txtURL.Text.Trim();
                    pro.ItemNo = txtItemNo.Text.Trim();
                    pro.PStatus = txtStatus.Text.Trim();
                    pro.TaxGroup = ddlTax.SelectedItem.Value.Trim();
                    pro.Durability = txtDurability.Text.Trim();
                    pro.ProductForm = txtForm.Text;
                    pro.DeliveryTime = txtDTime.Text;
                    pro.PageTitle = txtPageTitle.Text;
                    pro.MetaKeys = txtMetaKeys.Text;
                    pro.MetaDesc = txtMetaDesc.Text;
                    pro.ShortDesc = txtShortDesc.Text;
                    pro.Tags = tags;
                    pro.ColorName = colors;
                    pro.Stock = chkStock.Checked ? "Yes" : "No";
                    pro.Featured = chkFeatured.Checked ? "Yes" : "No";
                    pro.ThumbImage = thumbImage;
                    pro.FullDesc = txtDesc.Text;
                    pro.AddedIP = CommonModel.IPAddress();
                    pro.AddedOn = TimeStamps.UTCTime();
                    pro.Status = "Active";
                    int result = ProductDetails.InsertProduct(conGV, pro);
                    if (result > 0)
                    {

                        txtProduct.Text = txtDesc.Text = txtDTime.Text = txtDurability.Text = txtForm.Text = txtItemNo.Text = txtMetaDesc.Text = txtMetaKeys.Text = txtPageTitle.Text = txtShortDesc.Text = txtStatus.Text = txtURL.Text = "";
                        chkColor.ClearSelection();
                        chkFeatured.Checked = chkStock.Checked = false;
                        chkTags.ClearSelection();
                        lblStatus.Text = "Product added successfully.";
                        lblStatus.Attributes.Add("class", "alert alert-success");

                        int lId = ProductDetails.GetLastProductId(conGV);
                        if (lId > 0)
                            Response.Redirect("add-product-prices.aspx?id=" + lId);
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