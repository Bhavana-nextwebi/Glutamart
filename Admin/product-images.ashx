<%@ WebHandler Language="C#" Class="product_images" %>

using System;
using System.Web;
using System.Data.SqlClient;
using System.Configuration;
using System.Data;
using System.IO;


public class product_images : IHttpHandler
{

    public void ProcessRequest(HttpContext context)
    {
        if (context.Request.Files.Count > 0)
        {
            string cguid = context.Request["pid"];
            SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ToString());
            HttpFileCollection files = context.Request.Files;
            int x = 0;
            for (int i = 0; i < files.Count; i++)
            {
                HttpPostedFile file = files[i];
                string fileExtension = Path.GetExtension(file.FileName.ToLower()), ImageGuid1 = Guid.NewGuid().ToString();
                string iconPath = context.Server.MapPath(".") + "\\../UploadImages\\" + ImageGuid1 + "_big" + fileExtension;
                if ((fileExtension == ".jpg" || fileExtension == ".jpeg" || fileExtension == ".png" || fileExtension == ".gif" || fileExtension == ".webp"))
                {
                    System.Drawing.Bitmap bmpPostedImageBig = new System.Drawing.Bitmap(file.InputStream);
                    System.Drawing.Image objImagesmallBig = CommonModel.ScaleImageBig(bmpPostedImageBig, bmpPostedImageBig.Height, bmpPostedImageBig.Width);
                    CommonModel.SaveJpeg(iconPath, objImagesmallBig, 99);
                    string bImage = "UploadImages/" + ImageGuid1 + "_big" + fileExtension;
                    ProductImages pi = new ProductImages();
                    pi.ProductId = Convert.ToString(cguid);
                    pi.BigImage = bImage;
                    pi.AddedOn = TimeStamps.UTCTime();
                    x += ProductDetails.InsertProductImage(conGV, pi);
                }
            }
            if (x > 0)
            {
                context.Response.ContentType = "text/plain";
                context.Response.Write("Success|" + x);
            }
            else
            {
                context.Response.ContentType = "text/plain";
                context.Response.Write("Error|");
            }
        }
    }

    public bool IsReusable
    {
        get
        {
            return false;
        }
    }

}